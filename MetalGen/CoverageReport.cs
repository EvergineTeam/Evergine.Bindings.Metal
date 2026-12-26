#nullable enable
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace MetalGen;

/// <summary>
/// Something that an SDK declares, which bindings have it, and whether the tests of this one execute
/// it. That is null in what cannot be executed, such as a struct.
/// </summary>
public sealed record CoverageElement(string Area, string Owner, string Name, bool Microsoft, bool Evergine, bool? Executed)
{
    public bool IsMethod => this.Name[0] is '+' or '-';
}

/// <summary>
/// Writes Coverage/COVERAGE.md, which compares this binding and the one of .NET for iOS and macOS
/// with everything that the SDKs of Apple declare.
/// </summary>
public static class CoverageReport
{
    private static readonly string[] Inherited = ["init", "initWithCoder:", "copyWithZone:", "encodeWithCoder:"];

    public static string Generate(string folder)
    {
        var report = new StringBuilder();
        report.Append("# Coverage\n\n");
        report.Append($"What the SDKs 27.3 of Apple declare, compared with this binding and with .NET for iOS and macOS {Read(folder, "microsoft-macos").Version}.\n");
        report.Append("Written by `dotnet run --project MetalGen` from the inventories of this folder: do not edit it.\n\n");
        report.Append("- A method is a class and a selector. A property counts once to read it and once to write it.\n");
        report.Append("- **Declared is not tested**: the percentages of both bindings say what can be called.\n");
        report.Append("- Checked: the signature of everything that this binding declares is the one of the SDK, which `SdkTests` compares.\n");
        report.Append($"- Executed: the tests have called it in {Read(folder, "executed-macos").Where}, a virtual machine of GitHub Actions. What is for a later system or for another GPU cannot be executed there.\n");
        report.Append("- The internal members of .NET for iOS and macOS count too, since its public methods use them.\n");
        report.Append("- Metal 4 is the classes that start with `MTL4`. Its additions to other classes count as Metal.\n");
        report.Append("- Not counted: Foundation, what comes from `NSObject`, `NSCopying` and `NSCoding`, and the C functions that are inline in the headers, which only fill a struct.\n");

        foreach (var (platform, title) in new[] { ("macos", "macOS"), ("ios", "iOS") })
        {
            var elements = Elements(folder, platform);
            report.Append($"\n## {title}\n\n");
            report.Append("| | Apple | Both | Only .NET for iOS and macOS | Only this binding | Neither | .NET for iOS and macOS | This binding | Executed |\n|---|---|---|---|---|---|---|---|---|\n");
            foreach (var group in elements.Where(e => e.IsMethod).OrderBy(e => e.Area, StringComparer.Ordinal)
                .Concat(elements.Where(e => e.IsMethod).Select(e => e with { Area = "**All the methods**" }))
                .Concat(elements.Where(e => !e.IsMethod))
                .GroupBy(e => e.Area))
            {
                double total = group.Count();
                report.Append(CultureInfo.InvariantCulture, $"| {group.Key} | {total:N0} | {group.Count(e => e.Microsoft && e.Evergine):N0} | {group.Count(e => e.Microsoft && !e.Evergine):N0} | {group.Count(e => !e.Microsoft && e.Evergine):N0} | {group.Count(e => !e.Microsoft && !e.Evergine):N0} | {group.Count(e => e.Microsoft) / total * 100:0.0} % | {group.Count(e => e.Evergine) / total * 100:0.0} % | {(group.All(e => e.Executed == null) ? "-" : $"{group.Count(e => e.Executed == true):N0}")} |\n");
            }

            report.Append("\n### Not in this binding\n\n");
            foreach (var element in elements.Where(e => !e.Evergine))
            {
                report.Append($"- `{element.Name}`: {Corrections.LeftOut.GetValueOrDefault(element.Name, "missing")}.\n");
            }

            report.Append("\n### Not in .NET for iOS and macOS\n\n");
            foreach (var owner in elements.Where(e => !e.Microsoft).GroupBy(e => e.Owner))
            {
                report.Append($"- {owner.Key}: {string.Join(", ", owner.Select(e => $"`{e.Name}`"))}\n");
            }
        }

        return report.ToString();
    }

    /// <summary>
    /// Everything that an SDK declares, and who has it. A member counts for a binding when it is in
    /// the class or in something the class inherits from. The binding of .NET changes the names of the
    /// values of the enums and the case of some types, so the values are compared by their number, and
    /// the types without looking at the case.
    /// </summary>
    public static CoverageElement[] Elements(string folder, string platform)
    {
        var sdk = Sdk.Read(Path.Combine(folder, $"sdk-{platform}.json"));
        var microsoft = Read(folder, $"microsoft-{platform}");
        var evergine = Read(folder, "evergine");
        var executed = File.Exists(Path.Combine(folder, $"executed-{platform}.json")) ? Read(folder, $"executed-{platform}") : null;
        var elements = new List<CoverageElement>();
        foreach (var (name, type) in sdk.Classes.Where(c => !c.Key.StartsWith("NS", StringComparison.Ordinal)))
        {
            var area = name.StartsWith("CA", StringComparison.Ordinal) ? "CAMetalLayer and CAMetalDisplayLink" : name.Contains("FX") ? "MetalFX" : name.StartsWith("MTL4", StringComparison.Ordinal) ? "Metal 4" : "Metal";
            var family = sdk.Family(name).ToArray();
            elements.AddRange(type.Methods.Keys.Where(m => !Inherited.Contains(m[1..])).Select(m => new CoverageElement(
                area,
                name,
                m,
                family.Any(f => microsoft.Classes.TryGetValue(f, out var known) && (known.Contains(m) || known.Contains('?' + m[1..]))),
                family.Any(f => evergine.Classes.TryGetValue(f, out var known) && known.Contains(m)),
                executed == null ? null : family.Any(f => executed.Classes.TryGetValue(f, out var known) && known.Contains(m)))));
        }

        foreach (var (area, names, theirs, ours, run) in new (string, IEnumerable<string>, IEnumerable<string>, IEnumerable<string>, string[]?)[]
        {
            ("C functions", sdk.Functions.Keys.Where(f => !f.Contains("Make")), microsoft.Functions, evergine.Functions, executed?.Functions),
            ("Constants", sdk.Constants.Keys, microsoft.Constants, evergine.Constants, executed?.Constants),
            ("Structs", sdk.Structs.Keys, microsoft.Structs.Keys, evergine.Structs.Keys, null),
        })
        {
            elements.AddRange(names.Where(n => !n.StartsWith("NS", StringComparison.Ordinal))
                .Select(n => new CoverageElement(area, area, n, theirs.Contains(n, StringComparer.OrdinalIgnoreCase), ours.Contains(n), run?.Contains(n))));
        }

        var values = microsoft.Enums.ToDictionary(e => e.Key, e => e.Value.Values.ToHashSet(), StringComparer.OrdinalIgnoreCase);
        elements.AddRange(sdk.Enums.Where(e => !e.Key.StartsWith("NS", StringComparison.Ordinal)).SelectMany(e => e.Value.Select(v => new CoverageElement(
            "Enum values",
            e.Key,
            v.Key,
            v.Value != null && values.TryGetValue(e.Key, out var known) && known.Contains(v.Value.Value),
            evergine.Enums.TryGetValue(e.Key, out var members) && members.ContainsKey(v.Key),
            null))));
        return elements.ToArray();
    }

    private static Binding Read(string folder, string name) =>
        JsonSerializer.Deserialize<Binding>(File.ReadAllText(Path.Combine(folder, $"{name}.json")), JsonSerializerOptions.Web)!;

    private sealed record Binding(
        string? Version,
        string? Where,
        Dictionary<string, HashSet<string>> Classes,
        string[] Functions,
        string[] Constants,
        Dictionary<string, Dictionary<string, long>> Enums,
        Dictionary<string, string[]> Structs);
}
