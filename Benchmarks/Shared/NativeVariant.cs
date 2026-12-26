using System.Runtime.InteropServices;

namespace MetalBench;

/// <summary>
/// Variant F: the loops of bench.cpp, the reference.
/// </summary>
public sealed unsafe class NativeVariant : Variant
{
#if IOS
    private const string Library = "__Internal";
#else
    private const string Library = "metalbench";
#endif

    private readonly Scene scene;
    private nint target;

    public NativeVariant(Scene scene)
        : base("F", "C++ with metal-cpp")
    {
        this.scene = scene;
        foreach (Call call in Call.All)
        {
            nint name = Marshal.StringToCoTaskMemUTF8(call.Name);
            var loop = (delegate* unmanaged<Scene*, nint, int, void>)native_find(name);
            Marshal.FreeCoTaskMem(name);
            if (loop is null)
            {
                throw new InvalidOperationException($"bench.cpp does not have {call.Name}.");
            }

            this.Loops[call.Name] = n =>
            {
                fixed (Scene* pointer = &this.scene)
                {
                    loop(pointer, this.target, n);
                }
            };
        }
    }

    public override void Attach(Scope scope, nint target) => this.target = target;

    public override void Detach()
    {
    }

    public override nint Frame(int draws)
    {
        fixed (Scene* pointer = &this.scene)
        {
            return native_frame(pointer, draws);
        }
    }

    public override void ReleaseFrame()
    {
    }

    [DllImport(Library)]
    private static extern nint native_find(nint name);

    [DllImport(Library)]
    private static extern nint native_frame(Scene* scene, int draws);
}
