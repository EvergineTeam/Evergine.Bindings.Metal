#if MACOS || IOS
using System.Runtime.CompilerServices;
using Metal;

namespace MetalBench;

/// <summary>
/// Variant A: the Metal binding of .NET for iOS and macOS. It drains its own autorelease pool in CommandBuffer(), so
/// the wrapper holds the only reference and must outlive the wait for the GPU.
/// </summary>
public struct MicrosoftCommands : ICommands
{
    private readonly IMTLCommandQueue queue;
    private readonly MTLRenderPassDescriptor pass;
    private readonly IMTLRenderPipelineState pipeline0;
    private readonly IMTLRenderPipelineState pipeline1;
    private readonly IMTLBuffer buffer0;
    private readonly IMTLBuffer buffer1;
    private readonly IMTLBuffer indices;
    private readonly IMTLTexture texture0;
    private readonly IMTLTexture texture1;
    private readonly IMTLSamplerState sampler;
    private IMTLCommandBuffer? commandBuffer;
    private IMTLRenderCommandEncoder? encoder;

    public MicrosoftCommands(Scene scene)
    {
        this.queue = ObjCRuntime.Runtime.GetINativeObject<IMTLCommandQueue>(scene.Queue, false)!;
        this.pass = ObjCRuntime.Runtime.GetNSObject<MTLRenderPassDescriptor>(scene.Pass)!;
        this.pipeline0 = ObjCRuntime.Runtime.GetINativeObject<IMTLRenderPipelineState>(scene.Pipeline0, false)!;
        this.pipeline1 = ObjCRuntime.Runtime.GetINativeObject<IMTLRenderPipelineState>(scene.Pipeline1, false)!;
        this.buffer0 = ObjCRuntime.Runtime.GetINativeObject<IMTLBuffer>(scene.Buffer0, false)!;
        this.buffer1 = ObjCRuntime.Runtime.GetINativeObject<IMTLBuffer>(scene.Buffer1, false)!;
        this.indices = ObjCRuntime.Runtime.GetINativeObject<IMTLBuffer>(scene.Indices, false)!;
        this.texture0 = ObjCRuntime.Runtime.GetINativeObject<IMTLTexture>(scene.Texture0, false)!;
        this.texture1 = ObjCRuntime.Runtime.GetINativeObject<IMTLTexture>(scene.Texture1, false)!;
        this.sampler = ObjCRuntime.Runtime.GetINativeObject<IMTLSamplerState>(scene.Sampler, false)!;
    }

    public nuint Length(int buffer) => (buffer == 0 ? this.buffer0 : this.buffer1).Length;

    public void Attach(nint encoder) => this.encoder = ObjCRuntime.Runtime.GetINativeObject<IMTLRenderCommandEncoder>(encoder, false);

    public void Detach() => this.encoder!.Dispose();

    public nint BeginFrame()
    {
        this.commandBuffer = this.queue.CommandBuffer()!;
        this.encoder = this.commandBuffer.CreateRenderCommandEncoder(this.pass);

        return this.commandBuffer.Handle;
    }

    public void EndFrame()
    {
        this.encoder!.EndEncoding();
        this.commandBuffer!.Commit();
    }

    public void ReleaseFrame()
    {
        this.encoder!.Dispose();
        this.commandBuffer!.Dispose();
    }

    public void SetPipeline(int pipeline) => this.encoder!.SetRenderPipelineState(pipeline == 0 ? this.pipeline0 : this.pipeline1);

    public void SetVertexBuffer(int buffer, nuint offset, nuint index) => this.encoder!.SetVertexBuffer(buffer == 0 ? this.buffer0 : this.buffer1, offset, index);

    public void SetFragmentBuffer(int buffer, nuint offset, nuint index) => this.encoder!.SetFragmentBuffer(buffer == 0 ? this.buffer0 : this.buffer1, offset, index);

    public void SetFragmentTexture(int texture, nuint index) => this.encoder!.SetFragmentTexture(texture == 0 ? this.texture0 : this.texture1, index);

    public void SetFragmentSampler(nuint index) => this.encoder!.SetFragmentSamplerState(this.sampler, index);

    public void SetViewport(double width, double height) => this.encoder!.SetViewport(new MTLViewport(0, 0, width, height, 0, 1));

    public void DrawIndexed(nuint count) => this.encoder!.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, count, MTLIndexType.UInt16, this.indices, 0);
}
#endif
