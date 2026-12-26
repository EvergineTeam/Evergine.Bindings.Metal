using System.Text.RegularExpressions;

namespace MetalGen;

/// <summary>
/// Turns the names of metal-cpp into C#.
/// </summary>
public static partial class Names
{
    private static readonly HashSet<string> Keywords = ["base", "default", "delegate", "event", "fixed", "in", "lock", "object", "out", "params", "ref", "string"];

    /// <summary>
    /// The name of a member, with the capital letter that is usual in C#.
    /// </summary>
    public static string Pascal(string name) => char.ToUpperInvariant(name[0]) + name[1..];

    /// <summary>
    /// The name of a property: Apple reads headless with isHeadless.
    /// </summary>
    public static string Property(string getter) => getter.StartsWith("is", StringComparison.Ordinal) && char.IsUpper(getter[2]) ? getter[2..] : Pascal(getter);

    /// <summary>
    /// The name of a parameter. NS::String and the like call theirs pName.
    /// </summary>
    public static string Parameter(string name, int index) => name switch
    {
        "" => $"argument{index}",
        ['p', >= 'A' and <= 'Z', ..] => Escape(char.ToLowerInvariant(name[1]) + name[2..]),
        _ => Escape(name),
    };

    /// <summary>
    /// The field that holds a selector.
    /// </summary>
    public static string Selector(string selector) => Escape(selector.Replace(':', '_'));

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

    private static string Escape(string name) => Keywords.Contains(name) ? "@" + name : name;

    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z][a-z]+|[0-9]+|[a-z]+")]
    private static partial Regex Word();
}
