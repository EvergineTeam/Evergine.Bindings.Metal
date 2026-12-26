namespace MetalExamples;

using Evergine.Bindings.Metal;

/// <summary>
/// Draws the same triangle with Metal 4. The differences: a compiler creates the pipeline, an allocator holds the
/// memory of the commands, the arguments go in a table, and the resources that the GPU uses are declared in a residency
/// set.
/// </summary>
public static unsafe class Triangle4
{
    public static uint[] Render(MTLDevice device, int size)
    {
        var compilerDescriptor = MTL4CompilerDescriptor.New();
        var compiler = device.NewCompiler(compilerDescriptor, out var error);
        Examples.Check(compiler.IsNull, error);
        var libraryDescriptor = MTL4LibraryDescriptor.New();
        libraryDescriptor.Name = "Triangle";
        libraryDescriptor.Source = Triangle.Shader;
        var library = compiler.NewLibrary(libraryDescriptor, out error);
        Examples.Check(library.IsNull, error);
        var vertexFunction = MTL4LibraryFunctionDescriptor.New();
        vertexFunction.Library = library;
        vertexFunction.Name = "vs";
        var fragmentFunction = MTL4LibraryFunctionDescriptor.New();
        fragmentFunction.Library = library;
        fragmentFunction.Name = "fs";
        var pipelineDescriptor = MTL4RenderPipelineDescriptor.New();
        pipelineDescriptor.VertexFunctionDescriptor = vertexFunction;
        pipelineDescriptor.FragmentFunctionDescriptor = fragmentFunction;
        var pipelineColor = pipelineDescriptor.ColorAttachments[0];
        pipelineColor.PixelFormat = MTLPixelFormat.RGBA8Unorm;
        var pipeline = compiler.NewRenderPipelineState(pipelineDescriptor, default, out error);
        Examples.Check(pipeline.IsNull, error);

        var vertices = device.NewBuffer((nuint)Triangle.Vertices.Length * sizeof(float), MTLResourceOptions.StorageModeShared);
        Triangle.Vertices.CopyTo(new Span<float>(vertices.Contents(), Triangle.Vertices.Length));
        var textureDescriptor = MTLTextureDescriptor.Texture2DDescriptor(MTLPixelFormat.RGBA8Unorm, (nuint)size, (nuint)size, false);
        textureDescriptor.Usage = MTLTextureUsage.RenderTarget;
        textureDescriptor.StorageMode = MTLStorageMode.Shared;
        var texture = device.NewTexture(textureDescriptor);

        var residencyDescriptor = MTLResidencySetDescriptor.New();
        var residency = device.NewResidencySet(residencyDescriptor, out error);
        Examples.Check(residency.IsNull, error);
        residency.AddAllocations([vertices, texture]);
        residency.Commit();
        var tableDescriptor = MTL4ArgumentTableDescriptor.New();
        tableDescriptor.MaxBufferBindCount = 1;
        var arguments = device.NewArgumentTable(tableDescriptor, out error);
        Examples.Check(arguments.IsNull, error);
        arguments.SetAddress(vertices.GpuAddress, 0);

        var pass = MTL4RenderPassDescriptor.New();
        var color = pass.ColorAttachments[0];
        color.Texture = texture;
        color.LoadAction = MTLLoadAction.Clear;
        color.ClearColor = new MTLClearColor { Red = 0.2, Green = 0.2, Blue = 0.2, Alpha = 1 };
        color.StoreAction = MTLStoreAction.Store;

        var queue = device.NewMTL4CommandQueue();
        queue.AddResidencySet(residency);
        var allocator = device.NewCommandAllocator();
        var commands = device.NewCommandBuffer();
        commands.BeginCommandBuffer(allocator);
        var encoder = commands.RenderCommandEncoder(pass);
        encoder.SetRenderPipelineState(pipeline);
        encoder.SetArgumentTable(arguments, MTLRenderStages.Vertex);
        encoder.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
        encoder.EndEncoding();
        commands.EndCommandBuffer();

        using var finished = new ManualResetEventSlim();
        string? failure = null;
        var options = MTL4CommitOptions.New();
        options.AddFeedbackHandler(feedback =>
        {
            failure = feedback.Error.IsNull ? null : feedback.Error.ToString();
            finished.Set();
        });
        queue.Commit([commands], options);
        if (!finished.Wait(TimeSpan.FromSeconds(10)) || failure != null)
        {
            throw new InvalidOperationException(failure ?? "The GPU has not finished.");
        }

        var pixels = Pixels.Read(texture, size);
        options.Release();
        commands.Release();
        allocator.Release();
        queue.Release();
        pass.Release();
        arguments.Release();
        tableDescriptor.Release();
        residency.Release();
        residencyDescriptor.Release();
        texture.Release();
        vertices.Release();
        pipeline.Release();
        pipelineDescriptor.Release();
        fragmentFunction.Release();
        vertexFunction.Release();
        library.Release();
        libraryDescriptor.Release();
        compiler.Release();
        compilerDescriptor.Release();

        return pixels;
    }
}
