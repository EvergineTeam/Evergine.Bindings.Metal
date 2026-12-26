using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Evergine.Bindings.Metal;

/// <summary>
/// An Objective-C block: a function that Metal calls when something happens, in a thread of its own.
/// Whoever creates it releases it, and Metal keeps its own reference for as long as it needs it, so
/// one block can be given many times.
/// </summary>
public readonly unsafe struct ObjCBlock(nint handle) : IEquatable<ObjCBlock>
{
    private const string Library = "/usr/lib/libSystem.dylib";
    private const int HasCopyDispose = 1 << 25;

    private static readonly nint stackBlock = NativeLibrary.GetExport(NativeLibrary.Load(Library), "_NSConcreteStackBlock");
    private static readonly Descriptor* descriptor = CreateDescriptor();

    public nint Handle { get; } = handle;

    public bool IsNull => Handle == 0;

    public static bool operator ==(ObjCBlock left, ObjCBlock right) => left.Handle == right.Handle;

    public static bool operator !=(ObjCBlock left, ObjCBlock right) => left.Handle != right.Handle;

    public static ObjCBlock New(Action action) => New(action, (_, _, _, _) => action());

    public static ObjCBlock New<T>(Action<T> action)
        where T : unmanaged => New(action, (a, _, _, _) => action(Unsafe.As<nint, T>(ref a)));

    public static ObjCBlock New<T1, T2>(Action<T1, T2> action)
        where T1 : unmanaged
        where T2 : unmanaged => New(action, (a, b, _, _) => action(Unsafe.As<nint, T1>(ref a), Unsafe.As<nint, T2>(ref b)));

    public static ObjCBlock New<T1, T2, T3>(Action<T1, T2, T3> action)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged => New(action, (a, b, c, _) => action(Unsafe.As<nint, T1>(ref a), Unsafe.As<nint, T2>(ref b), Unsafe.As<nint, T3>(ref c)));

    public static ObjCBlock New<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged => New(action, (a, b, c, d) => action(Unsafe.As<nint, T1>(ref a), Unsafe.As<nint, T2>(ref b), Unsafe.As<nint, T3>(ref c), Unsafe.As<nint, T4>(ref d)));

    public void Release() => ObjC.Release(Handle);

    /// <summary>
    /// Runs the managed function of a block that was created here.
    /// </summary>
    internal void Invoke(nint a, nint b) =>
        ((Action<nint, nint, nint, nint>)GCHandle.FromIntPtr(((Literal*)Handle)->Function).Target)(a, b, 0, 0);

    public bool Equals(ObjCBlock other) => Handle == other.Handle;

    public override bool Equals(object obj) => obj is ObjCBlock other && Equals(other);

    public override int GetHashCode() => Handle.GetHashCode();

    public override string ToString() => $"ObjCBlock 0x{Handle:X}";

    /// <summary>
    /// Writes a block in the stack, as a compiler does, and lets the system copy it to the heap. The
    /// copy owns the handle to the managed function.
    /// </summary>
    private static ObjCBlock New(Delegate action, Action<nint, nint, nint, nint> invoke)
    {
        ArgumentNullException.ThrowIfNull(action);
        var literal = new Literal
        {
            Isa = stackBlock,
            Flags = HasCopyDispose,
            Invoke = &Invoke,
            Descriptor = descriptor,
            Function = GCHandle.ToIntPtr(GCHandle.Alloc(invoke)),
        };

        return new(_Block_copy(&literal));
    }

    private static Descriptor* CreateDescriptor()
    {
        var result = (Descriptor*)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(ObjCBlock), sizeof(Descriptor));
        *result = new Descriptor { Reserved = 0, Size = (nuint)sizeof(Literal), Copy = &Copy, Dispose = &Dispose };
        return result;
    }

    /// <summary>
    /// Runs a block of up to four parameters. They all travel in integer registers, so the ones that
    /// a block does not have are there with any value, and are ignored.
    /// </summary>
    [UnmanagedCallersOnly]
    private static void Invoke(Literal* block, nint a, nint b, nint c, nint d) =>
        ((Action<nint, nint, nint, nint>)GCHandle.FromIntPtr(block->Function).Target)(a, b, c, d);

    [UnmanagedCallersOnly]
    private static void Copy(Literal* target, Literal* source)
    {
    }

    [UnmanagedCallersOnly]
    private static void Dispose(Literal* block) => GCHandle.FromIntPtr(block->Function).Free();

    [DllImport(Library)]
    private static extern nint _Block_copy(Literal* block);

    private struct Literal
    {
        public nint Isa;
        public int Flags;
        public int Reserved;
        public delegate* unmanaged<Literal*, nint, nint, nint, nint, void> Invoke;
        public Descriptor* Descriptor;
        public nint Function;
    }

    private struct Descriptor
    {
        public nuint Reserved;
        public nuint Size;
        public delegate* unmanaged<Literal*, Literal*, void> Copy;
        public delegate* unmanaged<Literal*, void> Dispose;
    }
}
