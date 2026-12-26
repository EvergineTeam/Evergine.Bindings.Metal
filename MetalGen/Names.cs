using System.Text.RegularExpressions;
using CppAst;

namespace MetalGen;

/// <summary>
/// Translates metal-cpp names and types to C#.
/// </summary>
public static partial class Names
{
    /// <summary>
    /// Apple's name of a type: metal-cpp turned its prefix into a namespace.
    /// </summary>
    public static string Type(ICppContainer parent, string name) => ((CppNamespace)parent).Name + name;

    /// <summary>
    /// The name of an enum. The ones declared with _MTL_OPTIONS are anonymous, and take their name
    /// from the typedef that is their underlying type.
    /// </summary>
    public static string Enum(CppEnum type) => type.IsAnonymous ? ((CppTypedef)type.IntegerType).Name : type.Name;

    /// <summary>
    /// Drops from the members of an enum the words they all share with its name, taking plurals as
    /// equal: StageVertex, in Stages, is Vertex. A member that would start with a digit gets an
    /// underscore, as in the rest of the Evergine bindings.
    /// </summary>
    public static string[] Members(string enumName, IReadOnlyList<string> members)
    {
        var words = Word().Matches(enumName).Select(m => m.Value).ToArray();
        for (var count = words.Length; count > 0; count--)
        {
            var prefix = string.Concat(words.Take(count));
            foreach (var candidate in new[] { prefix, prefix.TrimEnd('s') })
            {
                if (members.All(m => m.StartsWith(candidate, StringComparison.Ordinal) && m.Length > candidate.Length && !char.IsLower(m[candidate.Length])))
                {
                    return members.Select(m => m[candidate.Length..].TrimStart('_')).Select(m => char.IsDigit(m[0]) ? "_" + m : m).ToArray();
                }
            }
        }

        return members.ToArray();
    }

    /// <summary>
    /// The C# type for a value: a field, or the underlying type of an enum. NSUInteger is
    /// `unsigned long` on every Apple platform, hence nuint.
    /// </summary>
    public static string Value(CppType type) => type switch
    {
        CppTypedef { Name: "UInteger" or "Integer" } t => Value(t.ElementType),
        CppTypedef { Parent: CppNamespace parent } t when parent.Enums.Any(e => e.IsAnonymous && ReferenceEquals(e.IntegerType, t)) => Type(parent, t.Name),
        CppTypedef t => Value(t.ElementType),
        CppQualifiedType t => Value(t.ElementType),
        CppPointerType => "nint",
        CppEnum t => Type(t.Parent, Enum(t)),
        CppClass { ClassKind: CppClassKind.Struct } t => Type(t.Parent, t.Name),
        CppPrimitiveType t => t.Kind switch
        {
            CppPrimitiveKind.Bool => "byte",
            CppPrimitiveKind.UnsignedChar => "byte",
            CppPrimitiveKind.Short => "short",
            CppPrimitiveKind.UnsignedShort => "ushort",
            CppPrimitiveKind.Int => "int",
            CppPrimitiveKind.UnsignedInt => "uint",
            CppPrimitiveKind.Long => "nint",
            CppPrimitiveKind.UnsignedLong => "nuint",
            CppPrimitiveKind.LongLong => "long",
            CppPrimitiveKind.UnsignedLongLong => "ulong",
            CppPrimitiveKind.Float => "float",
            CppPrimitiveKind.Double => "double",
            _ => throw new GenerationException($"Unknown primitive type {t}."),
        },
        _ => throw new GenerationException($"Cannot translate the type {type} ({type.TypeKind})."),
    };

    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z][a-z]+|[0-9]+|[a-z]+")]
    private static partial Regex Word();
}
