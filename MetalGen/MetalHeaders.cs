using System.Text;
using System.Text.RegularExpressions;
using ClangSharp.Interop;

namespace MetalGen;

/// <summary>
/// Reads metal-cpp with clang. The other Evergine bindings use CppAst, which is built on it, but
/// CppAst keeps neither the bodies of the methods, where the selectors are, nor the aliases that
/// give a flag its type.
/// </summary>
public sealed unsafe partial class MetalHeaders
{
    /// <summary>
    /// The C++ namespaces that hold Apple's API, which are also the prefixes of Apple's names.
    /// </summary>
    private static readonly string[] Namespaces = ["NS", "MTL", "MTL4", "MTLFX", "MTL4FX", "CA"];

    /// <summary>
    /// Written by hand in the Runtime folder, or with a better counterpart in .NET.
    /// </summary>
    private static readonly string[] ExcludedClasses = ["NSObject", "NSAutoreleasePool", "NSFastEnumeration", "NSCondition"];

    private readonly List<MetalEnum> enums = [];
    private readonly List<MetalStruct> structs = [];
    private readonly List<MetalConstant> constants = [];
    private readonly List<MetalFunction> functions = [];
    private readonly List<MetalClass> classes = [];
    private readonly HashSet<string> flags = [];
    private readonly Dictionary<string, string> selectors = [];

    /// <summary>
    /// Parses against the stub system headers and a fixed Apple target, so no SDK is needed and
    /// the result does not depend on the machine. Any error of clang is fatal. Every header is
    /// included, because Metal.hpp leaves some out: MTL4AccelerationStructure.hpp, for one. The
    /// symbols of the frameworks are declared one by one inside extern "C".
    /// </summary>
    public MetalHeaders(string headersPath)
    {
        var includes = new StringBuilder();
        foreach (var file in Directory.GetFiles(Path.Combine(headersPath, "metal-cpp"), "*.hpp", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            includes.Append($"#include \"{file.Replace('\\', '/')}\"\n");
            foreach (Match match in SelectorDefinition().Matches(File.ReadAllText(file)))
            {
                this.selectors.Add($"{match.Groups[1].Value}::{match.Groups[2].Value}", match.Groups[3].Value);
            }
        }

        string[] arguments =
        [
            "-xc++",
            "-std=c++17",
            "-nostdinc",
            "-nostdinc++",
            "--target=arm64-apple-macosx27.0",
            $"-I{Path.Combine(headersPath, "stubs")}",
            $"-I{Path.Combine(headersPath, "metal-cpp")}",
        ];

        using var index = CXIndex.Create();
        using var source = CXUnsavedFile.Create("metal.hpp", includes.ToString());
        var result = CXTranslationUnit.TryParse(index, "metal.hpp", arguments, [source], CXTranslationUnit_Flags.CXTranslationUnit_None, out var unit);
        if (result != CXErrorCode.CXError_Success)
        {
            throw new GenerationException($"clang could not read the headers: {result}.");
        }

        using (unit)
        {
            var errors = Enumerable.Range(0, (int)unit.NumDiagnostics).Select(i => unit.GetDiagnostic((uint)i))
                .Where(d => d.Severity >= CXDiagnosticSeverity.CXDiagnostic_Error)
                .Select(d => d.Format(CXDiagnostic.DefaultDisplayOptions).ToString())
                .ToArray();
            if (errors.Length > 0)
            {
                throw new GenerationException(string.Join('\n', errors));
            }

            foreach (var space in Children(unit.Cursor).Where(c => c.Kind == CXCursorKind.CXCursor_Namespace && Namespaces.Contains(c.Spelling.ToString())))
            {
                foreach (var declaration in Children(space).SelectMany(c => c.Kind == CXCursorKind.CXCursor_LinkageSpec ? Children(c) : [c]))
                {
                    this.Read(space.Spelling.ToString(), declaration);
                }
            }
        }

        foreach (var (owner, selector) in Corrections.Removed)
        {
            var i = this.classes.FindIndex(c => c.Name == owner && c.Methods.Any(m => m.Selector == selector));
            if (i < 0)
            {
                throw new GenerationException($"metal-cpp no longer has {owner}.{selector}: delete it from Corrections.");
            }

            this.classes[i] = this.classes[i] with { Methods = this.classes[i].Methods.Where(m => m.Selector != selector).ToArray() };
        }

        var repeated = Corrections.AddedClasses.Select(c => c.Name).Intersect(this.classes.Select(c => c.Name))
            .Concat(Corrections.AddedConstants.Intersect(this.constants).Select(c => c.Namespace + c.Name)).ToArray();
        if (repeated.Length > 0)
        {
            throw new GenerationException($"metal-cpp already has {string.Join(", ", repeated)}: delete it from Corrections.");
        }

        this.classes.AddRange(Corrections.AddedClasses);
        this.constants.AddRange(Corrections.AddedConstants);
        foreach (var method in Corrections.Added)
        {
            var i = this.classes.FindIndex(c => c.Name == method.Owner && c.Methods.All(m => m.Selector != method.Selector));
            if (i < 0)
            {
                throw new GenerationException($"metal-cpp already has {method.Owner}.{method.Selector}: delete it from Corrections.");
            }

            this.classes[i] = this.classes[i] with { Methods = [.. this.classes[i].Methods, method] };
        }
    }

    /// <summary>
    /// Everything is sorted by name, so the output only changes when the API does, and not when
    /// Apple moves a declaration.
    /// </summary>
    public IEnumerable<MetalEnum> Enums => this.enums.OrderBy(e => e.Name, StringComparer.Ordinal);

    public IEnumerable<MetalStruct> Structs => this.structs.OrderBy(s => s.Name, StringComparer.Ordinal);

    public IEnumerable<MetalConstant> Constants => this.constants.OrderBy(c => c.Namespace, StringComparer.Ordinal).ThenBy(c => c.Name, StringComparer.Ordinal);

    public IEnumerable<MetalFunction> Functions => this.functions.OrderBy(f => f.Namespace, StringComparer.Ordinal).ThenBy(f => f.Name, StringComparer.Ordinal);

    public IEnumerable<MetalClass> Classes => this.classes.OrderBy(c => c.Name, StringComparer.Ordinal);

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
    /// Apple's name of a type: metal-cpp turned its prefix into a namespace.
    /// </summary>
    private static string Name(CXCursor declaration)
    {
        var parent = declaration.SemanticParent;
        return (parent.Kind == CXCursorKind.CXCursor_Namespace ? parent.Spelling.ToString() : string.Empty) + declaration.Spelling;
    }

    /// <summary>
    /// Reads a declaration of a namespace. _MTL_OPTIONS declares an anonymous enum whose underlying
    /// type is an alias with its name, and the functions of NS are shortcuts to NSBundle.
    /// </summary>
    private void Read(string space, CXCursor declaration)
    {
        switch (declaration.Kind)
        {
            case CXCursorKind.CXCursor_EnumDecl:
                var type = declaration.EnumDecl_IntegerType;
                var isFlags = declaration.IsAnonymous;
                var name = isFlags ? Name(Desugar(type).Declaration) : Name(declaration);
                var underlying = Corrections.Underlying.GetValueOrDefault(name) ?? this.Value(type) switch { "nuint" => "ulong", "nint" => "long", var other => other };
                this.enums.Add(new MetalEnum(space, name, underlying, isFlags, Children(declaration)
                    .Where(c => c.Kind == CXCursorKind.CXCursor_EnumConstantDecl)
                    .Select(c => (c.Spelling.ToString(), (long)c.EnumConstantDeclValue))
                    .ToArray()));
                if (isFlags)
                {
                    this.flags.Add(name);
                }

                break;
            case CXCursorKind.CXCursor_StructDecl when declaration.IsDefinition:
                this.CheckNaturalLayout(declaration);
                this.structs.Add(new MetalStruct(Name(declaration), declaration.Type.SizeOf, Fields(declaration).Select(f => f.Type.CanonicalType.kind == CXTypeKind.CXType_ConstantArray
                    ? new MetalField(f.Spelling.ToString(), this.Value(f.Type.ArrayElementType), f.Type.ArraySize)
                    : new MetalField(f.Spelling.ToString(), this.Value(f.Type), 0)).ToArray()));
                break;
            case CXCursorKind.CXCursor_VarDecl:
                using (var value = declaration.Evaluate)
                {
                    this.constants.Add(new MetalConstant(
                        space,
                        declaration.Spelling.ToString(),
                        this.Translate(declaration.Type).Type,
                        value.Kind == CXEvalResultKind.CXEval_Int ? value.AsLongLong : null));
                }

                break;
            case CXCursorKind.CXCursor_FunctionDecl when space != "NS":
                var parameters = Enumerable.Range(0, declaration.NumArguments).Select(i => declaration.GetArgument((uint)i)).ToArray();
                if (!parameters.Any(p => IsFunction(p.Type)))
                {
                    this.functions.Add(new MetalFunction(
                        space,
                        declaration.Spelling.ToString(),
                        this.Translate(declaration.ResultType),
                        parameters.Select((p, i) => (this.Translate(p.Type), Names.Parameter(p.Spelling.ToString(), i))).ToArray()));
                }

                break;
            case CXCursorKind.CXCursor_ClassDecl when declaration.IsDefinition && !ExcludedClasses.Contains(Name(declaration)):
                this.ReadClass(declaration);
                break;
        }
    }

    /// <summary>
    /// Reads a class. Its base is the second argument of the template that adds retain and release.
    /// The methods with a std::function are left out, because they repeat another one with a block,
    /// and so are the ones with an NSCoder, which is not in metal-cpp. Of the methods with a second,
    /// deprecated name, the one that stays is the one that reads as the selector.
    /// </summary>
    private void ReadClass(CXCursor declaration)
    {
        var name = Name(declaration);
        var parent = Children(declaration).First(c => c.Kind == CXCursorKind.CXCursor_CXXBaseSpecifier).Type.CanonicalType;
        var parentName = parent.NumTemplateArguments > 1 ? Name(parent.GetTemplateArgument(1).AsType.Declaration) : Name(parent.Declaration);

        string receiver = null;
        var methods = new List<MetalMethod>();
        foreach (var method in Children(declaration).Where(c => c.Kind == CXCursorKind.CXCursor_CXXMethod))
        {
            var (selector, target, isSafe) = this.ReadBody(method.Definition);
            var parameters = Enumerable.Range(0, method.NumArguments).Select(i => method.GetArgument((uint)i)).ToArray();
            if (selector == null)
            {
                if (!parameters.Any(p => IsFunction(p.Type)))
                {
                    throw new GenerationException($"{name}.{method.Spelling} has no selector.");
                }

                continue;
            }

            if (selector.Count(c => c == ':') != parameters.Length || (target != null) != method.CXXMethod_IsStatic)
            {
                throw new GenerationException($"{name}.{method.Spelling} does not match {selector}.");
            }

            receiver ??= target;
            methods.Add(new MetalMethod(
                name,
                method.Spelling.ToString(),
                selector,
                method.CXXMethod_IsStatic,
                method.CXXMethod_IsConst,
                isSafe,
                this.Translate(method.ResultType),
                method.ResultType.CanonicalType.kind == CXTypeKind.CXType_Record ? method.ResultType.SizeOf : 0,
                parameters.Select((p, i) => (this.Translate(p.Type), Names.Parameter(p.Spelling.ToString(), i))).ToArray()));
        }

        this.classes.Add(new MetalClass(
            name,
            ExcludedClasses.Contains(parentName) ? "NSObject" : parentName,
            parent.Declaration.Spelling.ToString() is "Copying" or "SecureCoding",
            receiver,
            methods.Where(m => m.Selector != "initWithCoder:")
                .GroupBy(m => (m.Selector, m.IsStatic))
                .Select(g => g.FirstOrDefault(m => m.Name == g.Key.Selector.Split(':')[0]) ?? g.First())
                .ToArray()));
    }

    /// <summary>
    /// Reads what a method sends. The selectors and classes are variables of the namespaces
    /// Private::Selector and Private::Class; alloc and init have helpers of their own.
    /// </summary>
    private (string Selector, string Class, bool IsSafe) ReadBody(CXCursor definition)
    {
        string selector = null, receiver = null;
        var isSafe = false;
        definition.VisitChildren(
            (child, _, _) =>
            {
                var target = child.Referenced;
                var parent = target.SemanticParent;
                var name = target.Spelling.ToString();
                switch (parent.Spelling.ToString())
                {
                    case "Selector" when name.StartsWith("s_k", StringComparison.Ordinal):
                        selector ??= this.selectors[$"{parent.SemanticParent.SemanticParent.Spelling}::{name[3..]}"];
                        break;
                    case "Class" when name.StartsWith("s_k", StringComparison.Ordinal):
                        receiver ??= name[3..];
                        break;
                    case "Object" when name is "alloc" or "init":
                        selector ??= name;
                        break;
                    case "Object" when name is "sendMessageSafe":
                        isSafe = true;
                        break;
                }

                return CXChildVisitResult.CXChildVisit_Recurse;
            },
            default);

        return (selector, receiver, isSafe);
    }

    /// <summary>
    /// The type of a parameter or a result. A pointer to constant objects is an array of them; to
    /// objects, somewhere to leave one. The delegate of a block has no pointers, which C# does not
    /// allow there.
    /// </summary>
    private Translation Translate(CXType type)
    {
        type = Desugar(type);
        switch (type.CanonicalType.kind)
        {
            case CXTypeKind.CXType_Void:
                return new("void", Passing.Plain);
            case CXTypeKind.CXType_Bool:
                return new("bool", Passing.Bool);
            case CXTypeKind.CXType_BlockPointer:
                var function = type.CanonicalType.PointeeType;
                var callback = string.Join(", ", Enumerable.Range(0, function.NumArgTypes)
                    .Select(i => this.Translate(function.GetArgType((uint)i)).Type)
                    .Select(t => t.EndsWith('*') ? "nint" : t));
                return new("ObjCBlock", Passing.Handle, false, callback.Length == 0 ? "Action" : $"Action<{callback}>");
            case CXTypeKind.CXType_Record when type.Declaration.Spelling.ToString() == "float4x4":
                return new("System.Numerics.Matrix4x4", Passing.Matrix);
            case CXTypeKind.CXType_Pointer or CXTypeKind.CXType_IncompleteArray:
                break;
            default:
                return new(this.Value(type), Passing.Plain);
        }

        type = type.CanonicalType.kind == CXTypeKind.CXType_Pointer ? type.CanonicalType.PointeeType : type.ArrayElementType;
        var canonical = type.CanonicalType;
        switch (canonical.kind)
        {
            case CXTypeKind.CXType_Void:
                return new("void*", Passing.Plain);
            case CXTypeKind.CXType_Char_S:
                return new("byte*", Passing.Plain);
            case CXTypeKind.CXType_Pointer:
                var element = this.Translate(canonical).Type;
                return canonical.PointeeType.IsConstQualified ? new($"{element}*", Passing.Plain) : new(element, Passing.Out);
            case CXTypeKind.CXType_Record when canonical.Declaration.Spelling.ToString() == "Enumerator":
                return new("NSEnumerator", Passing.Handle);
            case CXTypeKind.CXType_Record when canonical.Declaration.Kind == CXCursorKind.CXCursor_ClassDecl:
                return new(Name(canonical.Declaration), Passing.Handle);
            case CXTypeKind.CXType_Record when canonical.SizeOf < 0:
                return new("nint", Passing.Plain);
            default:
                return new($"{this.Value(type)}*", Passing.Plain, !type.IsConstQualified);
        }
    }

    /// <summary>
    /// The C# type of a value. NSUInteger is `unsigned long` on every Apple platform, hence nuint.
    /// </summary>
    private string Value(CXType type)
    {
        type = Desugar(type);
        return type.kind switch
        {
            CXTypeKind.CXType_Typedef when this.flags.Contains(Name(type.Declaration)) => Name(type.Declaration),
            CXTypeKind.CXType_Typedef => this.Value(type.Declaration.TypedefDeclUnderlyingType),
            CXTypeKind.CXType_Enum or CXTypeKind.CXType_Record => Name(type.Declaration),
            CXTypeKind.CXType_Pointer => "nint",
            CXTypeKind.CXType_Unexposed => this.Value(type.CanonicalType),
            CXTypeKind.CXType_Bool or CXTypeKind.CXType_UChar => "byte",
            CXTypeKind.CXType_Char_S or CXTypeKind.CXType_SChar => "sbyte",
            CXTypeKind.CXType_Short => "short",
            CXTypeKind.CXType_UShort => "ushort",
            CXTypeKind.CXType_Int => "int",
            CXTypeKind.CXType_UInt => "uint",
            CXTypeKind.CXType_Long => "nint",
            CXTypeKind.CXType_ULong => "nuint",
            CXTypeKind.CXType_LongLong => "long",
            CXTypeKind.CXType_ULongLong => "ulong",
            CXTypeKind.CXType_Float => "float",
            CXTypeKind.CXType_Double => "double",
            _ => throw new GenerationException($"Cannot translate the type {type} ({type.kind})."),
        };
    }

    private static bool IsFunction(CXType type) => type.CanonicalType.Spelling.ToString().Contains("std::function");

    /// <summary>
    /// Removes the namespace a type was written with, but not its alias.
    /// </summary>
    private static CXType Desugar(CXType type) => type.kind == CXTypeKind.CXType_Elaborated ? Desugar(type.NamedType) : type;

    /// <summary>
    /// The fields of a struct. Some vectors are a union of named components and an array: the
    /// components are the ones that remain.
    /// </summary>
    private static IEnumerable<CXCursor> Fields(CXCursor type) => Children(type)
        .Where(c => c.Kind is CXCursorKind.CXCursor_FieldDecl or CXCursorKind.CXCursor_UnionDecl or CXCursorKind.CXCursor_StructDecl)
        .Take(type.Kind == CXCursorKind.CXCursor_UnionDecl ? 1 : int.MaxValue)
        .SelectMany(c => c.Kind == CXCursorKind.CXCursor_FieldDecl ? [c] : Fields(c));

    /// <summary>
    /// metal-cpp declares its structs packed and Apple's headers do not. The binding keeps the
    /// natural layout, and the generation fails if both ever stop being the same.
    /// </summary>
    private void CheckNaturalLayout(CXCursor type)
    {
        var offset = 0L;
        foreach (var field in Fields(type))
        {
            var alignment = Alignment(field.Type);
            offset = (offset + alignment - 1) / alignment * alignment;
            if (offset * 8 != field.OffsetOfField)
            {
                throw new GenerationException($"{Name(type)}.{field.Spelling} is at bit {field.OffsetOfField}, and its natural offset is {offset} bytes.");
            }

            offset += field.Type.SizeOf;
        }

        var natural = (offset + Alignment(type.Type) - 1) / Alignment(type.Type) * Alignment(type.Type);
        if (natural != type.Type.SizeOf)
        {
            throw new GenerationException($"{Name(type)} takes {type.Type.SizeOf} bytes, and its natural size is {natural}.");
        }

        static long Alignment(CXType type) => type.CanonicalType.kind switch
        {
            CXTypeKind.CXType_ConstantArray => Alignment(type.CanonicalType.ArrayElementType),
            CXTypeKind.CXType_Record => Fields(type.CanonicalType.Declaration).Max(f => Alignment(f.Type)),
            _ => type.AlignOf,
        };
    }

    [GeneratedRegex("""_(NS|MTL|MTLFX|CA)_PRIVATE_DEF_SEL\s*\(\s*(\w+)\s*,\s*"([^"]*)"\s*\)""")]
    private static partial Regex SelectorDefinition();
}
