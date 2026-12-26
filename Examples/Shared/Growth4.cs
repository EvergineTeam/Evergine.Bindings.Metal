namespace MetalExamples;

using Evergine.Bindings.Metal;

public static unsafe class Growth4
{
    public static bool Run(Action<string> write)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var compilerDescriptor = MTL4CompilerDescriptor.New();
        var compiler = device.NewCompiler(compilerDescriptor, out _);
        var queue = device.NewMTL4CommandQueue();
        var allocator = device.NewCommandAllocator();
        var shared = device.NewSharedEvent();
        var value = 0ul;
        var buffer = device.NewBuffer(256, MTLResourceOptions.StorageModeShared);
        var block = ObjCBlock.New<MTL4CommitFeedback>(_ => { });

        void Commit(MTL4CommandQueue q, MTL4CommitOptions options)
        {
            var commands = device.NewCommandBuffer();
            commands.BeginCommandBuffer(allocator);
            commands.EndCommandBuffer();
            if (options.IsNull)
            {
                q.Commit([commands]);
            }
            else
            {
                q.Commit([commands], options);
            }

            q.SignalEvent(shared, ++value);
            shared.WaitUntilSignaledValue(value, 5000);
            commands.Release();
        }

        foreach (var (name, action) in new (string, Action)[]
        {
            ("nothing", () => { }),
            ("block", () => ObjCBlock.New<MTL4CommitFeedback>(_ => { }).Release()),
            ("options", () => MTL4CommitOptions.New().Release()),
            ("options with handler, not used", () =>
            {
                var options = MTL4CommitOptions.New();
                options.AddFeedbackHandler(_ => { });
                options.Release();
            }),
            ("options with the same block, not used", () =>
            {
                var options = MTL4CommitOptions.New();
                options.AddFeedbackHandler(block);
                options.Release();
            }),
            ("commit", () => Commit(queue, default)),
            ("commit with options without handler", () =>
            {
                var options = MTL4CommitOptions.New();
                Commit(queue, options);
                options.Release();
            }),
            ("commit with the same block", () =>
            {
                var options = MTL4CommitOptions.New();
                options.AddFeedbackHandler(block);
                Commit(queue, options);
                options.Release();
            }),
            ("commit with handler", () =>
            {
                var options = MTL4CommitOptions.New();
                options.AddFeedbackHandler(_ => { });
                Commit(queue, options);
                options.Release();
            }),
            ("queue", () => device.NewMTL4CommandQueue().Release()),
            ("allocator", () => device.NewCommandAllocator().Release()),
            ("command buffer", () => device.NewCommandBuffer().Release()),
            ("compiler", () => device.NewCompiler(compilerDescriptor, out _).Release()),
            ("library", () =>
            {
                var descriptor = MTL4LibraryDescriptor.New();
                descriptor.Name = "Triangle";
                descriptor.Source = Triangle.Shader;
                compiler.NewLibrary(descriptor, out _).Release();
                descriptor.Release();
            }),
            ("function descriptor", () =>
            {
                var descriptor = MTL4LibraryFunctionDescriptor.New();
                descriptor.Name = "vs";
                descriptor.Release();
            }),
            ("pipeline descriptor", () =>
            {
                var descriptor = MTL4RenderPipelineDescriptor.New();
                var color = descriptor.ColorAttachments[0];
                color.PixelFormat = MTLPixelFormat.RGBA8Unorm;
                descriptor.Release();
            }),
            ("pass descriptor", () =>
            {
                var pass = MTL4RenderPassDescriptor.New();
                var color = pass.ColorAttachments[0];
                color.LoadAction = MTLLoadAction.Clear;
                pass.Release();
            }),
            ("residency set", () =>
            {
                var descriptor = MTLResidencySetDescriptor.New();
                var residency = device.NewResidencySet(descriptor, out _);
                residency.AddAllocations([buffer]);
                residency.Commit();
                residency.Release();
                descriptor.Release();
            }),
            ("argument table", () =>
            {
                var descriptor = MTL4ArgumentTableDescriptor.New();
                descriptor.MaxBufferBindCount = 1;
                device.NewArgumentTable(descriptor, out _).Release();
                descriptor.Release();
            }),
            ("everything", () => Triangle4.Render(device, 16)),
        })
        {
            Memory.Repeat(action, 100);
            var last = Memory.Measure(device);
            var line = name + ":";
            for (var batch = 0; batch < 4; batch++)
            {
                Memory.Repeat(action, 300);
                if (batch == 3)
                {
                    Thread.Sleep(200);
                }

                var now = Memory.Measure(device);
                line += $" {now.Blocks - last.Blocks:+0;-0;0}";
                last = now;
            }

            write(line);
        }

        return true;
    }
}
