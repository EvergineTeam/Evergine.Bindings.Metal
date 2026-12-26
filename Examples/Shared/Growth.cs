namespace MetalExamples;

using Evergine.Bindings.Metal;

public static unsafe class Growth
{
    public static bool Run(Action<string> write)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var numbers = new float[64];
        var shared = device.NewCommandQueue();
        foreach (var (name, action) in new (string, Action)[]
        {
            ("queue only", () => device.NewCommandQueue().Release()),
            ("queue and empty commands", () =>
            {
                var queue = device.NewCommandQueue();
                var commands = queue.CommandBuffer();
                commands.Commit();
                commands.WaitUntilCompleted();
                queue.Release();
            }),
            ("empty commands, same queue", () =>
            {
                var commands = shared.CommandBuffer();
                commands.Commit();
                commands.WaitUntilCompleted();
            }),
            ("buffer only", () => device.NewBuffer(256, MTLResourceOptions.StorageModeShared).Release()),
            ("compute", () => Compute.Square(device, numbers)),
            ("triangle", () => Triangle.Render(device, 16)),
        })
        {
            var line = name + ":";
            for (var batch = 0; batch < 9; batch++)
            {
                var clock = System.Diagnostics.Stopwatch.StartNew();
                Memory.Repeat(action, batch == 8 ? 0 : 500);
                if (batch == 8)
                {
                    Thread.Sleep(1500);
                }

                var (blocks, footprint, gpu) = Memory.Measure(device);
                line += $"  {gpu / 1024}K/{blocks}/{footprint / 1024}K/{clock.ElapsedMilliseconds}ms";
            }

            write(line);
        }

        return true;
    }
}
