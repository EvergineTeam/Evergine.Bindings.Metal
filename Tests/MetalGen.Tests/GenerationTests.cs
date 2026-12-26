using System.Reflection;
using System.Runtime.CompilerServices;
using CppAst;
using Evergine.Bindings.Metal;
using Xunit;

namespace MetalGen.Tests;

public class GenerationTests
{
    private static readonly string Headers = Path.Combine(AppContext.BaseDirectory, "Headers");

    /// <summary>
    /// The files in the repository are the ones the generator writes, on any system.
    /// </summary>
    [Fact]
    public void GeneratedFilesAreUpToDate()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(root.FullName, "Evergine.Bindings.Metal", "Generated")))
        {
            root = root.Parent!;
        }

        var folder = Path.Combine(root.FullName, "Evergine.Bindings.Metal", "Generated");
        var written = Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(folder, f).Replace('\\', '/'), File.ReadAllText);

        var generated = CsCodeGenerator.Generate(Headers);

        Assert.Equal(generated.Keys.Order(), written.Keys.Order());
        Assert.All(generated, f => Assert.Equal(f.Value, written[f.Key]));
    }

    /// <summary>
    /// Every struct takes in C# the bytes clang gives it for an Apple target.
    /// </summary>
    [Fact]
    public void StructsHaveTheSizeOfTheHeaders()
    {
        var sizeOf = typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!;
        var structs = MetalHeaders.Parse(Headers).Namespaces
            .Where(n => MetalHeaders.Namespaces.Contains(n.Name))
            .SelectMany(n => n.Classes)
            .Where(c => c.ClassKind == CppClassKind.Struct && c.IsDefinition)
            .ToDictionary(c => Names.Type(c.Parent, c.Name), c => c.SizeOf);

        Assert.NotEmpty(structs);
        Assert.All(structs, s => Assert.Equal(s.Value, sizeOf.MakeGenericMethod(typeof(MTLSize).Assembly.GetType($"Evergine.Bindings.Metal.{s.Key}", true)!).Invoke(null, null)));
    }

    /// <summary>
    /// Values taken from Apple's documentation, one of each kind of enum.
    /// </summary>
    [Fact]
    public void EnumsKeepApplesNamesAndValues()
    {
        Assert.Equal(80ul, (ulong)MTLPixelFormat.BGRA8Unorm);
        Assert.Equal(2ul, (ulong)MTLTextureType._2D);
        Assert.Equal(5002, (long)MTLGPUFamily.Metal4);
        Assert.Equal(MTLResourceOptions.StorageModePrivate, (MTLResourceOptions)0x20);
        Assert.NotNull(typeof(MTLResourceOptions).GetCustomAttribute<FlagsAttribute>());
        Assert.Null(typeof(MTLPixelFormat).GetCustomAttribute<FlagsAttribute>());
    }

    [Fact]
    public void AnErrorInTheHeadersStopsTheGeneration()
    {
        Assert.Throws<GenerationException>(() => CsCodeGenerator.Generate(Path.Combine(Headers, "stubs")));
    }

    [Theory]
    [InlineData("Stages", new[] { "StageVertex", "StageAll" }, new[] { "Vertex", "All" })]
    [InlineData("TextureType", new[] { "TextureType2D", "TextureTypeCube" }, new[] { "_2D", "Cube" })]
    [InlineData("ResourceOptions", new[] { "ResourceStorageModeShared", "ResourceOptionCPUCacheModeDefault" }, new[] { "StorageModeShared", "OptionCPUCacheModeDefault" })]
    [InlineData("ComparisonResult", new[] { "OrderedAscending", "OrderedSame" }, new[] { "OrderedAscending", "OrderedSame" })]
    public void EnumMembersLoseTheNameOfTheEnum(string name, string[] members, string[] expected)
    {
        Assert.Equal(expected, Names.Members(name, members));
    }
}
