namespace MetalExamples;

using Evergine.Bindings.Metal;

/// <summary>
/// Draws the triangle in the layer of a window. The window can come from any library: only the pointer of its
/// CAMetalLayer is needed.
/// </summary>
public sealed unsafe class LayerTriangle
{
    private readonly CAMetalLayer layer;
    private readonly MTLRenderPipelineState pipeline;
    private readonly MTLBuffer vertices;
    private readonly MTLCommandQueue queue;

    /// <param name="layer">The pointer of the CAMetalLayer.</param>
    /// <param name="width">In pixels.</param>
    /// <param name="height">In pixels.</param>
    public LayerTriangle(nint layer, double width, double height)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        this.layer = new CAMetalLayer(layer)
        {
            Device = device,
            PixelFormat = MTLPixelFormat.BGRA8Unorm,
            DrawableSize = new CGSize(width, height),
        };

        var library = device.NewLibrary(Triangle.Shader, default, out var error);
        Examples.Check(library.IsNull, error);
        var pipelineDescriptor = MTLRenderPipelineDescriptor.New();
        pipelineDescriptor.VertexFunction = library.NewFunction("vs").Autorelease();
        pipelineDescriptor.FragmentFunction = library.NewFunction("fs").Autorelease();
        var pipelineColor = pipelineDescriptor.ColorAttachments[0];
        pipelineColor.PixelFormat = MTLPixelFormat.BGRA8Unorm;
        this.pipeline = device.NewRenderPipelineState(pipelineDescriptor, out error);
        Examples.Check(this.pipeline.IsNull, error);
        pipelineDescriptor.Release();
        library.Release();

        this.vertices = device.NewBuffer((nuint)Triangle.Vertices.Length * sizeof(float), MTLResourceOptions.StorageModeShared);
        Triangle.Vertices.CopyTo(new Span<float>(this.vertices.Contents(), Triangle.Vertices.Length));
        this.queue = device.NewCommandQueue();
        device.Release();
    }

    /// <summary>
    /// Draws a frame. The pool releases the drawable, which has to go back to the layer.
    /// </summary>
    public void Draw()
    {
        using var pool = AutoreleasePool.Push();
        var drawable = this.layer.NextDrawable();
        if (drawable.IsNull)
        {
            return;
        }

        var pass = MTLRenderPassDescriptor.RenderPassDescriptor();
        var color = pass.ColorAttachments[0];
        color.Texture = drawable.Texture;
        color.LoadAction = MTLLoadAction.Clear;
        color.ClearColor = new MTLClearColor { Red = 0.2, Green = 0.2, Blue = 0.2, Alpha = 1 };
        color.StoreAction = MTLStoreAction.Store;

        var commands = this.queue.CommandBuffer();
        var encoder = commands.RenderCommandEncoder(pass);
        encoder.SetRenderPipelineState(this.pipeline);
        encoder.SetVertexBuffer(this.vertices, 0, 0);
        encoder.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
        encoder.EndEncoding();
        commands.PresentDrawable(drawable);
        commands.Commit();
    }
}
