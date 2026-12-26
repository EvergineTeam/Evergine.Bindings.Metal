namespace MetalExamples;

using Evergine.Bindings.Metal;

/// <summary>
/// Draws a triangle in a texture, without a window, and reads the pixels back.
/// </summary>
public static unsafe class Triangle
{
    public const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        struct Vertex { packed_float2 position; packed_float3 color; };
        struct Varyings { float4 position [[position]]; float3 color; };
        vertex Varyings vs(uint id [[vertex_id]], const device Vertex* vertices [[buffer(0)]])
        {
            Varyings result;
            result.position = float4(float2(vertices[id].position), 0, 1);
            result.color = vertices[id].color;
            return result;
        }
        fragment float4 fs(Varyings in [[stage_in]])
        {
            return float4(in.color, 1);
        }
        """;

    /// <summary>
    /// Position and color of each vertex.
    /// </summary>
    public static ReadOnlySpan<float> Vertices =>
    [
        0, 0.75f, 1, 0, 0,
        -0.75f, -0.75f, 0, 1, 0,
        0.75f, -0.75f, 0, 0, 1,
    ];

    public static uint[] Render(MTLDevice device, int size)
    {
        var library = device.NewLibrary(Shader, default, out var error);
        Examples.Check(library.IsNull, error);
        var vertexFunction = library.NewFunction("vs");
        var fragmentFunction = library.NewFunction("fs");
        var pipelineDescriptor = MTLRenderPipelineDescriptor.New();
        pipelineDescriptor.VertexFunction = vertexFunction;
        pipelineDescriptor.FragmentFunction = fragmentFunction;
        var pipelineColor = pipelineDescriptor.ColorAttachments[0];
        pipelineColor.PixelFormat = MTLPixelFormat.RGBA8Unorm;
        var pipeline = device.NewRenderPipelineState(pipelineDescriptor, out error);
        Examples.Check(pipeline.IsNull, error);

        var vertices = device.NewBuffer((nuint)Vertices.Length * sizeof(float), MTLResourceOptions.StorageModeShared);
        Vertices.CopyTo(new Span<float>(vertices.Contents(), Vertices.Length));
        var textureDescriptor = MTLTextureDescriptor.Texture2DDescriptor(MTLPixelFormat.RGBA8Unorm, (nuint)size, (nuint)size, false);
        textureDescriptor.Usage = MTLTextureUsage.RenderTarget;
        textureDescriptor.StorageMode = MTLStorageMode.Shared;
        var texture = device.NewTexture(textureDescriptor);

        var pass = MTLRenderPassDescriptor.RenderPassDescriptor();
        var color = pass.ColorAttachments[0];
        color.Texture = texture;
        color.LoadAction = MTLLoadAction.Clear;
        color.ClearColor = new MTLClearColor { Red = 0.2, Green = 0.2, Blue = 0.2, Alpha = 1 };
        color.StoreAction = MTLStoreAction.Store;

        var queue = device.NewCommandQueue();
        var commands = queue.CommandBuffer();
        var encoder = commands.RenderCommandEncoder(pass);
        encoder.SetRenderPipelineState(pipeline);
        encoder.SetVertexBuffer(vertices, 0, 0);
        encoder.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
        encoder.EndEncoding();
        commands.Commit();
        commands.WaitUntilCompleted();
        Examples.Check(commands.Status != MTLCommandBufferStatus.Completed, commands.Error);

        var pixels = Pixels.Read(texture, size);
        queue.Release();
        texture.Release();
        vertices.Release();
        pipeline.Release();
        pipelineDescriptor.Release();
        fragmentFunction.Release();
        vertexFunction.Release();
        library.Release();

        return pixels;
    }
}
