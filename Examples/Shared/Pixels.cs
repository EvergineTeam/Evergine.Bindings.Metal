namespace MetalExamples;

using Evergine.Bindings.Metal;

/// <summary>
/// What the examples do with the pixels of a square RGBA8 texture.
/// </summary>
public static unsafe class Pixels
{
    public static uint[] Read(MTLTexture texture, int size)
    {
        var pixels = new uint[size * size];
        fixed (uint* pointer = pixels)
        {
            texture.GetBytes(pointer, (nuint)size * 4, new MTLRegion { Size = new MTLSize { Width = (nuint)size, Height = (nuint)size, Depth = 1 } }, 0);
        }

        return pixels;
    }

    /// <summary>
    /// Counts the pixels of the triangle that are not what they should be. Their color is calculated here from the
    /// vertices, with a tolerance of two levels, and the ones whose center is on an edge are not looked at.
    /// </summary>
    public static int CountWrong(uint[] pixels, int size)
    {
        var v = Triangle.Vertices;
        var area = ((v[5] - v[0]) * (v[11] - v[1])) - ((v[10] - v[0]) * (v[6] - v[1]));
        var wrong = 0;
        for (var i = 0; i < pixels.Length; i++)
        {
            var x = (((i % size) + 0.5f) / size * 2) - 1;
            var y = 1 - (((i / size) + 0.5f) / size * 2);
            var b = (((x - v[0]) * (v[11] - v[1])) - ((v[10] - v[0]) * (y - v[1]))) / area;
            var c = (((v[5] - v[0]) * (y - v[1])) - ((x - v[0]) * (v[6] - v[1]))) / area;
            var a = 1 - b - c;
            var edge = Math.Min(a, Math.Min(b, c));
            if (Math.Abs(edge) > 0.0001f)
            {
                var expected = edge < 0 ? (0.2f, 0.2f, 0.2f) : (a, b, c);
                var difference = Math.Max(
                    Math.Abs((expected.Item1 * 255) - (pixels[i] & 255)),
                    Math.Max(Math.Abs((expected.Item2 * 255) - ((pixels[i] >> 8) & 255)), Math.Abs((expected.Item3 * 255) - ((pixels[i] >> 16) & 255))));
                wrong += difference > 2 || pixels[i] >> 24 != 255 ? 1 : 0;
            }
        }

        return wrong;
    }

    /// <summary>
    /// Writes a BMP file.
    /// </summary>
    public static void Save(uint[] pixels, int size, string path)
    {
        using var writer = new BinaryWriter(File.Create(path));
        writer.Write("BM"u8);
        writer.Write(54 + (pixels.Length * 4));
        writer.Write(0);
        writer.Write(54);
        writer.Write(40);
        writer.Write(size);
        writer.Write(-size);
        writer.Write((short)1);
        writer.Write((short)32);
        writer.Write(new byte[24]);
        foreach (var pixel in pixels)
        {
            writer.Write((pixel & 0xFF00FF00) | ((pixel & 255) << 16) | ((pixel >> 16) & 255));
        }
    }
}
