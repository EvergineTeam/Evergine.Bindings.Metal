namespace MetalExamples;

using Evergine.Bindings.Metal;

/// <summary>
/// Runs the examples and checks what they draw and calculate.
/// </summary>
public static class Examples
{
    private const int Size = 256;

    /// <param name="write">Receives a line per example.</param>
    /// <param name="folder">Where to leave the images, or null.</param>
    /// <returns>Whether everything is right. An example that the device cannot run is not an error.</returns>
    public static bool Run(Action<string> write, string? folder)
    {
        ObjC.ReportExceptions();
        using var pool = AutoreleasePool.Push();
        var device = MTL.CreateSystemDefaultDevice();
        var metal4 = device.SupportsFamily(MTLGPUFamily.Metal4);
        write($"{device.Name}, {Environment.OSVersion}, .NET {Environment.Version}");

        var right = true;
        foreach (var (name, render) in new (string, Func<MTLDevice, int, uint[]>?)[] { ("Triangle", Triangle.Render), ("Triangle4", metal4 ? Triangle4.Render : null) })
        {
            if (render == null)
            {
                write($"{name}: this device does not have Metal 4");
                continue;
            }

            var pixels = render(device, Size);
            var wrong = Pixels.CountWrong(pixels, Size);
            right &= wrong == 0;
            write($"{name}: {pixels.Length} pixels, {wrong} wrong");
            if (folder != null)
            {
                Pixels.Save(pixels, Size, Path.Combine(folder, $"{name}.bmp"));
            }
        }

        var numbers = Enumerable.Range(0, 1024).Select(i => (float)i).ToArray();
        var squares = Compute.Square(device, numbers);
        var errors = numbers.Where((n, i) => squares[i] != n * n).Count();
        write($"Compute: {numbers.Length} numbers, {errors} wrong");
        device.Release();

        return right && errors == 0;
    }

    public static void Check(bool failed, NSError error)
    {
        if (failed)
        {
            throw new InvalidOperationException(error.ToString());
        }
    }
}
