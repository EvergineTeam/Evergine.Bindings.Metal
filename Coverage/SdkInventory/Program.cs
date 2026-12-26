using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClangSharp.Interop;

namespace SdkInventory;

/// <summary>
/// Lists what the headers of an Apple SDK declare about Metal, with the type encoding that
/// Objective-C gives to every method. It is the reference for the signatures and the coverage of
/// the binding.
/// </summary>
internal static unsafe class Program
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly SortedDictionary<string, Class> Classes = new(StringComparer.Ordinal);
    private static readonly SortedDictionary<string, Member> Functions = new(StringComparer.Ordinal);
    private static readonly SortedDictionary<string, Member> Constants = new(StringComparer.Ordinal);
    private static readonly SortedDictionary<string, SortedDictionary<string, long>> Enums = new(StringComparer.Ordinal);
    private static readonly SortedDictionary<string, Struct> Structs = new(StringComparer.Ordinal);

    private static HashSet<string> used = [];
    private static string platform = string.Empty;

    /// <summary>
    /// The arguments are the inventory of the binding, which says what matters of Foundation; the
    /// file to write; the platform; the libclang to use, which has to be the one that comes with the
    /// SDK; the header; and the arguments for clang.
    /// </summary>
    private static int Main(string[] args)
    {
        using (var binding = JsonDocument.Parse(File.ReadAllText(args[0])))
        {
            used = binding.RootElement.EnumerateObject()
                .SelectMany(p => p.Value.ValueKind == JsonValueKind.Object ? p.Value.EnumerateObject().Select(e => e.Name) : p.Value.EnumerateArray().Select(e => e.GetString()!))
                .ToHashSet();
        }

        platform = args[2];
        clang.ResolveLibrary += (name, _, _) => name == "libclang" ? NativeLibrary.Load(args[3]) : 0;

        using var index = CXIndex.Create();
        var result = CXTranslationUnit.TryParse(index, args[4], args[5..], [], CXTranslationUnit_Flags.CXTranslationUnit_SkipFunctionBodies, out var unit);
        if (result != CXErrorCode.CXError_Success)
        {
            Console.Error.WriteLine($"clang could not read the headers: {result}.");
            return 1;
        }

        using (unit)
        {
            var errors = Enumerable.Range(0, (int)unit.NumDiagnostics).Select(i => unit.GetDiagnostic((uint)i))
                .Where(d => d.Severity >= CXDiagnosticSeverity.CXDiagnostic_Error)
                .Select(d => d.Format(CXDiagnostic.DefaultDisplayOptions).ToString())
                .ToArray();
            if (errors.Length > 0)
            {
                Console.Error.WriteLine(string.Join('\n', errors.Take(50)));
                return 1;
            }

            Children(unit.Cursor).ForEach(Read);
        }

        File.WriteAllText(args[1], JsonSerializer.Serialize(new { Classes, Functions, Constants, Enums, Structs }, Options) + "\n");
        Console.WriteLine($"{Classes.Count} classes, {Classes.Values.Sum(c => c.Methods.Count)} methods, {Functions.Count} functions, {Constants.Count} constants, {Enums.Count} enums, {Structs.Count} structs");
        return 0;
    }

    private static List<CXCursor> Children(CXCursor cursor)
    {
        var children = new List<CXCursor>();
        cursor.VisitChildren(
            (child, _, _) =>
            {
                children.Add(child);
                return CXChildVisitResult.CXChildVisit_Continue;
            },
            default);
        return children;
    }

    /// <summary>
    /// Reads a declaration. A category extends the class that its first reference names, and clang
    /// already lists the accessors of the properties as methods. What the platform does not have is
    /// left out.
    /// </summary>
    private static void Read(CXCursor declaration)
    {
        var children = Children(declaration);
        var name = declaration.Kind == CXCursorKind.CXCursor_ObjCCategoryDecl
            ? children.First(c => c.Kind == CXCursorKind.CXCursor_ObjCClassRef).Spelling.ToString()
            : declaration.Spelling.ToString();
        if ((!name.StartsWith("MTL", StringComparison.Ordinal) && !name.StartsWith("CAMetal", StringComparison.Ordinal) && !used.Contains(name))
            || declaration.Availability == CXAvailabilityKind.CXAvailability_NotAvailable)
        {
            return;
        }

        switch (declaration.Kind)
        {
            case CXCursorKind.CXCursor_ObjCInterfaceDecl:
            case CXCursorKind.CXCursor_ObjCProtocolDecl:
            case CXCursorKind.CXCursor_ObjCCategoryDecl:
                if (!Classes.TryGetValue(name, out var type))
                {
                    Classes.Add(name, type = new Class(new(StringComparer.Ordinal), new(StringComparer.Ordinal)));
                }

                var own = ReadMember(declaration, null);
                foreach (var child in children)
                {
                    switch (child.Kind)
                    {
                        case CXCursorKind.CXCursor_ObjCSuperClassRef:
                        case CXCursorKind.CXCursor_ObjCProtocolRef:
                            type.Bases.Add(child.Spelling.ToString());
                            break;
                        case CXCursorKind.CXCursor_ObjCInstanceMethodDecl when child.Availability != CXAvailabilityKind.CXAvailability_NotAvailable:
                            type.Methods.TryAdd($"-{child.Spelling}", ReadMember(child, own));
                            break;
                        case CXCursorKind.CXCursor_ObjCClassMethodDecl when child.Availability != CXAvailabilityKind.CXAvailability_NotAvailable:
                            type.Methods.TryAdd($"+{child.Spelling}", ReadMember(child, own));
                            break;
                    }
                }

                break;
            case CXCursorKind.CXCursor_FunctionDecl:
                Functions.TryAdd(name, ReadMember(declaration, null));
                break;
            case CXCursorKind.CXCursor_VarDecl:
                Constants.TryAdd(name, ReadMember(declaration, null));
                break;
            case CXCursorKind.CXCursor_EnumDecl when declaration.IsDefinition:
                Enums.TryAdd(name, new(
                    children.Where(c => c.Kind == CXCursorKind.CXCursor_EnumConstantDecl && c.Availability != CXAvailabilityKind.CXAvailability_NotAvailable)
                        .ToDictionary(c => c.Spelling.ToString(), c => c.EnumConstantDeclValue),
                    StringComparer.Ordinal));
                break;
            case CXCursorKind.CXCursor_TypedefDecl when declaration.Type.CanonicalType.kind == CXTypeKind.CXType_Record:
                Structs.TryAdd(name, new Struct(declaration.Type.CanonicalType.GetObjCEncoding().ToString(), declaration.Type.SizeOf));
                break;
        }
    }

    /// <summary>
    /// The encoding of a declaration and the versions that say when it came and when it was
    /// deprecated, which can be those of its class.
    /// </summary>
    private static Member ReadMember(CXCursor declaration, Member? parent)
    {
        var versions = new CXPlatformAvailability[32];
        var count = declaration.GetPlatformAvailability(out _, out _, out _, out _, versions);
        var own = versions.Take(count).FirstOrDefault(v => v.Platform.ToString() == platform);
        return new Member(
            declaration.DeclObjCTypeEncoding.ToString(),
            Version(own.Introduced) ?? parent?.Introduced,
            Version(own.Deprecated) ?? parent?.Deprecated);

        static string? Version(CXVersion version) => version.Major > 0 ? $"{version.Major}.{Math.Max(version.Minor, 0)}" : null;
    }

    private sealed record Member(string Encoding, string? Introduced, string? Deprecated);

    private sealed record Class(SortedSet<string> Bases, SortedDictionary<string, Member> Methods);

    private sealed record Struct(string Encoding, long Size);
}
