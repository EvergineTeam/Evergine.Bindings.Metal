#nullable enable
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace MetalGen;

/// <summary>
/// Writes Coverage/COVERAGE.md, which compares this binding and the one of .NET for iOS and macOS
/// with everything that the SDKs of Apple declare.
/// </summary>
public static class CoverageReport
{
    private static readonly string[] Inherited = ["init", "initWithCoder:", "copyWithZone:", "encodeWithCoder:"];

    /// <summary>
    /// A member counts for a binding when it is in the class or in something the class inherits from.
    /// The binding of .NET changes the names of the values of the enums and the case of some types, so
    /// the values are compared by their number, and the types without looking at the case.
    /// </summary>
    public static string Generate(string folder)
    {
        var evergine = Read(folder, "evergine");
        var report = new StringBuilder();
        report.Append("# Coverage\n\n");
        report.Append($"What the SDKs 27.3 of Apple declare, compared with this binding and with .NET for iOS and macOS {Read(folder, "microsoft-macos").Version}.\n");
        report.Append("Written by `dotnet run --project MetalGen` from the inventories of this folder: do not edit it.\n\n");
        report.Append("- A method is a class and a selector. A property counts once to read it and once to write it.\n");
        report.Append("- **Declared is not tested**: this says what can be called, not what has been run.\n");
        report.Append("- The internal members of .NET for iOS and macOS count too, since its public methods use them.\n");
        report.Append("- Metal 4 is the classes that start with `MTL4`. Its additions to other classes count as Metal.\n");
        report.Append("- Not counted: Foundation, what comes from `NSObject`, `NSCopying` and `NSCoding`, and the C functions that are inline in the headers, which only fill a struct.\n");

        foreach (var (platform, title) in new[] { ("macos", "macOS"), ("ios", "iOS") })
        {
            var sdk = Sdk.Read(Path.Combine(folder, $"sdk-{platform}.json"));
            var microsoft = Read(folder, $"microsoft-{platform}");
            var methods = new List<(string Area, string Owner, string Name, bool Microsoft, bool Evergine)>();
            foreach (var (name, type) in sdk.Classes.Where(c => !c.Key.StartsWith("NS", StringComparison.Ordinal)))
            {
                var area = name.StartsWith("CA", StringComparison.Ordinal) ? "CAMetalLayer and CAMetalDisplayLink" : name.Contains("FX") ? "MetalFX" : name.StartsWith("MTL4", StringComparison.Ordinal) ? "Metal 4" : "Metal";
                var family = sdk.Family(name).ToArray();
                methods.AddRange(type.Methods.Keys.Where(m => !Inherited.Contains(m[1..])).Select(m => (
                    area,
                    name,
                    m,
                    family.Any(f => microsoft.Classes.TryGetValue(f, out var known) && (known.Contains(m) || known.Contains('?' + m[1..]))),
                    family.Any(f => evergine.Classes.TryGetValue(f, out var known) && known.Contains(m)))));
            }

            var values = microsoft.Enums.ToDictionary(e => e.Key, e => e.Value.Values.ToHashSet(), StringComparer.OrdinalIgnoreCase);
            var others = Compare("C functions", sdk.Functions.Keys.Where(f => !f.Contains("Make")), microsoft.Functions, evergine.Functions)
                .Concat(Compare("Constants", sdk.Constants.Keys, microsoft.Constants, evergine.Constants))
                .Concat(Compare("Structs", sdk.Structs.Keys, microsoft.Structs.Keys, evergine.Structs.Keys))
                .Concat(sdk.Enums.Where(e => !e.Key.StartsWith("NS", StringComparison.Ordinal)).SelectMany(e => e.Value.Select(v => (
                    Area: "Enum values",
                    Owner: e.Key,
                    Name: v.Key,
                    Microsoft: v.Value != null && values.TryGetValue(e.Key, out var known) && known.Contains(v.Value.Value),
                    Evergine: evergine.Enums.TryGetValue(e.Key, out var members) && members.ContainsKey(v.Key)))))
                .ToArray();

            report.Append($"\n## {title}\n\n");
            report.Append("| | Apple | Both | Only .NET for iOS and macOS | Only this binding | Neither | .NET for iOS and macOS | This binding |\n|---|---|---|---|---|---|---|---|\n");
            foreach (var group in methods.OrderBy(e => e.Area, StringComparer.Ordinal).Concat(methods.Select(e => e with { Area = "**All the methods**" })).Concat(others).GroupBy(e => e.Area))
            {
                double total = group.Count();
                report.Append(CultureInfo.InvariantCulture, $"| {group.Key} | {total:N0} | {group.Count(e => e.Microsoft && e.Evergine):N0} | {group.Count(e => e.Microsoft && !e.Evergine):N0} | {group.Count(e => !e.Microsoft && e.Evergine):N0} | {group.Count(e => !e.Microsoft && !e.Evergine):N0} | {group.Count(e => e.Microsoft) / total * 100:0.0} % | {group.Count(e => e.Evergine) / total * 100:0.0} % |\n");
            }

            foreach (var (heading, missing) in new[]
            {
                ("Not in this binding", methods.Concat(others).Where(e => !e.Evergine)),
                ("Not in .NET for iOS and macOS", methods.Concat(others).Where(e => !e.Microsoft)),
            })
            {
                report.Append($"\n### {heading}\n\n");
                foreach (var owner in missing.GroupBy(e => e.Owner))
                {
                    report.Append($"- {owner.Key}: {string.Join(", ", owner.Select(e => $"`{e.Name}`"))}\n");
                }
            }
        }

        return report.ToString();
    }

    private static Binding Read(string folder, string name) =>
        JsonSerializer.Deserialize<Binding>(File.ReadAllText(Path.Combine(folder, $"{name}.json")), JsonSerializerOptions.Web)!;

    private static IEnumerable<(string Area, string Owner, string Name, bool Microsoft, bool Evergine)> Compare(string area, IEnumerable<string> names, IEnumerable<string> microsoft, IEnumerable<string> evergine) =>
        names.Where(n => !n.StartsWith("NS", StringComparison.Ordinal)).Select(n => (area, area, n, microsoft.Contains(n, StringComparer.OrdinalIgnoreCase), evergine.Contains(n)));

    private sealed record Binding(
        string? Version,
        Dictionary<string, HashSet<string>> Classes,
        string[] Functions,
        string[] Constants,
        Dictionary<string, Dictionary<string, long>> Enums,
        Dictionary<string, string[]> Structs);
}
