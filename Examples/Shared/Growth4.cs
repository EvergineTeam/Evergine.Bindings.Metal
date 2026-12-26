namespace MetalExamples;

using Evergine.Bindings.Metal;

public static unsafe class Growth4
{
    public static bool Run(Action<string> write)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        Thread.Sleep(2000);
        foreach (var (name, action) in new (string, Action)[]
        {
            ("Triangle4", () => Triangle4.Render(device, 16)),
            ("Triangle4 again", () => Triangle4.Render(device, 16)),
        })
        {
            var last = Memory.Measure(device);
            var line = name + ":";
            for (var batch = 0; batch < 10; batch++)
            {
                Memory.Repeat(action, 1000);
                var now = Memory.Measure(device);
                line += $" {now.Blocks - last.Blocks:+0;-0;0}/{(now.Footprint - last.Footprint) / 1024:+0;-0;0}K";
                last = now;
            }

            write(line);
        }

        return true;
    }
}
