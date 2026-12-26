namespace MetalBench;

/// <summary>
/// What a call needs open while it is measured.
/// </summary>
public enum Scope
{
    None,
    CommandBuffer,
    Render,
    Compute,
    Blit,
    Render4,
}

/// <summary>
/// A call that every variant measures. Creating objects takes longer, so those repeat it fewer times.
/// </summary>
public sealed record Call(string Area, string Name, Scope Scope, int Repetitions = 5000)
{
    public static readonly Call[] All =
    [
        new("Render", "SetRenderPipelineState", Scope.Render),
        new("Render", "SetVertexBuffer", Scope.Render),
        new("Render", "SetVertexBufferOffset", Scope.Render),
        new("Render", "SetVertexBytes", Scope.Render),
        new("Render", "SetVertexBuffers", Scope.Render),
        new("Render", "SetFragmentBuffer", Scope.Render),
        new("Render", "SetFragmentTexture", Scope.Render),
        new("Render", "SetFragmentSamplerState", Scope.Render),
        new("Render", "SetViewport", Scope.Render),
        new("Render", "SetScissorRect", Scope.Render),
        new("Render", "SetCullMode", Scope.Render),
        new("Render", "SetBlendColor", Scope.Render),
        new("Render", "DrawPrimitives", Scope.Render),
        new("Render", "DrawIndexedPrimitives", Scope.Render),
        new("Render", "DrawIndexedPrimitivesInstanced", Scope.Render),
        new("Compute", "SetComputePipelineState", Scope.Compute),
        new("Compute", "SetBuffer", Scope.Compute),
        new("Compute", "SetBytes", Scope.Compute),
        new("Compute", "SetTexture", Scope.Compute),
        new("Compute", "DispatchThreadgroups", Scope.Compute),
        new("Blit", "CopyFromBuffer", Scope.Blit),
        new("Blit", "FillBuffer", Scope.Blit),
        new("Getters", "Length", Scope.None),
        new("Getters", "Contents", Scope.None),
        new("Getters", "Width", Scope.None),
        new("Getters", "MaxThreadsPerThreadgroup", Scope.None),
        new("Strings", "SetLabel", Scope.None, 1000),
        new("Strings", "GetLabel", Scope.None, 1000),
        new("Objects", "CommandBuffer", Scope.None, 500),
        new("Objects", "RenderCommandEncoder", Scope.CommandBuffer, 200),
        new("Objects", "RenderPassDescriptor", Scope.None, 500),
        new("Objects", "NewBuffer", Scope.None, 200),
        new("Objects", "NewTexture", Scope.None, 200),
        new("Objects", "NewLibraryError", Scope.None, 100),
        new("Objects", "AddCompletedHandler", Scope.CommandBuffer, 200),
        new("Metal 4", "SetAddress", Scope.Render4),
        new("Metal 4", "SetArgumentTexture", Scope.Render4),
        new("Metal 4", "SetRenderPipelineState4", Scope.Render4),
        new("Metal 4", "SetViewport4", Scope.Render4),
        new("Metal 4", "DrawPrimitives4", Scope.Render4),
    ];
}

/// <summary>
/// A way of reaching Metal. The loops are delegates, so the call to one of them is paid once per sample.
/// </summary>
public abstract class Variant(string id, string name)
{
    public string Id { get; } = id;

    public string Name { get; } = name;

    /// <summary>
    /// Loops that make a call n times, by the name of the call.
    /// </summary>
    public Dictionary<string, Action<int>> Loops { get; } = [];

    /// <summary>
    /// Receives the encoder, or the command buffer, that the loops use.
    /// </summary>
    public abstract void Attach(Scope scope, nint target);

    public abstract void Detach();

    /// <summary>
    /// Encodes and commits a frame. The command buffer is only valid while the autorelease pool is.
    /// </summary>
    public abstract nint Frame(int draws);

    /// <summary>
    /// Releases the frame once the GPU has finished with it.
    /// </summary>
    public abstract void ReleaseFrame();
}
