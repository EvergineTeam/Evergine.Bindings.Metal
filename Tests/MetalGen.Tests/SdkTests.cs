#nullable enable
using System.Text;
using System.Text.Json;
using Xunit;

namespace MetalGen.Tests;

/// <summary>
/// Compares the binding with what the headers of Apple's SDKs declare, which Coverage/SdkInventory
/// reads. Every type becomes a letter, the one Objective-C gives it, and a struct the letters of its
/// fields, where a pointer is a nint.
/// </summary>
public class SdkTests
{
    private static readonly MetalHeaders Headers = new(Path.Combine(AppContext.BaseDirectory, "Headers"));
    private static readonly Dictionary<string, Sdk> Sdks = new[] { "macos", "ios" }.ToDictionary(p => p, Read);

    /// <summary>
    /// alloc and init come from NSObject, and layer from CALayer, which the inventories do not have.
    /// </summary>
    [Fact]
    public void EveryMethodHasTheSignatureOfTheSdk()
    {
        var wrong = new List<string>();
        foreach (var method in Headers.Classes.SelectMany(c => c.Methods))
        {
            var selector = $"{(method.IsStatic ? '+' : '-')}{method.Selector}";
            var declarations = Sdks.Select(s => (Platform: s.Key, Encoding: Find(s.Value, method.Owner, selector))).Where(d => d.Encoding != null).ToArray();
            if (declarations.Length == 0 && method.Name is not ("alloc" or "init" or "layer"))
            {
                wrong.Add($"{method.Owner} {selector} is not in any SDK");
            }

            var types = method.Parameters.Select(p => p.Type).Prepend(method.Result).ToArray();
            wrong.AddRange(declarations.Where(d => !Matches(types, Decode(d.Encoding!, true)))
                .Select(d => $"{method.Owner} {selector}: {d.Encoding} in {d.Platform}, {string.Join(' ', types.Select(Encode))} here"));
        }

        Assert.True(wrong.Count == 0, string.Join('\n', wrong));
    }

    [Fact]
    public void EveryFunctionHasTheSignatureOfTheSdk()
    {
        Assert.All(Headers.Functions, f =>
        {
            var types = f.Parameters.Select(p => p.Type).Prepend(f.Result).ToArray();
            var encoding = Sdks.Values.Select(s => s.Functions.GetValueOrDefault(f.Namespace + f.Name)?.Encoding).First(e => e != null)!;
            Assert.True(Matches(types, Decode(encoding, false)), $"{f.Name}: {encoding}, {string.Join(' ', types.Select(Encode))} here");
        });
    }

    [Fact]
    public void EverySymbolIsInTheSdk()
    {
        Assert.All(Headers.Constants.Where(c => c.Value == null), c =>
            Assert.Contains(Sdks.Values, s => s.Constants.GetValueOrDefault(c.Namespace + c.Name)?.Encoding == (c.Type == "nint" ? "q" : "@")));
    }

    [Fact]
    public void EveryStructHasTheFieldsOfTheSdk()
    {
        Assert.All(Headers.Structs, s => Assert.All(Sdks.Values, sdk =>
        {
            Assert.Equal(sdk.Structs[s.Name].Size, s.Size);
            Assert.Equal(Decode(sdk.Structs[s.Name].Encoding, false).Single(), Encode(new Translation(s.Name, Passing.Plain)));
        }));
    }

    /// <summary>
    /// metal-cpp has the values of tvOS and watchOS, which are not in these SDKs, and one of its own.
    /// </summary>
    [Fact]
    public void EveryEnumHasTheValuesOfTheSdk()
    {
        Assert.All(Headers.Enums.Where(e => e.Name != "NSStringEncoding"), e => Assert.All(e.Members, m =>
        {
            var values = Sdks.Values.Select(s => s.Enums.GetValueOrDefault(e.Name)?.GetValueOrDefault(e.Namespace + m.Name)).Where(v => v != null).Distinct();
            var isElsewhere = m.Name == "StoreActionOptionValidMask" || m.Name.StartsWith("FeatureSet_tv", StringComparison.OrdinalIgnoreCase) || m.Name.StartsWith("FeatureSet_watch", StringComparison.OrdinalIgnoreCase);
            Assert.True(values.SequenceEqual(isElsewhere ? [] : [m.Value]), $"{e.Name}.{m.Name} is {m.Value} here and {string.Join(", ", values)} in the SDK");
        }));
    }

    private static Sdk Read(string platform)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(root.FullName, "Coverage")))
        {
            root = root.Parent!;
        }

        return JsonSerializer.Deserialize<Sdk>(File.ReadAllText(Path.Combine(root.FullName, "Coverage", $"sdk-{platform}.json")), JsonSerializerOptions.Web)!;
    }

    private static string? Find(Sdk sdk, string type, string selector)
    {
        if (!sdk.Classes.TryGetValue(type, out var declaration))
        {
            return null;
        }

        return declaration.Methods.TryGetValue(selector, out var method)
            ? method.Encoding
            : declaration.Bases.Where(b => b != type).Select(b => Find(sdk, b, selector)).FirstOrDefault(e => e != null);
    }

    /// <summary>
    /// An opaque pointer of the system, such as a dispatch queue or an IOSurface, is a nint or a void*
    /// here, and a nint is also a signed integer.
    /// </summary>
    private static bool Matches(Translation[] types, List<string> encodings) =>
        types.Length == encodings.Count && types.Zip(encodings).All(p => Encode(p.First) == p.Second || (p.First.Type is "nint" or "void*" && p.Second is "@" or "^"));

    private static string Encode(Translation type)
    {
        switch (type.Passing)
        {
            case Passing.Handle:
                return "@";
            case Passing.Bool:
                return "B";
            case Passing.Out:
                return "^@";
            case Passing.Matrix:
                return "M";
        }

        if (type.Type.EndsWith('*'))
        {
            return type.Type == "NSObject*" || Headers.Classes.Any(c => c.Name == type.Type[..^1]) ? "^@" : "^";
        }

        var underlying = Headers.Enums.FirstOrDefault(e => e.Name == type.Type)?.Underlying ?? type.Type;
        return underlying switch
        {
            "void" => "v",
            "nuint" or "ulong" => "Q",
            "nint" or "long" => "q",
            "uint" => "I",
            "int" => "i",
            "ushort" => "S",
            "short" => "s",
            "byte" => "C",
            "sbyte" => "c",
            "float" => "f",
            "double" => "d",
            "CGSize" => "{dd}",
            _ => $"{{{string.Concat(Headers.Structs.Single(s => s.Name == underlying).Fields.Select(f =>
                string.Concat(Enumerable.Repeat(Encode(new Translation(f.Type, Passing.Plain)).Trim('{', '}'), (int)Math.Max(f.Count, 1)))))}}}",
        };
    }

    /// <summary>
    /// Splits an encoding into its types. A method has two that do not count, the object and the
    /// selector. The numbers after each type are offsets.
    /// </summary>
    private static List<string> Decode(string encoding, bool isMethod)
    {
        var types = new List<string>();
        for (var i = 0; i < encoding.Length;)
        {
            types.Add(Next(encoding, ref i));
            while (i < encoding.Length && char.IsAsciiDigit(encoding[i]))
            {
                i++;
            }
        }

        if (isMethod)
        {
            Assert.Equal(["@", ":"], types[1..3]);
            types.RemoveRange(1, 2);
        }

        return types;
    }

    private static string Next(string encoding, ref int i)
    {
        while ("rnNoORVA".Contains(encoding[i]))
        {
            i++;
        }

        var type = encoding[i++];
        switch (type)
        {
            case '@':
                if (i < encoding.Length && encoding[i] == '?')
                {
                    i++;
                }

                return "@";
            case '#':
                return "@";
            case '*':
                return "^";
            case '^':
                return Next(encoding, ref i) == "@" ? "^@" : "^";
            case '[':
                var start = i;
                while (char.IsAsciiDigit(encoding[i]))
                {
                    i++;
                }

                var count = int.Parse(encoding[start..i]);
                var element = encoding[i] == ']' ? "M" : Next(encoding, ref i).Trim('{', '}');
                i++;
                return element == "M" ? element : string.Concat(Enumerable.Repeat(element, count));
            case '{' or '(':
                var end = type == '{' ? '}' : ')';
                while (encoding[i] != '=' && encoding[i] != end)
                {
                    i++;
                }

                var fields = new StringBuilder();
                if (encoding[i] == '=')
                {
                    i++;
                    while (encoding[i] != end)
                    {
                        var field = Next(encoding, ref i).Trim('{', '}');
                        fields.Append(type == '(' && fields.Length > 0 ? string.Empty : field.Replace("^@", "q").Replace('^', 'q'));
                    }
                }

                i++;
                return fields.ToString() == "M" ? "M" : $"{{{fields}}}";
            default:
                return type.ToString();
        }
    }

    private sealed record Member(string Encoding, string? Introduced, string? Deprecated);

    private sealed record Class(string[] Bases, Dictionary<string, Member> Methods);

    private sealed record Struct(string Encoding, long Size);

    private sealed record Sdk(
        Dictionary<string, Class> Classes,
        Dictionary<string, Member> Functions,
        Dictionary<string, Member> Constants,
        Dictionary<string, Dictionary<string, long?>> Enums,
        Dictionary<string, Struct> Structs);
}
