using System.Reflection;
using System.Runtime.CompilerServices;
using Evergine.Bindings.Metal;
using Xunit;

namespace MetalGen.Tests;

public class GenerationTests
{
    private static readonly string Headers = Path.Combine(AppContext.BaseDirectory, "Headers");
    private static readonly Lazy<IReadOnlyDictionary<string, string>> Generated = new(() => CsCodeGenerator.Generate(new MetalHeaders(Headers)));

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

        Assert.Equal(Generated.Value.Keys.Order(), written.Keys.Order());
        Assert.All(Generated.Value, f => Assert.Equal(f.Value, written[f.Key]));
    }

    /// <summary>
    /// Every struct takes in C# the bytes clang gives it for an Apple target.
    /// </summary>
    [Fact]
    public void StructsHaveTheSizeOfTheHeaders()
    {
        var sizeOf = typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!;
        var structs = new MetalHeaders(Headers).Structs.ToArray();

        Assert.NotEmpty(structs);
        Assert.All(structs, s => Assert.Equal((int)s.Size, sizeOf.MakeGenericMethod(typeof(MTLSize).Assembly.GetType($"Evergine.Bindings.Metal.{s.Name}", true)!).Invoke(null, null)));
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
        var folder = Directory.CreateTempSubdirectory().FullName;
        var file = Path.Combine(Directory.CreateDirectory(Path.Combine(folder, "metal-cpp")).FullName, "Broken.hpp");
        File.WriteAllText(file, "namespace MTL { class Device { Missing* method(); }; }");

        Assert.Contains("Missing", Assert.Throws<GenerationException>(() => new MetalHeaders(folder)).Message);

        Directory.Delete(folder, true);
    }

    /// <summary>
    /// One call of each kind: a value, an object, a bool, a block, an error, a struct in registers and
    /// another in memory, a setter without the transition of the garbage collector, a query that an
    /// old system may not have and an array.
    /// </summary>
    [Theory]
    [InlineData("MTLBuffer", "nuint Length => ((delegate* unmanaged<nint, nint, nuint>)ObjC.MsgSend)(Handle, Sel.length)")]
    [InlineData("MTLCommandBuffer", "BlitCommandEncoder(MTLBlitPassDescriptor blitPassDescriptor) => new(((delegate* unmanaged<nint, nint, nint, nint>)ObjC.MsgSend)(Handle, Sel.blitCommandEncoderWithDescriptor_, blitPassDescriptor.Handle))")]
    [InlineData("MTLTexture", "bool FramebufferOnly => ((delegate* unmanaged<nint, nint, byte>)ObjC.MsgSend)(Handle, Sel.isFramebufferOnly) != 0")]
    [InlineData("MTLCommandBuffer", "AddCompletedHandler(ObjCBlock block) => ((delegate* unmanaged<nint, nint, nint, void>)ObjC.MsgSend)")]
    [InlineData("MTLDevice", "fixed (NSError* errorPointer = &error)")]
    [InlineData("MTLCommandBuffer", "double GPUStartTime => ((delegate* unmanaged<nint, nint, double>)ObjC.MsgSend)")]
    [InlineData("MTLDevice", "MTLSize MaxThreadsPerThreadgroup => ((delegate* unmanaged<nint, nint, MTLSize>)ObjC.MsgSendStret)")]
    [InlineData("MTLDevice", "MTLSizeAndAlign HeapBufferSizeAndAlign(nuint length, MTLResourceOptions options) => ((delegate* unmanaged<nint, nint, nuint, MTLResourceOptions, MTLSizeAndAlign>)ObjC.MsgSend)")]
    [InlineData("MTLRenderCommandEncoder", "SetVertexBuffer(MTLBuffer buffer, nuint offset, nuint index) => ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nint, nuint, nuint, void>)ObjC.MsgSend)")]
    [InlineData("MTLDevice", "bool SupportsFamily(MTLGPUFamily gpuFamily) => (ObjC.RespondsTo(Handle, Sel.supportsFamily_) ? ")]
    [InlineData("MTLRenderCommandEncoder", "SetVertexBuffers(ReadOnlySpan<MTLBuffer> buffers, ReadOnlySpan<nuint> offsets, nuint index)")]
    public void EveryKindOfCallHasItsSignature(string type, string code)
    {
        Assert.Contains(code, Generated.Value[$"Classes/{type}.cs"]);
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
