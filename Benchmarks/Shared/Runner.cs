using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MetalBench;

/// <summary>
/// The operations measured one by one.
/// </summary>
public enum Operation
{
    Length,
    SetVertexBuffer,
    SetFragmentTexture,
    SetViewport,
    DrawIndexed,
}

/// <summary>
/// A way of reaching Metal, seen by the runner.
/// </summary>
public abstract class Variant(string id, string name)
{
    public string Id { get; } = id;

    public string Name { get; } = name;

    /// <summary>
    /// Runs an operation n times on an open encoder and returns the elapsed ticks.
    /// </summary>
    public abstract long Run(Operation operation, nint encoder, int n);

    /// <summary>
    /// Encodes and commits a frame. The command buffer is only valid while the autorelease pool is.
    /// </summary>
    public abstract nint Frame(int draws);

    /// <summary>
    /// Releases the frame once the GPU has finished with it.
    /// </summary>
    public abstract void ReleaseFrame();
}

/// <summary>
/// A variant whose loops are managed.
/// </summary>
public sealed class ManagedVariant<T>(string id, string name, T commands) : Variant(id, name)
    where T : struct, ICommands
{
    private T commands = commands;

    public nuint Sum { get; private set; }

    public override long Run(Operation operation, nint encoder, int n)
    {
        this.commands.Attach(encoder);
        long start = Stopwatch.GetTimestamp();
        switch (operation)
        {
            case Operation.Length: this.Length(n); break;
            case Operation.SetVertexBuffer: this.SetVertexBuffer(n); break;
            case Operation.SetFragmentTexture: this.SetFragmentTexture(n); break;
            case Operation.SetViewport: this.SetViewport(n); break;
            case Operation.DrawIndexed: this.DrawIndexed(n); break;
        }

        long elapsed = Stopwatch.GetTimestamp() - start;
        this.commands.Detach();

        return elapsed;
    }

    public override nint Frame(int draws)
    {
        nint commandBuffer = this.commands.BeginFrame();
        for (int i = 0; i < draws; i++)
        {
            nuint offset = (nuint)(i & 1023) * 256;
            this.commands.SetPipeline(i & 1);
            this.commands.SetVertexBuffer(0, 0, 0);
            this.commands.SetVertexBuffer(1, offset, 1);
            this.commands.SetFragmentBuffer(1, offset, 0);
            this.commands.SetFragmentTexture(i & 1, 0);
            this.commands.SetFragmentSampler(0);
            this.commands.SetViewport(64 - (i & 1), 64);
            this.commands.DrawIndexed(3);
        }

        this.commands.EndFrame();

        return commandBuffer;
    }

    public override void ReleaseFrame() => this.commands.ReleaseFrame();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void Length(int n)
    {
        nuint sum = 0;
        for (int i = 0; i < n; i++)
        {
            sum += this.commands.Length(i & 1);
        }

        this.Sum += sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void SetVertexBuffer(int n)
    {
        for (int i = 0; i < n; i++)
        {
            this.commands.SetVertexBuffer(i & 1, (nuint)(i & 1023) * 256, 1);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void SetFragmentTexture(int n)
    {
        for (int i = 0; i < n; i++)
        {
            this.commands.SetFragmentTexture(i & 1, 0);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void SetViewport(int n)
    {
        for (int i = 0; i < n; i++)
        {
            this.commands.SetViewport(64 - (i & 1), 64);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void DrawIndexed(int n)
    {
        for (int i = 0; i < n; i++)
        {
            this.commands.DrawIndexed(3);
        }
    }
}

/// <summary>
/// Variant F: the loops of bench.cpp, the reference.
/// </summary>
public sealed unsafe class NativeVariant(Scene scene) : Variant("F", "C++ with metal-cpp")
{
    private readonly Scene scene = scene;

    public ulong Sum { get; private set; }

    public override long Run(Operation operation, nint encoder, int n)
    {
        fixed (Scene* pointer = &this.scene)
        {
            long start = Stopwatch.GetTimestamp();
            switch (operation)
            {
                case Operation.Length: this.Sum += Native.native_length(pointer, n); break;
                case Operation.SetVertexBuffer: Native.native_set_vertex_buffer(pointer, encoder, n); break;
                case Operation.SetFragmentTexture: Native.native_set_fragment_texture(pointer, encoder, n); break;
                case Operation.SetViewport: Native.native_set_viewport(pointer, encoder, n); break;
                case Operation.DrawIndexed: Native.native_draw_indexed(pointer, encoder, n); break;
            }

            return Stopwatch.GetTimestamp() - start;
        }
    }

    public override nint Frame(int draws)
    {
        fixed (Scene* pointer = &this.scene)
        {
            return Native.native_frame(pointer, draws);
        }
    }

    public override void ReleaseFrame()
    {
    }
}

/// <summary>
/// Runs every variant and writes one CSV row per measurement.
/// </summary>
public static class Runner
{
    private const int CallsPerSample = 5000;
    private const int DrawsPerFrame = 5000;
    private const int Rounds = 40;

    /// <summary>
    /// Runs the benchmark. The variants take turns inside each round, so a slow moment of the machine reaches them all.
    /// </summary>
    /// <param name="label">What identifies the run in the results, such as "net10.0 JIT".</param>
    /// <param name="passes">How many times to repeat the whole measurement.</param>
    /// <param name="write">Receives each line of the results.</param>
    public static void Run(string label, int passes, Action<string> write)
    {
        nint pool = ObjC.objc_autoreleasePoolPush();
        Scene scene = Scene.Create();
        write($"# label: {label}");
        write($"# device: {ObjC.ReadString(ObjC.Send(scene.Device, "name"u8))}");
        write($"# runtime: {RuntimeInformation.FrameworkDescription}, {RuntimeInformation.OSDescription}, {RuntimeInformation.ProcessArchitecture}");
        write($"# mono: {Type.GetType("Mono.RuntimeStructs") is not null}, jit: {RuntimeFeature.IsDynamicCodeCompiled}");

        Variant[] variants =
        [
#if MACOS || IOS
            new ManagedVariant<MicrosoftCommands>("A", "Microsoft binding", new MicrosoftCommands(scene)),
#endif
            new ManagedVariant<FunctionPointerCommands>("C", "Function pointer", new FunctionPointerCommands(scene)),
            new ManagedVariant<ImportCommands>("D", "DllImport", new ImportCommands(scene)),
            new ManagedVariant<WrapperCommands>("E", "C wrapper", new WrapperCommands(scene)),
            new NativeVariant(scene),
            new ManagedVariant<NoTransitionCommands>("G", "Function pointer, no GC transition", new NoTransitionCommands(scene)),
        ];

        for (int warmup = 0; warmup < 2; warmup++)
        {
            Measure(scene, variants, 0, null);
            write($"# warmup {warmup + 1}");
            Thread.Sleep(300);
        }

        write("label,pass,id,variant,operation,unit,median,p10,p90,managed_bytes");
        for (int pass = 1; pass <= passes; pass++)
        {
            Measure(scene, variants, pass, row => write($"{label},{row}"));
        }

        ObjC.objc_autoreleasePoolPop(pool);
    }

    private static void Measure(Scene scene, Variant[] variants, int pass, Action<string>? write)
    {
        double[][] samples = new double[variants.Length][];
        long[] allocated = new long[variants.Length];
        foreach (Operation operation in Enum.GetValues<Operation>())
        {
            Reset(samples, allocated);
            for (int round = 0; round < Rounds; round++)
            {
                for (int turn = 0; turn < variants.Length; turn++)
                {
                    int v = (turn + round) % variants.Length;
                    nint pool = ObjC.objc_autoreleasePoolPush();
                    FunctionPointerCommands setup = new(scene);
                    nint commandBuffer = setup.BeginFrame();
                    setup.SetPipeline(0);
                    setup.SetVertexBuffer(0, 0, 0);
                    setup.SetVertexBuffer(1, 0, 1);
                    setup.SetFragmentBuffer(1, 0, 0);
                    setup.SetFragmentTexture(0, 0);
                    setup.SetFragmentSampler(0);

                    long before = GC.GetAllocatedBytesForCurrentThread();
                    long ticks = variants[v].Run(operation, setup.Encoder, CallsPerSample);
                    allocated[v] += GC.GetAllocatedBytesForCurrentThread() - before;
                    samples[v][round] = Stopwatch.GetElapsedTime(0, ticks).TotalNanoseconds / CallsPerSample;

                    setup.EndFrame();
                    ObjC.Send(commandBuffer, "waitUntilCompleted"u8);
                    ObjC.objc_autoreleasePoolPop(pool);
                }
            }

            Report(variants, samples, allocated, pass, operation.ToString(), "ns/call", write);
        }

        Reset(samples, allocated);
        for (int round = 0; round < Rounds; round++)
        {
            for (int turn = 0; turn < variants.Length; turn++)
            {
                int v = (turn + round) % variants.Length;
                nint pool = ObjC.objc_autoreleasePoolPush();
                long before = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                nint commandBuffer = variants[v].Frame(DrawsPerFrame);
                samples[v][round] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                allocated[v] += GC.GetAllocatedBytesForCurrentThread() - before;

                ObjC.Send(commandBuffer, "waitUntilCompleted"u8);
                if (ObjC.Send(commandBuffer, "status"u8) != 4)
                {
                    throw new InvalidOperationException($"Variant {variants[v].Id}: {ObjC.ReadString(ObjC.Send(ObjC.Send(commandBuffer, "error"u8), "localizedDescription"u8))}");
                }

                variants[v].ReleaseFrame();
                ObjC.objc_autoreleasePoolPop(pool);
            }
        }

        Report(variants, samples, allocated, pass, $"Frame{DrawsPerFrame}", "ms", write);
    }

    private static void Reset(double[][] samples, long[] allocated)
    {
        for (int v = 0; v < samples.Length; v++)
        {
            samples[v] = new double[Rounds];
            allocated[v] = 0;
        }
    }

    private static void Report(Variant[] variants, double[][] samples, long[] allocated, int pass, string operation, string unit, Action<string>? write)
    {
        for (int v = 0; v < variants.Length; v++)
        {
            Array.Sort(samples[v]);
            write?.Invoke(string.Create(
                CultureInfo.InvariantCulture,
                $"{pass},{variants[v].Id},\"{variants[v].Name}\",{operation},{unit},{samples[v][Rounds / 2]:F3},{samples[v][Rounds / 10]:F3},{samples[v][Rounds * 9 / 10]:F3},{allocated[v] / Rounds}"));
        }
    }
}
