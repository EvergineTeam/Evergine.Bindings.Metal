using System.Runtime.InteropServices;

namespace MetalBench;

using Evergine.Bindings.Metal;

/// <summary>
/// The Metal objects that every variant uses, created with the generated binding. A handle is a pointer, so the layout
/// matches the struct of bench.cpp. The last ones are null where the device does not have Metal 4.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct Scene
{
    public MTLDevice Device;
    public MTLCommandQueue Queue;
    public MTLRenderPassDescriptor Pass;
    public MTLBuffer Indices;
    public MTLSamplerState Sampler;
    public MTLRenderPipelineState Pipeline0;
    public MTLRenderPipelineState Pipeline1;
    public MTLBuffer Buffer0;
    public MTLBuffer Buffer1;
    public MTLTexture Texture0;
    public MTLTexture Texture1;
    public MTLComputePipelineState Compute0;
    public MTLComputePipelineState Compute1;
    public MTLTextureDescriptor TextureDescriptor;
    public NSURL Missing;
    public MTL4ArgumentTable Arguments;
    public MTL4CommandAllocator Allocator;
    public MTL4CommandBuffer CommandBuffer4;
    public MTL4RenderPassDescriptor Pass4;

    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        struct Varyings { float4 position [[position]]; float2 uv; };
        vertex Varyings vs(uint id [[vertex_id]], const device float4* positions [[buffer(0)]], constant float4& offset [[buffer(1)]])
        {
            Varyings result;
            result.position = float4(positions[id].xy + offset.xy, 0, 1);
            result.uv = positions[id].zw;
            return result;
        }
        fragment float4 fs0(Varyings in [[stage_in]], constant float4& color [[buffer(0)]], texture2d<float> t [[texture(0)]], sampler s [[sampler(0)]])
        {
            return t.sample(s, in.uv) + color;
        }
        fragment float4 fs1(Varyings in [[stage_in]], constant float4& color [[buffer(0)]], texture2d<float> t [[texture(0)]], sampler s [[sampler(0)]])
        {
            return t.sample(s, in.uv) * color;
        }
        kernel void cs0(device float4* output [[buffer(0)]], constant float4& value [[buffer(1)]], texture2d<float> t [[texture(0)]])
        {
            output[0] = value + t.read(uint2(0));
        }
        kernel void cs1(device float4* output [[buffer(0)]], constant float4& value [[buffer(1)]], texture2d<float> t [[texture(0)]])
        {
            output[0] = value * t.read(uint2(0));
        }
        """;

    /// <summary>
    /// Creates the device and the objects. They live until the process ends.
    /// </summary>
    public static Scene Create()
    {
        Scene scene = default;
        scene.Device = MTL.CreateSystemDefaultDevice();
        if (scene.Device.IsNull)
        {
            throw new InvalidOperationException("Metal has no device here.");
        }

        scene.Queue = scene.Device.NewCommandQueue();
        MTLLibrary library = scene.Device.NewLibrary(Shader, default, out NSError error);
        Check(library.IsNull, error);

        MTLRenderPipelineDescriptor pipeline = MTLRenderPipelineDescriptor.New();
        pipeline.VertexFunction = library.NewFunction("vs");
        pipeline.FragmentFunction = library.NewFunction("fs0");
        MTLRenderPipelineColorAttachmentDescriptor color = pipeline.ColorAttachments[0];
        color.PixelFormat = MTLPixelFormat.RGBA8Unorm;
        scene.Pipeline0 = scene.Device.NewRenderPipelineState(pipeline, out error);
        Check(scene.Pipeline0.IsNull, error);
        pipeline.FragmentFunction = library.NewFunction("fs1");
        scene.Pipeline1 = scene.Device.NewRenderPipelineState(pipeline, out error);
        Check(scene.Pipeline1.IsNull, error);
        scene.Compute0 = scene.Device.NewComputePipelineState(library.NewFunction("cs0"), out error);
        Check(scene.Compute0.IsNull, error);
        scene.Compute1 = scene.Device.NewComputePipelineState(library.NewFunction("cs1"), out error);
        Check(scene.Compute1.IsNull, error);

        scene.Buffer0 = scene.Device.NewBuffer(1024 * 256, MTLResourceOptions.CPUCacheModeDefaultCache);
        scene.Buffer1 = scene.Device.NewBuffer(1024 * 256, MTLResourceOptions.CPUCacheModeDefaultCache);
        scene.Indices = scene.Device.NewBuffer(1024 * 256, MTLResourceOptions.CPUCacheModeDefaultCache);
        scene.Buffer0.Label = "Positions";
        scene.Buffer1.Label = "Constants";
        new ReadOnlySpan<float>([-0.5f, -0.5f, 0, 0, 0.5f, -0.5f, 1, 0, 0, 0.5f, 0, 1]).CopyTo(new Span<float>(scene.Buffer0.Contents(), 12));
        new ReadOnlySpan<ushort>([0, 1, 2]).CopyTo(new Span<ushort>(scene.Indices.Contents(), 3));

        scene.TextureDescriptor = MTLTextureDescriptor.Texture2DDescriptor(MTLPixelFormat.RGBA8Unorm, 64, 64, false).Retain();
        MTLTextureDescriptor descriptor = scene.TextureDescriptor;
        descriptor.Usage = MTLTextureUsage.ShaderRead | MTLTextureUsage.RenderTarget;
        scene.Texture0 = scene.Device.NewTexture(scene.TextureDescriptor);
        scene.Texture1 = scene.Device.NewTexture(scene.TextureDescriptor);
        scene.Sampler = scene.Device.NewSamplerState(MTLSamplerDescriptor.New());
        scene.Missing = NSURL.FileURLWithPath("/missing.metallib").Retain();

        MTLTexture target = scene.Device.NewTexture(scene.TextureDescriptor);
        scene.Pass = MTLRenderPassDescriptor.New();
        MTLRenderPassColorAttachmentDescriptor attachment = scene.Pass.ColorAttachments[0];
        attachment.Texture = target;
        attachment.LoadAction = MTLLoadAction.Clear;
        attachment.StoreAction = MTLStoreAction.Store;

        if (scene.Device.SupportsFamily(MTLGPUFamily.Metal4))
        {
            scene.Allocator = scene.Device.NewCommandAllocator();
            scene.CommandBuffer4 = scene.Device.NewCommandBuffer();
            scene.Pass4 = MTL4RenderPassDescriptor.New();
            attachment = scene.Pass4.ColorAttachments[0];
            attachment.Texture = target;
            attachment.LoadAction = MTLLoadAction.Clear;
            attachment.StoreAction = MTLStoreAction.Store;

            MTL4ArgumentTableDescriptor table = MTL4ArgumentTableDescriptor.New();
            table.MaxBufferBindCount = 2;
            table.MaxTextureBindCount = 1;
            scene.Arguments = scene.Device.NewArgumentTable(table, out error);
            Check(scene.Arguments.IsNull, error);
        }

        return scene;
    }

    private static void Check(bool failed, NSError error)
    {
        if (failed)
        {
            throw new InvalidOperationException(error.ToString());
        }
    }
}
