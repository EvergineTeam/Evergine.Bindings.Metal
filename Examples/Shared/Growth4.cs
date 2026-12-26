namespace MetalExamples;

using Evergine.Bindings.Metal;

public static unsafe class Growth4
{
    public static bool Run(Action<string> write)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var compiler = device.NewCompiler(MTL4CompilerDescriptor.New(), out _);
        var queue = device.NewMTL4CommandQueue();
        var allocator = device.NewCommandAllocator();
        var shared = device.NewSharedEvent();
        var value = 0ul;
        var buffer = device.NewBuffer(256, MTLResourceOptions.StorageModeShared);
        Triangle.Vertices.CopyTo(new Span<float>(buffer.Contents(), Triangle.Vertices.Length));
        var textureDescriptor = MTLTextureDescriptor.Texture2DDescriptor(MTLPixelFormat.RGBA8Unorm, 16, 16, false);
        textureDescriptor.Usage = MTLTextureUsage.RenderTarget;
        textureDescriptor.StorageMode = MTLStorageMode.Shared;
        var texture = device.NewTexture(textureDescriptor);
        var residency = device.NewResidencySet(MTLResidencySetDescriptor.New(), out _);
        residency.AddAllocations([buffer, texture]);
        residency.Commit();
        queue.AddResidencySet(residency);
        var libraryDescriptor = MTL4LibraryDescriptor.New();
        libraryDescriptor.Name = "Triangle";
        libraryDescriptor.Source = Triangle.Shader;
        var library = compiler.NewLibrary(libraryDescriptor, out _);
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
        var pipeline = compiler.NewRenderPipelineState(pipelineDescriptor, default, out _);
        var tableDescriptor = MTL4ArgumentTableDescriptor.New();
        tableDescriptor.MaxBufferBindCount = 1;
        var arguments = device.NewArgumentTable(tableDescriptor, out _);
        arguments.SetAddress(buffer.GpuAddress, 0);

        void Draw(MTL4CommandQueue q)
        {
            var pass = MTL4RenderPassDescriptor.New();
            var color = pass.ColorAttachments[0];
            color.Texture = texture;
            color.LoadAction = MTLLoadAction.Clear;
            color.StoreAction = MTLStoreAction.Store;
            var commands = device.NewCommandBuffer();
            commands.BeginCommandBuffer(allocator);
            var encoder = commands.RenderCommandEncoder(pass);
            encoder.SetRenderPipelineState(pipeline);
            encoder.SetArgumentTable(arguments, MTLRenderStages.Vertex);
            encoder.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
            encoder.EndEncoding();
            commands.EndCommandBuffer();
            q.Commit([commands]);
            q.SignalEvent(shared, ++value);
            shared.WaitUntilSignaledValue(value, 5000);
            commands.Release();
            pass.Release();
        }

        Thread.Sleep(3000);
        foreach (var (name, action) in new (string, Action)[]
        {
            ("nothing", () => { }),
            ("managed wait, without Metal", () =>
            {
                using var finished = new ManualResetEventSlim();
                ThreadPool.UnsafeQueueUserWorkItem(_ => finished.Set(), null);
                finished.Wait(TimeSpan.FromSeconds(10));
            }),
            ("draw", () => Draw(queue)),
            ("draw in a new queue", () =>
            {
                var other = device.NewMTL4CommandQueue();
                other.AddResidencySet(residency);
                Draw(other);
                other.Release();
            }),
            ("texture", () => device.NewTexture(textureDescriptor).Release()),
            ("pipeline", () => compiler.NewRenderPipelineState(pipelineDescriptor, default, out _).Release()),
            ("pipeline of a new library", () =>
            {
                var otherLibrary = compiler.NewLibrary(libraryDescriptor, out _);
                vertexFunction.Library = otherLibrary;
                fragmentFunction.Library = otherLibrary;
                compiler.NewRenderPipelineState(pipelineDescriptor, default, out _).Release();
                otherLibrary.Release();
            }),
            ("everything", () => Triangle4.Render(device, 16)),
        })
        {
            Memory.Repeat(action, 100);
            var last = Memory.Measure(device);
            var line = name + ":";
            for (var batch = 0; batch < 7; batch++)
            {
                Memory.Repeat(action, 300);
                var now = Memory.Measure(device);
                line += $" {now.Blocks - last.Blocks:+0;-0;0}/{(now.Footprint - last.Footprint) / 1024:+0;-0;0}K";
                last = now;
            }

            write(line);
        }

        return true;
    }
}
