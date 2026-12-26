using System.Runtime.CompilerServices;

namespace MetalBench;

/// <summary>
/// The calls the benchmark makes, implemented once per way of reaching Metal.
/// </summary>
public interface ICommands
{
    nuint Length(int buffer);

    void Attach(nint encoder);

    void Detach();

    nint BeginFrame();

    void EndFrame();

    /// <summary>
    /// Releases what the frame kept alive, once the GPU has finished with it.
    /// </summary>
    void ReleaseFrame();

    void SetPipeline(int pipeline);

    void SetVertexBuffer(int buffer, nuint offset, nuint index);

    void SetFragmentBuffer(int buffer, nuint offset, nuint index);

    void SetFragmentTexture(int texture, nuint index);

    void SetFragmentSampler(nuint index);

    void SetViewport(double width, double height);

    void DrawIndexed(nuint count);
}

/// <summary>
/// Variant C: unmanaged function pointer to objc_msgSend and cached selectors.
/// </summary>
public unsafe struct FunctionPointerCommands(Scene scene) : ICommands
{
    private nint commandBuffer;
    private nint encoder;

    public readonly nint Encoder => this.encoder;

    public nuint Length(int buffer) =>
        ((delegate* unmanaged<nint, nint, nuint>)ObjC.MsgSend)(buffer == 0 ? scene.Buffer0 : scene.Buffer1, Selectors.Length);

    public void Attach(nint encoder) => this.encoder = encoder;

    public void Detach() => this.encoder = 0;

    public nint BeginFrame()
    {
        this.commandBuffer = ((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(scene.Queue, Selectors.CommandBuffer);
        this.encoder = ((delegate* unmanaged<nint, nint, nint, nint>)ObjC.MsgSend)(this.commandBuffer, Selectors.RenderCommandEncoder, scene.Pass);

        return this.commandBuffer;
    }

    public void EndFrame()
    {
        ((delegate* unmanaged<nint, nint, void>)ObjC.MsgSend)(this.encoder, Selectors.EndEncoding);
        ((delegate* unmanaged<nint, nint, void>)ObjC.MsgSend)(this.commandBuffer, Selectors.Commit);
    }

    public void ReleaseFrame()
    {
    }

    public void SetPipeline(int pipeline) =>
        ((delegate* unmanaged<nint, nint, nint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetRenderPipelineState, pipeline == 0 ? scene.Pipeline0 : scene.Pipeline1);

    public void SetVertexBuffer(int buffer, nuint offset, nuint index) =>
        ((delegate* unmanaged<nint, nint, nint, nuint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetVertexBuffer, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentBuffer(int buffer, nuint offset, nuint index) =>
        ((delegate* unmanaged<nint, nint, nint, nuint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetFragmentBuffer, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentTexture(int texture, nuint index) =>
        ((delegate* unmanaged<nint, nint, nint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetFragmentTexture, texture == 0 ? scene.Texture0 : scene.Texture1, index);

    public void SetFragmentSampler(nuint index) =>
        ((delegate* unmanaged<nint, nint, nint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetFragmentSamplerState, scene.Sampler, index);

    public void SetViewport(double width, double height) =>
        ((delegate* unmanaged<nint, nint, Viewport, void>)ObjC.MsgSend)(this.encoder, Selectors.SetViewport, new Viewport(width, height));

    public void DrawIndexed(nuint count) =>
        ((delegate* unmanaged<nint, nint, nuint, nuint, nuint, nint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.DrawIndexedPrimitives, 3, count, 0, scene.Indices, 0);
}

/// <summary>
/// Variant G: as C, without the GC transition in the calls that only set state.
/// </summary>
public unsafe struct NoTransitionCommands(Scene scene) : ICommands
{
    private FunctionPointerCommands regular = new(scene);
    private nint encoder;

    public nuint Length(int buffer) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nuint>)ObjC.MsgSend)(buffer == 0 ? scene.Buffer0 : scene.Buffer1, Selectors.Length);

    public void Attach(nint encoder)
    {
        this.encoder = encoder;
        this.regular.Attach(encoder);
    }

    public void Detach() => this.regular.Detach();

    public nint BeginFrame()
    {
        nint commandBuffer = this.regular.BeginFrame();
        this.encoder = this.regular.Encoder;

        return commandBuffer;
    }

    public void EndFrame() => this.regular.EndFrame();

    public void ReleaseFrame()
    {
    }

    public void SetPipeline(int pipeline) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetRenderPipelineState, pipeline == 0 ? scene.Pipeline0 : scene.Pipeline1);

    public void SetVertexBuffer(int buffer, nuint offset, nuint index) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nint, nuint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetVertexBuffer, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentBuffer(int buffer, nuint offset, nuint index) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nint, nuint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetFragmentBuffer, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentTexture(int texture, nuint index) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetFragmentTexture, texture == 0 ? scene.Texture0 : scene.Texture1, index);

    public void SetFragmentSampler(nuint index) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, nint, nuint, void>)ObjC.MsgSend)(this.encoder, Selectors.SetFragmentSamplerState, scene.Sampler, index);

    public void SetViewport(double width, double height) =>
        ((delegate* unmanaged[SuppressGCTransition]<nint, nint, Viewport, void>)ObjC.MsgSend)(this.encoder, Selectors.SetViewport, new Viewport(width, height));

    public void DrawIndexed(nuint count) => this.regular.DrawIndexed(count);
}

/// <summary>
/// Variant D: DllImport of objc_msgSend and cached selectors.
/// </summary>
public struct ImportCommands(Scene scene) : ICommands
{
    private nint commandBuffer;
    private nint encoder;

    public nuint Length(int buffer) => Imports.SendNUInt(buffer == 0 ? scene.Buffer0 : scene.Buffer1, Selectors.Length);

    public void Attach(nint encoder) => this.encoder = encoder;

    public void Detach() => this.encoder = 0;

    public nint BeginFrame()
    {
        this.commandBuffer = Imports.SendPointer(scene.Queue, Selectors.CommandBuffer);
        this.encoder = Imports.SendPointer(this.commandBuffer, Selectors.RenderCommandEncoder, scene.Pass);

        return this.commandBuffer;
    }

    public void EndFrame()
    {
        Imports.Send(this.encoder, Selectors.EndEncoding);
        Imports.Send(this.commandBuffer, Selectors.Commit);
    }

    public void ReleaseFrame()
    {
    }

    public void SetPipeline(int pipeline) => Imports.Send(this.encoder, Selectors.SetRenderPipelineState, pipeline == 0 ? scene.Pipeline0 : scene.Pipeline1);

    public void SetVertexBuffer(int buffer, nuint offset, nuint index) => Imports.Send(this.encoder, Selectors.SetVertexBuffer, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentBuffer(int buffer, nuint offset, nuint index) => Imports.Send(this.encoder, Selectors.SetFragmentBuffer, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentTexture(int texture, nuint index) => Imports.Send(this.encoder, Selectors.SetFragmentTexture, texture == 0 ? scene.Texture0 : scene.Texture1, index);

    public void SetFragmentSampler(nuint index) => Imports.Send(this.encoder, Selectors.SetFragmentSamplerState, scene.Sampler, index);

    public void SetViewport(double width, double height) => Imports.Send(this.encoder, Selectors.SetViewport, new Viewport(width, height));

    public void DrawIndexed(nuint count) => Imports.Send(this.encoder, Selectors.DrawIndexedPrimitives, 3, count, 0, scene.Indices, 0);
}

/// <summary>
/// Variant E: a C wrapper compiled over metal-cpp.
/// </summary>
public struct WrapperCommands(Scene scene) : ICommands
{
    private nint commandBuffer;
    private nint encoder;

    public nuint Length(int buffer) => Native.wrap_length(buffer == 0 ? scene.Buffer0 : scene.Buffer1);

    public void Attach(nint encoder) => this.encoder = encoder;

    public void Detach() => this.encoder = 0;

    public nint BeginFrame()
    {
        this.commandBuffer = Native.wrap_command_buffer(scene.Queue);
        this.encoder = Native.wrap_render_encoder(this.commandBuffer, scene.Pass);

        return this.commandBuffer;
    }

    public void EndFrame()
    {
        Native.wrap_end_encoding(this.encoder);
        Native.wrap_commit(this.commandBuffer);
    }

    public void ReleaseFrame()
    {
    }

    public void SetPipeline(int pipeline) => Native.wrap_set_pipeline(this.encoder, pipeline == 0 ? scene.Pipeline0 : scene.Pipeline1);

    public void SetVertexBuffer(int buffer, nuint offset, nuint index) => Native.wrap_set_vertex_buffer(this.encoder, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentBuffer(int buffer, nuint offset, nuint index) => Native.wrap_set_fragment_buffer(this.encoder, buffer == 0 ? scene.Buffer0 : scene.Buffer1, offset, index);

    public void SetFragmentTexture(int texture, nuint index) => Native.wrap_set_fragment_texture(this.encoder, texture == 0 ? scene.Texture0 : scene.Texture1, index);

    public void SetFragmentSampler(nuint index) => Native.wrap_set_fragment_sampler(this.encoder, scene.Sampler, index);

    public void SetViewport(double width, double height) => Native.wrap_set_viewport(this.encoder, new Viewport(width, height));

    public void DrawIndexed(nuint count) => Native.wrap_draw_indexed(this.encoder, count, scene.Indices, 0);
}
