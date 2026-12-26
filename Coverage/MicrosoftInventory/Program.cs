using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace MicrosoftInventory;

/// <summary>
/// Lists the part of Metal that the binding of .NET for iOS and macOS covers, with Apple's names, to
/// compare it with the SDK. It reads the metadata of the assemblies and runs nothing. The assemblies
/// are the ones that applications run: those of reference do not have the internal members.
/// Usage: dotnet run --project Coverage/MicrosoftInventory, from the root of the repository.
/// </summary>
internal sealed class Program
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, NewLine = "\n" };

    private readonly SortedDictionary<string, SortedSet<string>> classes = new(StringComparer.Ordinal);
    private readonly SortedSet<string> functions = new(StringComparer.Ordinal);
    private readonly SortedSet<string> constants = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, SortedDictionary<string, long>> enums = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, string[]> structs = new(StringComparer.Ordinal);
    private readonly PEReader image;
    private readonly MetadataReader reader;

    private Program(string path)
    {
        this.image = new PEReader(File.OpenRead(path));
        this.reader = this.image.GetMetadataReader();
        foreach (var type in this.reader.TypeDefinitions.Select(this.reader.GetTypeDefinition))
        {
            var name = this.reader.GetString(type.Name);
            var space = this.reader.GetString(type.Namespace);
            if (space is "Metal" or "MetalFX" || (space == "CoreAnimation" && name.Contains("CAMetal")))
            {
                this.Read(type, name);
            }
        }
    }

    private static void Main(string[] args)
    {
        foreach (var path in args[1..])
        {
            var program = new Program(path);
            File.WriteAllText(
                Path.Combine("Coverage", $"{Path.GetFileNameWithoutExtension(path).ToLowerInvariant().Replace('.', '-')}.json"),
                JsonSerializer.Serialize(new { version = args[0], program.classes, program.functions, program.constants, program.enums, program.structs }, Options) + "\n");
            Console.WriteLine($"{path}: {program.classes.Count} classes, {program.classes.Values.Sum(c => c.Count)} methods, {program.functions.Count} functions, {program.constants.Count} constants, {program.enums.Count} enums, {program.structs.Count} structs");
        }
    }

    private void Read(TypeDefinition type, string name)
    {
        this.constants.UnionWith(type.GetFields().Select(f => this.reader.GetFieldDefinition(f).GetCustomAttributes())
            .Concat(type.GetProperties().Select(p => this.reader.GetPropertyDefinition(p).GetCustomAttributes()))
            .SelectMany(a => this.Attributes(a, "FieldAttribute")).Select(a => (string)a.FixedArguments[0].Value!));

        var parent = type.BaseType.Kind == HandleKind.TypeReference ? this.reader.GetString(this.reader.GetTypeReference((TypeReferenceHandle)type.BaseType).Name) : string.Empty;
        if (parent == "Enum")
        {
            var native = this.Attributes(type.GetCustomAttributes(), "NativeAttribute").Select(a => a.FixedArguments.FirstOrDefault().Value as string).FirstOrDefault(n => n != null);
            var members = new SortedDictionary<string, long>(StringComparer.Ordinal);
            foreach (var field in type.GetFields().Select(this.reader.GetFieldDefinition).Where(f => f.Attributes.HasFlag(FieldAttributes.Literal)))
            {
                var constant = this.reader.GetConstant(field.GetDefaultValue());
                var value = this.reader.GetBlobReader(constant.Value).ReadConstant(constant.TypeCode)!;
                members[this.reader.GetString(field.Name)] = value is ulong large ? unchecked((long)large) : Convert.ToInt64(value);
            }

            this.enums[native ?? name] = members;
            return;
        }

        if (parent == "ValueType")
        {
            this.structs[name] = type.GetFields().Select(this.reader.GetFieldDefinition).Where(f => !f.Attributes.HasFlag(FieldAttributes.Static)).Select(f => this.reader.GetString(f.Name)).ToArray();
            return;
        }

        if (name.EndsWith("Wrapper", StringComparison.Ordinal))
        {
            return;
        }

        var isExtension = name.EndsWith("_Extensions", StringComparison.Ordinal);
        var owner = this.Attributes(type.GetCustomAttributes(), "RegisterAttribute").Select(a => a.FixedArguments.FirstOrDefault().Value as string)
            .Concat(this.Attributes(type.GetCustomAttributes(), "ProtocolAttribute").Select(a => Named(a, "Name") as string))
            .FirstOrDefault(n => n != null) ?? (isExtension ? name[..^"_Extensions".Length] : name);
        var selectors = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var member in Attributes(type.GetCustomAttributes(), "ProtocolMemberAttribute"))
        {
            var sign = Named(member, "IsStatic") is true ? '+' : '-';
            selectors.UnionWith(new[] { "Selector", "GetterSelector", "SetterSelector" }.Select(n => Named(member, n)).OfType<string>().Select(s => sign + s));
        }

        foreach (var method in type.GetMethods().Select(this.reader.GetMethodDefinition))
        {
            var sign = method.Attributes.HasFlag(MethodAttributes.Static) && !isExtension ? '+' : '-';
            selectors.UnionWith(this.Attributes(method.GetCustomAttributes(), "ExportAttribute").Select(a => a.FixedArguments.FirstOrDefault().Value).OfType<string>().Select(s => sign + s));
            if (method.Attributes.HasFlag(MethodAttributes.PinvokeImpl))
            {
                this.functions.Add(this.reader.GetString(method.GetImport().Name));
            }

            if (method.RelativeVirtualAddress != 0)
            {
                foreach (var text in SentSelectors(this.image.GetMethodBody(method.RelativeVirtualAddress).GetILContent()))
                {
                    if (!selectors.Contains('-' + text) && !selectors.Contains('+' + text))
                    {
                        selectors.Add('?' + text);
                    }
                }
            }
        }

        if (selectors.Count > 0)
        {
            if (!this.classes.TryAdd(owner, selectors))
            {
                this.classes[owner].UnionWith(selectors);
            }
        }
    }

    /// <summary>
    /// The selectors that the code of a method asks for: a string that goes straight to
    /// Selector.GetHandle. Some members are written by hand and carry no attribute.
    /// </summary>
    private IEnumerable<string> SentSelectors(ImmutableArray<byte> code)
    {
        for (var i = 0; i + 10 <= code.Length; i++)
        {
            if (code[i] == 0x72 && code[i + 4] == 0x70 && code[i + 5] == 0x28)
            {
                var called = MetadataTokens.EntityHandle(BitConverter.ToInt32(code.AsSpan(i + 6, 4)));
                if (called.Kind == HandleKind.MethodDefinition
                    && this.reader.GetMethodDefinition((MethodDefinitionHandle)called) is var method
                    && this.reader.GetString(method.Name) == "GetHandle"
                    && this.reader.GetString(this.reader.GetTypeDefinition(method.GetDeclaringType()).Name) == "Selector")
                {
                    yield return this.reader.GetUserString(MetadataTokens.UserStringHandle(BitConverter.ToInt32(code.AsSpan(i + 1, 4)) & 0xFFFFFF));
                }
            }
        }
    }

    private IEnumerable<CustomAttributeValue<string>> Attributes(CustomAttributeHandleCollection attributes, string name) =>
        attributes.Select(this.reader.GetCustomAttribute).Where(a =>
        {
            var type = a.Constructor.Kind == HandleKind.MethodDefinition
                ? this.reader.GetTypeDefinition(this.reader.GetMethodDefinition((MethodDefinitionHandle)a.Constructor).GetDeclaringType()).Name
                : this.reader.GetTypeReference((TypeReferenceHandle)this.reader.GetMemberReference((MemberReferenceHandle)a.Constructor).Parent).Name;
            return this.reader.GetString(type) == name;
        }).Select(a => a.DecodeValue(new TypeNames()));

    private static object? Named(CustomAttributeValue<string> attribute, string name) => attribute.NamedArguments.FirstOrDefault(a => a.Name == name).Value;

    /// <summary>
    /// The values of an attribute cannot be decoded without the types of its arguments. Their names
    /// are enough, and the enums of these attributes are all integers.
    /// </summary>
    private sealed class TypeNames : ICustomAttributeTypeProvider<string>
    {
        public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();

        public string GetSystemType() => "Type";

        public string GetSZArrayType(string elementType) => elementType + "[]";

        public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind) => reader.GetString(reader.GetTypeDefinition(handle).Name);

        public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind) => reader.GetString(reader.GetTypeReference(handle).Name);

        public string GetTypeFromSerializedName(string name) => name;

        public PrimitiveTypeCode GetUnderlyingEnumType(string type) => type == "PlatformName" ? PrimitiveTypeCode.Byte : PrimitiveTypeCode.Int32;

        public bool IsSystemType(string type) => type == "Type";
    }
}
