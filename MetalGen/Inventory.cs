using System.Text.Json;

namespace MetalGen;

/// <summary>
/// Lists what the binding covers, with Apple's names, to compare it with the SDK and with other
/// bindings.
/// </summary>
public static class Inventory
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, NewLine = "\n" };

    /// <summary>
    /// The selectors carry the sign of Objective-C: a plus for the class and a minus for the object.
    /// </summary>
    public static string Generate(MetalHeaders headers) => JsonSerializer.Serialize(
        new
        {
            classes = headers.Classes.ToDictionary(
                c => c.Name,
                c => c.Methods.Select(m => $"{(m.IsStatic ? '+' : '-')}{m.Selector}").Distinct().Order(StringComparer.Ordinal)),
            functions = headers.Functions.Select(f => f.Namespace + f.Name),
            constants = headers.Constants.Select(c => c.Namespace + c.Name),
            enums = headers.Enums.ToDictionary(e => e.Name, e => e.Members.ToDictionary(m => e.Namespace + m.Name, m => m.Value)),
            structs = headers.Structs.ToDictionary(s => s.Name, s => s.Fields.Select(f => f.Name)),
        },
        Options) + "\n";
}
