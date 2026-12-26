namespace MetalExamples;

using Evergine.Bindings.Metal;

/// <summary>
/// Squares the numbers of a buffer in the GPU.
/// </summary>
public static unsafe class Compute
{
    private const int GroupSize = 64;

    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        kernel void square(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]])
        {
            values[id] *= values[id];
        }
        """;

    /// <param name="numbers">Their count must be a multiple of 64.</param>
    public static float[] Square(MTLDevice device, ReadOnlySpan<float> numbers)
    {
        var library = device.NewLibrary(Shader, default, out var error);
        Examples.Check(library.IsNull, error);
        var function = library.NewFunction("square");
        var pipeline = device.NewComputePipelineState(function, out error);
        Examples.Check(pipeline.IsNull, error);

        var buffer = device.NewBuffer((nuint)numbers.Length * sizeof(float), MTLResourceOptions.StorageModeShared);
        numbers.CopyTo(new Span<float>(buffer.Contents(), numbers.Length));

        var queue = device.NewCommandQueue();
        var commands = queue.CommandBuffer();
        var encoder = commands.ComputeCommandEncoder();
        encoder.SetComputePipelineState(pipeline);
        encoder.SetBuffer(buffer, 0, 0);
        encoder.DispatchThreadgroups(
            new MTLSize { Width = (nuint)numbers.Length / GroupSize, Height = 1, Depth = 1 },
            new MTLSize { Width = GroupSize, Height = 1, Depth = 1 });
        encoder.EndEncoding();
        commands.Commit();
        commands.WaitUntilCompleted();
        Examples.Check(commands.Status != MTLCommandBufferStatus.Completed, commands.Error);

        var result = new Span<float>(buffer.Contents(), numbers.Length).ToArray();
        queue.Release();
        buffer.Release();
        pipeline.Release();
        function.Release();
        library.Release();

        return result;
    }
}
