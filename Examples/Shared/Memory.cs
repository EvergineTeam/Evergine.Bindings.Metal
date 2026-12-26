namespace MetalExamples;

using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;

/// <summary>
/// Repeats a frame and the examples thousands of times, and checks that the memory does not grow.
/// </summary>
public static unsafe class Memory
{
    private const int WarmUp = 2_000;
    private const int Batches = 5;

    /// <summary>
    /// A leak of an object each time makes most of the batches grow. The caches of Metal are full after the warm-up, and
    /// what the system does meanwhile, which in an iPhone is hundreds of blocks, only changes some batches. The first
    /// case keeps an object each time, to prove that the check sees it. The frame does what a program does: it draws in
    /// a layer, encodes with labels, creates and releases resources, and waits for a handler.
    /// Two systems keep something of each pipeline that is created, in C++ exactly the same as here: the Mac of a virtual
    /// machine, 4 KB of the GPU, so that memory is only shown; and iOS 17, some blocks, so there the examples, which
    /// create pipelines, are not counted as an error.
    /// </summary>
    /// <param name="write">Receives a line per case.</param>
    /// <returns>Whether only what has to grow does.</returns>
    public static bool Check(Action<string> write)
    {
        ObjC.ReportExceptions();
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var metal4 = device.SupportsFamily(MTLGPUFamily.Metal4);
        var queue = device.NewCommandQueue();
        var layer = CAMetalLayer.Layer();
        var triangle = new LayerTriangle(layer.Handle, 64, 64);
        var numbers = new float[64];
        var kept = new List<MTLTextureDescriptor>();
        using var completed = new SemaphoreSlim(0);

        var right = true;
        foreach (var (name, count, action) in new (string, int, Action?)[]
        {
            ("Object kept on purpose", 500, () => kept.Add(MTLTextureDescriptor.New())),
            ("Frame", 2_000, () =>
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
            ("Triangle", 500, () => Triangle.Render(device, 16)),
            ("Triangle4", 2_000, metal4 ? () => Triangle4.Render(device, 16) : null),
            ("Compute", 500, () => Compute.Square(device, numbers)),
        })
        {
            if (action == null)
            {
                write($"{name}: this device does not have Metal 4");
                continue;
            }

            var blocks = new long[Batches + 1];
            var gpu = new long[Batches + 1];
            for (var batch = 0; batch <= Batches; batch++)
            {
                for (var i = 0; i < (batch == 0 ? WarmUp : count); i++)
                {
                    using var each = AutoreleasePool.Push();
                    action();
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                malloc_zone_statistics(0, out var statistics);
                blocks[batch] = statistics.Blocks;
                gpu[batch] = (long)device.CurrentAllocatedSize;
            }

            var growth = blocks.Skip(1).Zip(blocks, (after, before) => after - before).ToArray();
            var leaks = growth.Order().ElementAt(Batches / 2) > count / 2;
            var keepsPipelines = OperatingSystem.IsIOS() && !OperatingSystem.IsIOSVersionAtLeast(18) && name is not ("Object kept on purpose" or "Frame");
            right &= keepsPipelines || leaks == (name == "Object kept on purpose");
            write($"{name}: {Batches} x {count} times, {(leaks ? "grows" : "does not grow")}, blocks {string.Join(" ", growth.Select(g => $"{g:+0;-0;0}"))}, GPU {(gpu[Batches] - gpu[0]) / 1024:+0;-0;0} KB");
        }

        kept.ForEach(d => d.Release());
        queue.Release();
        device.Release();

        return right;
    }

    [DllImport("/usr/lib/libSystem.dylib")]
    private static extern void malloc_zone_statistics(nint zone, out Statistics statistics);

    private struct Statistics
    {
        public uint Blocks;
        public nuint Size;
        public nuint MaximumSize;
        public nuint Allocated;
    }
}
