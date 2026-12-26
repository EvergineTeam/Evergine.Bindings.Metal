using System.Reflection;
using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;
using Xunit;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac.
/// </summary>
public unsafe class MetalTests
{
    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        vertex float4 vs(uint id [[vertex_id]], const device float2* positions [[buffer(1)]], constant float2& offset [[buffer(2)]])
        {
            return float4(positions[id] + offset, 0, 1);
        }
        fragment float4 fs(constant float4& color [[buffer(0)]])
        {
            return color;
        }
        """;

    /// <summary>
    /// A name that is not in the framework results in zero, so a mistake would go unnoticed.
    /// </summary>
    [Fact]
    public void TheSymbolsOfTheFrameworksExist()
    {
        var symbols = new[] { typeof(NS), typeof(MTL) }
            .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Static).Where(p => p.PropertyType == typeof(NSString)))
            .ToArray();

        Assert.NotEmpty(symbols);
        Assert.Empty(symbols.Where(p => ((NSString)p.GetValue(null)!).IsNull).Select(p => $"{p.DeclaringType!.Name}{p.Name}"));
        Assert.Equal("NSCocoaErrorDomain", Text(NS.CocoaErrorDomain));
        Assert.NotEqual(NS.ProcessPerformanceProfileDefault, NS.ProcessPerformanceProfileSustained);
    }

    [Fact]
    public void ReturnsStructsOfEverySize()
    {
        var system = NSProcessInfo.ProcessInfo().OperatingSystemVersion;
        var threads = MTL.CreateSystemDefaultDevice().MaxThreadsPerThreadgroup;
        var range = Text("one two").RangeOfString(Text("two"), NSStringCompareOptions.LiteralSearch);

        Assert.Equal(Environment.OSVersion.Version.Major, (int)system.MajorVersion);
        Assert.Equal(Environment.OSVersion.Version.Minor, (int)system.MinorVersion);
        Assert.True(threads.Width > 0 && threads.Height > 0 && threads.Depth > 0);
        Assert.Equal((4, 3), ((int)range.Location, (int)range.Length));
    }

    [Fact]
    public void ReportsTheErrorsOfMetal()
    {
        var library = MTL.CreateSystemDefaultDevice().NewLibrary(Text("this is not a shader"), default, out var error);

        Assert.True(library.IsNull);
        Assert.Contains("error:", Text(error.LocalizedDescription));
    }

    /// <summary>
    /// Clears a texture to blue and covers its left half in red, with the vertices in a buffer that
    /// is given as a span and the offset and the colour as bytes. The offset moves the triangle to
    /// where x goes from -2 to 0.
    /// </summary>
    [Fact]
    public void DrawsATriangle()
    {
        const int Size = 16;
        var device = MTL.CreateSystemDefaultDevice();
        var library = device.NewLibrary(Text(Shader), default, out var error);
        Assert.True(error.IsNull, error.IsNull ? null : Text(error.LocalizedDescription));

        var pipelineDescriptor = MTLRenderPipelineDescriptor.New();
        pipelineDescriptor.VertexFunction = library.NewFunction(Text("vs"));
        pipelineDescriptor.FragmentFunction = library.NewFunction(Text("fs"));
        var pipelineColor = pipelineDescriptor.ColorAttachments[0];
        pipelineColor.PixelFormat = MTLPixelFormat.BGRA8Unorm;
        var pipeline = device.NewRenderPipelineState(pipelineDescriptor, out error);
        Assert.True(error.IsNull, error.IsNull ? null : Text(error.LocalizedDescription));

        var textureDescriptor = MTLTextureDescriptor.Texture2DDescriptor(MTLPixelFormat.BGRA8Unorm, Size, Size, false);
        textureDescriptor.Usage = MTLTextureUsage.RenderTarget;
        textureDescriptor.StorageMode = MTLStorageMode.Shared;
        var texture = device.NewTexture(textureDescriptor);
        Assert.Equal(MTLTextureUsage.RenderTarget, texture.Usage);

        var vertices = device.NewBuffer(256, MTLResourceOptions.StorageModeShared);
        new Span<float>([-1, -4, 1, -4, 1, 8]).CopyTo(new Span<float>((byte*)vertices.Contents() + 64, 6));

        var pass = MTLRenderPassDescriptor.New();
        var color = pass.ColorAttachments[0];
        color.Texture = texture;
        color.LoadAction = MTLLoadAction.Clear;
        color.StoreAction = MTLStoreAction.Store;
        color.ClearColor = new MTLClearColor { Blue = 1, Alpha = 1 };
        Assert.Equal(1, color.ClearColor.Blue);

        var commands = device.NewCommandQueue().CommandBuffer();
        var encoder = commands.RenderCommandEncoder(pass);
        encoder.Label = Text("Triangle");
        var offset = stackalloc float[] { -1, 0 };
        var red = stackalloc float[] { 1, 0, 0, 1 };
        encoder.SetRenderPipelineState(pipeline);
        encoder.SetVertexBuffers([vertices], [64], 1);
        encoder.SetVertexBytes(offset, 8, 2);
        encoder.SetFragmentBytes(red, 16, 0);
        encoder.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
        encoder.EndEncoding();
        commands.Commit();
        commands.WaitUntilCompleted();

        Assert.Equal(MTLCommandBufferStatus.Completed, commands.Status);
        Assert.Equal("Triangle", Text(encoder.Label));

        var pixels = new uint[Size * Size];
        fixed (uint* pointer = pixels)
        {
            texture.GetBytes(pointer, Size * 4, new MTLRegion { Size = new MTLSize { Width = Size, Height = Size, Depth = 1 } }, 0);
        }

        Assert.Equal(0xFFFF0000, pixels[(Size * (Size - 1)) + (Size / 2) - 1]);
        Assert.Equal(0xFF0000FF, pixels[(Size * (Size - 1)) + (Size / 2)]);
    }

    private static NSString Text(string text)
    {
        fixed (byte* pointer = System.Text.Encoding.UTF8.GetBytes(text + "\0"))
        {
            return NSString.String(pointer, NSStringEncoding.UTF8StringEncoding);
        }
    }

    private static string Text(NSString text) => Marshal.PtrToStringUTF8((nint)text.Utf8String)!;
}
