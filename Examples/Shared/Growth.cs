namespace MetalExamples;

using Evergine.Bindings.Metal;

public static unsafe class Growth
{
    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        kernel void square(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]]) { values[id] *= values[id]; }
        """;

    private const string Other = """
        #include <metal_stdlib>
        using namespace metal;
        kernel void cube(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]]) { values[id] *= values[id] * values[id]; }
        """;

    public static bool Run(Action<string> write)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var keptPipeline = device.NewComputePipelineState(device.NewLibrary(Other, default, out _).NewFunction("cube"), out _);
        var keptQueue = device.NewCommandQueue();
        string[] names = ["same pipeline, same queue", "same pipeline, new queue", "new pipeline, same queue", "new pipeline, new queue", "new pipeline, new queue, not dispatched"];
        for (var mode = 0; mode < 5; mode++)
        {
            var line = $"C# {names[mode]}:";
            for (var batch = 0; batch < 5; batch++)
            {
                Memory.Repeat(
                    () =>
                    {
                        var pipeline = keptPipeline.Retain();
                        if (mode >= 2)
                        {
                            pipeline.Release();
                            var library = device.NewLibrary(Shader, default, out _);
                            var function = library.NewFunction("square");
                            pipeline = device.NewComputePipelineState(function, out _);
                            function.Release();
                            library.Release();
                        }

                        var buffer = device.NewBuffer(256, MTLResourceOptions.StorageModeShared);
                        var queue = mode is 0 or 2 ? keptQueue.Retain() : device.NewCommandQueue();
                        var commands = queue.CommandBuffer();
                        var encoder = commands.ComputeCommandEncoder();
                        encoder.SetComputePipelineState(pipeline);
                        encoder.SetBuffer(buffer, 0, 0);
                        if (mode != 4)
                        {
                            encoder.DispatchThreadgroups(new MTLSize { Width = 1, Height = 1, Depth = 1 }, new MTLSize { Width = 64, Height = 1, Depth = 1 });
                        }

                        encoder.EndEncoding();
                        commands.Commit();
                        commands.WaitUntilCompleted();
                        queue.Release();
                        buffer.Release();
                        pipeline.Release();
                    },
                    300);
                var (blocks, _, gpu) = Memory.Measure(device);
                line += $"  {gpu / 1024}K/{blocks}";
            }

            write(line);
        }

        var example = "C# example:";
        var numbers = new float[64];
        for (var batch = 0; batch < 5; batch++)
        {
            Memory.Repeat(() => Compute.Square(device, numbers), 300);
            var (blocks, _, gpu) = Memory.Measure(device);
            example += $"  {gpu / 1024}K/{blocks}";
        }

        write(example);

        return true;
    }
}
