using System.Runtime.InteropServices;

namespace Evergine.Bindings.Metal;

[StructLayout(LayoutKind.Sequential)]
public struct CAFrameRateRange(float minimum, float maximum, float preferred)
{
    public float Minimum = minimum;
    public float Maximum = maximum;
    public float Preferred = preferred;
}
