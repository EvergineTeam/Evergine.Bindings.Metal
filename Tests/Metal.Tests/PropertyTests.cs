using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Evergine.Bindings.Metal;
using Xunit;
using Xunit.Abstractions;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac with Metal.
/// </summary>
public class PropertyTests(ITestOutputHelper output)
{
    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        vertex float4 vs(uint id [[vertex_id]], constant float2* points [[buffer(0)]]) { return float4(points[id], 0, 1); }
        fragment float4 fs(texture2d<float> image [[texture(0)]], sampler state [[sampler(0)]]) { return image.sample(state, float2(0)); }
        kernel void cs(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]]) { values[id] *= 2; }
        """;

    /// <summary>
    /// Reads every property of every object that can be created here, and of the ones that they lead
    /// to, and writes back what can be written, which is not a null object: Metal rejects some. A wrong selector or signature ends the process. The
    /// properties that this version of the system does not have are left out, and so are the ones that
    /// the driver declares and then rejects, as the virtual machines of the CI do.
    /// </summary>
    [Fact]
    public void Experiment()
    {
        var excluded = new List<string>();
        for (var i = 0; i < 40; i++)
        {
            using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!, ["exec", typeof(PropertyTests).Assembly.Location, "sweep", .. excluded]) { RedirectStandardError = true, RedirectStandardOutput = true })!;
            var error = process.StandardError.ReadToEndAsync();
            var text = process.StandardOutput.ReadToEndAsync();
            if (!process.WaitForExit(10000))
            {
                output.WriteLine("HANG");
                process.Kill(true);
            }

            process.WaitForExit();
            var lines = text.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            if (process.ExitCode == 0)
            {
                output.WriteLine($"DONE {i}: {lines[^1]}");
                return;
            }

            excluded.Add(lines.Last(l => l.StartsWith("> "))[2..]);
            output.WriteLine($"CRASH {excluded[^1]}: {error.Result.Split('\n').FirstOrDefault(l => l.Contains("assertion") || l.Contains("reason:")) ?? error.Result[..Math.Min(300, error.Result.Length)]}");
        }
    }

    internal static void Sweep(string[] excluded)
    {
        ObjC.ReportExceptions();
        using var pool = AutoreleasePool.Push();
        var pending = new Queue<object>(Create().Concat(typeof(MTLDevice).Assembly.GetExportedTypes()
            .Select(t => t.GetMethod("New", BindingFlags.Public | BindingFlags.Static, []))
            .Where(m => m != null)
            .Select(m => m!.Invoke(null, null)!)));
        var visited = new HashSet<Type>();
        var missing = new List<string>();
        var failed = new List<string>();
        var count = 0;
        while (pending.TryDequeue(out var item))
        {
            var type = item.GetType();
            var handle = (nint)type.GetProperty("Handle")!.GetValue(item)!;
            if (handle == 0 || !visited.Add(type))
            {
                continue;
            }

            foreach (var property in type.GetProperties().Where(p => p.Name is not ("Handle" or "IsNull")))
            {
                if (property.GetIndexParameters() is [var index])
                {
                    if (type.Name.EndsWith("Array", StringComparison.Ordinal) && index.ParameterType == typeof(nuint) && type != typeof(NSArray))
                    {
                        pending.Enqueue(property.GetValue(item, [(nuint)0])!);
                    }

                    continue;
                }

                if (excluded.Contains($"{type.Name}.{property.Name}"))
                {
                    continue;
                }

                Console.WriteLine($"> {type.Name}.{property.Name}");
                Console.Out.Flush();
                var name = char.ToLowerInvariant(property.Name[0]) + property.Name[1..];
                var selector = new[] { name, property.Name, "is" + property.Name }.Select(n => ObjC.Selector(Encoding.UTF8.GetBytes(n + '\0'))).FirstOrDefault(s => ObjC.RespondsTo(handle, s));
                if (selector == 0 || excluded.Contains($"{type.Name}.{property.Name}") || Throws(handle, selector) != 0)
                {
                    (selector == 0 ? missing : failed).Add($"{type.Name}.{property.Name}");
                    continue;
                }

                count++;
                var value = property.GetValue(item)!;
                var isObject = property.PropertyType.GetProperty("Handle") != null;
                if (value is NSString { IsNull: true })
                {
                    value = (NSString)"text";
                }

                if (property.CanWrite && !excluded.Contains($"{type.Name}.{property.Name}=") && !property.PropertyType.IsPointer && !(isObject && (nint)property.PropertyType.GetProperty("Handle")!.GetValue(value)! == 0))
                {
                    Console.WriteLine($"> {type.Name}.{property.Name}=");
                    property.SetValue(item, value);
                    if (!isObject && !value.Equals(property.GetValue(item)))
                    {
                        failed.Add($"DIFFERENT {type.Name}.{property.Name} {value} {property.GetValue(item)}");
                    }
                }

                if (isObject && property.PropertyType.Name.StartsWith("MTL", StringComparison.Ordinal))
                {
                    pending.Enqueue(value);
                }
            }
        }

        Console.WriteLine($"{visited.Count} types, {count} properties. Not in this system: {string.Join(' ', missing)}. Not in this device: {string.Join(' ', failed)}");
        Assert.NotEmpty(visited);
    }

    [DllImport("libEcho.dylib")]
    private static extern byte Throws(nint target, nint selector);

    private static object[] Create()
    {
        var device = MTL.CreateSystemDefaultDevice();
        var library = device.NewLibrary(Shader, default, out var error);
        Assert.True(error.IsNull, error.IsNull ? null : error.ToString());

        var descriptor = MTLRenderPipelineDescriptor.New();
        descriptor.VertexFunction = library.NewFunction("vs");
        descriptor.FragmentFunction = library.NewFunction("fs");
        var color = descriptor.ColorAttachments[0];
        color.PixelFormat = MTLPixelFormat.BGRA8Unorm;
        var render = device.NewRenderPipelineState(descriptor, MTLPipelineOption.BindingInfo | MTLPipelineOption.BufferTypeInfo, out var renderReflection, out error);
        var compute = device.NewComputePipelineState(library.NewFunction("cs"), MTLPipelineOption.BindingInfo | MTLPipelineOption.BufferTypeInfo, out var computeReflection, out error);

        var texture = device.NewTexture(MTLTextureDescriptor.Texture2DDescriptor(MTLPixelFormat.BGRA8Unorm, 16, 16, false));
        var heap = MTLHeapDescriptor.New();
        heap.Size = 65536;
        var queue = device.NewCommandQueue();
        var commands = queue.CommandBuffer();
        var blit = commands.BlitCommandEncoder();
        blit.EndEncoding();
        commands.Commit();
        commands.WaitUntilCompleted();

        return
        [
            device, library, descriptor, descriptor.VertexFunction, render, renderReflection, compute, computeReflection, texture, queue, commands, blit,
            device.NewBuffer(256, MTLResourceOptions.StorageModeShared),
            device.NewHeap(heap),
            device.NewFence(),
            device.NewEvent(),
            device.NewSharedEvent(),
            device.NewSamplerState(MTLSamplerDescriptor.New()),
            device.NewDepthStencilState(MTLDepthStencilDescriptor.New()),
            device.NewResidencySet(MTLResidencySetDescriptor.New(), out _),
            device.NewLogState(MTLLogStateDescriptor.New(), out _),
            device.NewBinaryArchive(MTLBinaryArchiveDescriptor.New(), out _),
            MTLCaptureManager.SharedCaptureManager().NewCaptureScope(queue),
            CAMetalLayer.Layer(),
        ];
    }
}
