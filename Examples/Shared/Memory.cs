namespace MetalExamples;

using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;

/// <summary>
/// Repeats a frame and the examples thousands of times, and checks that the memory does not grow.
/// </summary>
public static unsafe class Memory
{
    private const string Library = "/usr/lib/libSystem.dylib";

    /// <summary>
    /// The first case keeps an object each time, to prove that the check sees it. The frame does what a program does:
    /// it draws in a layer, encodes with labels, creates and releases resources, and waits for a handler.
    /// </summary>
    /// <param name="write">Receives a line per case.</param>
    /// <returns>Whether only the first case grows.</returns>
    public static bool Check(Action<string> write)
    {
        ObjC.ReportExceptions();
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var queue = device.NewCommandQueue();
        var layer = CAMetalLayer.Layer();
        if (OperatingSystem.IsMacOS())
        {
            layer.DisplaySyncEnabled = false;
        }

        var triangle = new LayerTriangle(layer.Handle, 64, 64);
        var numbers = new float[64];
        var kept = new List<MTLTextureDescriptor>();
        using var completed = new SemaphoreSlim(0);

        var right = true;
        foreach (var (name, count, grows, action) in new (string, int, bool, Action)[]
        {
            ("Object kept on purpose", 1_000, true, () => kept.Add(MTLTextureDescriptor.New())),
            ("Frame", 10_000, false, () =>
            {
                triangle.Draw();
                var buffer = device.NewBuffer(256, MTLResourceOptions.StorageModeShared);
                buffer.Label = "Frame";
                var commands = queue.CommandBuffer();
                commands.Label = "Commands of the frame";
                var encoder = commands.BlitCommandEncoder();
                encoder.PushDebugGroup("Fill");
                encoder.FillBuffer(buffer, new NSRange { Length = 256 }, 1);
                encoder.PopDebugGroup();
                encoder.EndEncoding();
                commands.AddCompletedHandler(_ => completed.Release());
                commands.Commit();
                buffer.Release();
                completed.Wait();
            }),
            ("Triangle", 500, false, () => Triangle.Render(device, 16)),
            ("Triangle4", device.SupportsFamily(MTLGPUFamily.Metal4) ? 500 : 0, false, () => Triangle4.Render(device, 16)),
            ("Compute", 500, false, () => Compute.Square(device, numbers)),
        })
        {
            Repeat(action, count / 5);
            var (blocks, footprint, gpu) = Measure(device);
            Repeat(action, count);
            var after = Measure(device);
            right &= after.Blocks - blocks > count / 10 == grows && after.Gpu <= gpu;
            write($"{name}: {count} times, {after.Blocks - blocks:+0;-0;0} blocks of memory, {(after.Footprint - footprint) / 1024:+0;-0;0} KB, {after.Gpu - gpu:+0;-0;0} bytes of the GPU");
        }

        kept.ForEach(d => d.Release());
        queue.Release();
        device.Release();

        return right;
    }

    internal static void Repeat(Action action, int count)
    {
        for (var i = 0; i < count; i++)
        {
            using var pool = AutoreleasePool.Push();
            action();
        }
    }

    internal static (long Blocks, long Footprint, long Gpu) Measure(MTLDevice device)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        malloc_zone_statistics(0, out var statistics);
        var usage = stackalloc long[12];
        _ = proc_pid_rusage(Environment.ProcessId, 0, usage);

        return (statistics.Blocks, usage[9], (long)device.CurrentAllocatedSize);
    }

    [DllImport(Library)]
    private static extern void malloc_zone_statistics(nint zone, out Statistics statistics);

    /// <summary>
    /// The version 0 of the usage is an identifier of 16 bytes and ten numbers. The eighth is the footprint.
    /// </summary>
    [DllImport(Library)]
    private static extern int proc_pid_rusage(int process, int version, long* usage);

    private struct Statistics
    {
        public uint Blocks;
        public nuint Size;
        public nuint MaximumSize;
        public nuint Allocated;
    }
}
