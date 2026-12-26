#nullable enable
using System.Text.Json;

namespace MetalGen;

public sealed record SdkMember(string Encoding, string? Introduced, string? Deprecated);

public sealed record SdkClass(string[] Bases, Dictionary<string, SdkMember> Methods);

public sealed record SdkStruct(string Encoding, long Size);

/// <summary>
/// What an SDK of Apple declares, as Coverage/SdkInventory writes it.
/// </summary>
public sealed record Sdk(
    Dictionary<string, SdkClass> Classes,
    Dictionary<string, SdkMember> Functions,
    Dictionary<string, SdkMember> Constants,
    Dictionary<string, Dictionary<string, long?>> Enums,
    Dictionary<string, SdkStruct> Structs)
{
    public static Sdk Read(string path) => JsonSerializer.Deserialize<Sdk>(File.ReadAllText(path), JsonSerializerOptions.Web)!;

    /// <summary>
    /// A type and everything it inherits from, the closest first.
    /// </summary>
    public IEnumerable<string> Family(string type) =>
        this.Classes.TryGetValue(type, out var declaration) ? declaration.Bases.Where(b => b != type).SelectMany(this.Family).Prepend(type) : [type];
}
