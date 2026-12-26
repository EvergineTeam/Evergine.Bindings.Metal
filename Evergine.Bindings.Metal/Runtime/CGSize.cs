using System.Runtime.InteropServices;

namespace Evergine.Bindings.Metal;

[StructLayout(LayoutKind.Sequential)]
public struct CGSize(double width, double height)
{
    public double Width = width;
    public double Height = height;
}
