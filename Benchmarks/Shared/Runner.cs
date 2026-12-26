using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: DisableRuntimeMarshalling]

namespace MetalBench;

using Evergine.Bindings.Metal;

/// <summary>
/// Runs every variant and writes one CSV row per measurement.
/// </summary>
public static unsafe class Runner
{
    private const int DrawsPerFrame = 5000;
    private const int Rounds = 20;

    /// <summary>
    /// Runs the benchmark. The variants take turns inside each round, so a slow moment of the machine reaches them all.
    /// </summary>
    /// <param name="label">What identifies the run in the results, such as "net10.0 JIT".</param>
    /// <param name="passes">How many times to repeat the whole measurement.</param>
    /// <param name="write">Receives each line of the results.</param>
    public static void Run(string label, int passes, Action<string> write)
    {
        using AutoreleasePool pool = AutoreleasePool.Push();
        Scene scene = Scene.Create();
        write($"# label: {label}");
        write($"# device: {scene.Device.Name}");
        write($"# runtime: {RuntimeInformation.FrameworkDescription}, {RuntimeInformation.OSDescription}, {RuntimeInformation.ProcessArchitecture}");
        write($"# mono: {Type.GetType("Mono.RuntimeStructs") is not null}, jit: {RuntimeFeature.IsDynamicCodeCompiled}, Metal 4: {!scene.Arguments.IsNull}");

        Variant[] variants =
        [
#if MACOS || IOS
            new MicrosoftVariant(scene),
#endif
            new GeneratedVariant(scene),
            new NativeVariant(scene),
        ];

        for (int warmup = 0; warmup < 2; warmup++)
        {
            Measure(scene, variants, 0, null);
            write($"# warmup {warmup + 1}");
            Thread.Sleep(300);
        }

        write("label,pass,id,area,call,unit,mean,median,p10,p90,managed_bytes");
        for (int pass = 1; pass <= passes; pass++)
        {
            Measure(scene, variants, pass, row => write($"{label},{row}"));
        }
    }

    /// <summary>
    /// Measures every call and a frame. The time of a call includes draining the autorelease pool, so what it leaves
    /// there is paid by whoever left it. The Metal 4 commands are encoded but not committed. A variant without a call
    /// is left out of it.
    /// </summary>
    private static void Measure(Scene scene, Variant[] all, int pass, Action<string>? write)
    {
        double[][] samples = new double[all.Length][];
        long[] allocated = new long[all.Length];
        foreach (Call call in Call.All.Where(c => c.Scope != Scope.Render4 || !scene.Arguments.IsNull))
        {
            Variant[] variants = all.Where(v => v.Loops.ContainsKey(call.Name)).ToArray();
            Reset(samples, allocated);
            for (int round = 0; round < Rounds; round++)
            {
                for (int turn = 0; turn < variants.Length; turn++)
                {
                    int v = (turn + round) % variants.Length;
                    using AutoreleasePool pool = AutoreleasePool.Push();
                    MTLCommandBuffer commandBuffer = scene.Queue.CommandBuffer();
                    MTLCommandEncoder encoder = default;
                    switch (call.Scope)
                    {
                        case Scope.Render:
                            MTLRenderCommandEncoder render = commandBuffer.RenderCommandEncoder(scene.Pass);
                            render.SetRenderPipelineState(scene.Pipeline0);
                            render.SetVertexBuffer(scene.Buffer0, 0, 0);
                            render.SetVertexBuffer(scene.Buffer1, 0, 1);
                            render.SetFragmentBuffer(scene.Buffer1, 0, 0);
                            render.SetFragmentTexture(scene.Texture0, 0);
                            render.SetFragmentSamplerState(scene.Sampler, 0);
                            encoder = render;
                            break;
                        case Scope.Compute:
                            MTLComputeCommandEncoder compute = commandBuffer.ComputeCommandEncoder();
                            compute.SetComputePipelineState(scene.Compute0);
                            compute.SetBuffer(scene.Buffer1, 0, 0);
                            compute.SetBuffer(scene.Buffer0, 0, 1);
                            compute.SetTexture(scene.Texture0, 0);
                            encoder = compute;
                            break;
                        case Scope.Blit:
                            encoder = commandBuffer.BlitCommandEncoder();
                            break;
                        case Scope.Render4:
                            scene.Allocator.Reset();
                            scene.CommandBuffer4.BeginCommandBuffer(scene.Allocator);
                            MTL4RenderCommandEncoder render4 = scene.CommandBuffer4.RenderCommandEncoder(scene.Pass4);
                            render4.SetRenderPipelineState(scene.Pipeline0);
                            render4.SetArgumentTable(scene.Arguments, MTLRenderStages.Vertex | MTLRenderStages.Fragment);
                            encoder = new(render4.Handle);
                            break;
                    }

                    variants[v].Attach(call.Scope, encoder.IsNull ? commandBuffer.Handle : encoder.Handle);
                    Action<int> loop = variants[v].Loops[call.Name];
                    long before = GC.GetAllocatedBytesForCurrentThread();
                    long start = Stopwatch.GetTimestamp();
                    using (AutoreleasePool.Push())
                    {
                        loop(call.Repetitions);
                    }

                    samples[v][round] = Stopwatch.GetElapsedTime(start).TotalNanoseconds / call.Repetitions;
                    allocated[v] += (GC.GetAllocatedBytesForCurrentThread() - before) / call.Repetitions;
                    variants[v].Detach();

                    if (!encoder.IsNull)
                    {
                        encoder.EndEncoding();
                    }

                    if (call.Scope == Scope.Render4)
                    {
                        scene.CommandBuffer4.EndCommandBuffer();
                    }

                    commandBuffer.Commit();
                    Wait(commandBuffer, variants[v], call.Name);
                }
            }

            Report(variants, samples, allocated, pass, $"{call.Area},{call.Name},ns/call", write);
        }

        Reset(samples, allocated);
        for (int round = 0; round < Rounds; round++)
        {
            for (int turn = 0; turn < all.Length; turn++)
            {
                int v = (turn + round) % all.Length;
                using AutoreleasePool pool = AutoreleasePool.Push();
                long before = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                nint commandBuffer = all[v].Frame(DrawsPerFrame);
                samples[v][round] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                allocated[v] += GC.GetAllocatedBytesForCurrentThread() - before;
                Wait(new(commandBuffer), all[v], "Frame");
                all[v].ReleaseFrame();
            }
        }

        Report(all, samples, allocated, pass, $"Frame,Frame{DrawsPerFrame},ms", write);
    }

    private static void Wait(MTLCommandBuffer commandBuffer, Variant variant, string call)
    {
        commandBuffer.WaitUntilCompleted();
        if (commandBuffer.Status != MTLCommandBufferStatus.Completed)
        {
            throw new InvalidOperationException($"Variant {variant.Id}, {call}: {commandBuffer.Error}");
        }
    }

    private static void Reset(double[][] samples, long[] allocated)
    {
        for (int v = 0; v < samples.Length; v++)
        {
            samples[v] = new double[Rounds];
            allocated[v] = 0;
        }
    }

    private static void Report(Variant[] variants, double[][] samples, long[] allocated, int pass, string call, Action<string>? write)
    {
        for (int v = 0; v < variants.Length; v++)
        {
            Array.Sort(samples[v]);
            write?.Invoke(string.Create(
                CultureInfo.InvariantCulture,
                $"{pass},{variants[v].Id},{call},{samples[v].Average():F3},{samples[v][Rounds / 2]:F3},{samples[v][Rounds / 10]:F3},{samples[v][Rounds * 9 / 10]:F3},{allocated[v] / Rounds}"));
        }
    }
}
