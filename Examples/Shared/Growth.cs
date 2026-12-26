namespace MetalExamples;

using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;

public static unsafe class Growth
{
    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        kernel void square(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]])
        {
            values[id] *= values[id];
        }
        """;

    public static bool Run(Action<string> write)
    {
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var numbers = new float[64];
        var compute = Marshal.StringToCoTaskMemUTF8(Shader);
        var triangle = Marshal.StringToCoTaskMemUTF8(Triangle.Shader);
        Thread.Sleep(2000);
        string[] names = ["library", "library and function", "library, function and pipeline", "whole computation", "whole triangle"];
        for (var mode = 0; mode < names.Length; mode++)
        {
            foreach (var language in new[] { "C++", "C# " })
            {
                var line = $"{language} {names[mode]}:";
                uint last = 0;
                for (var batch = 0; batch < 4; batch++)
                {
                    for (var i = 0; i < 300; i++)
                    {
                        using var each = AutoreleasePool.Push();
                        if (language == "C++")
                        {
                            native_step(device.Handle, mode, compute, triangle);
                        }
                        else if (mode == 4)
                        {
                            Triangle.Render(device, 16);
                        }
                        else if (mode == 3)
                        {
                            Compute.Square(device, numbers);
                        }
                        else
                        {
                            var library = device.NewLibrary(Shader, default, out _);
                            if (mode >= 1)
                            {
                                var function = library.NewFunction("square");
                                if (mode == 2)
                                {
                                    device.NewComputePipelineState(function, out _).Release();
                                }

                                function.Release();
                            }

                            library.Release();
                        }
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    malloc_zone_statistics(0, out var statistics);
                    line += batch == 0 ? string.Empty : $" {((double)statistics.Blocks - last) / 300:0.00}";
                    last = statistics.Blocks;
                }

                write(line + " blocks each time");
            }
        }

        return true;
    }

    [DllImport("__Internal")]
    private static extern void native_step(nint device, int mode, nint compute, nint triangle);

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
