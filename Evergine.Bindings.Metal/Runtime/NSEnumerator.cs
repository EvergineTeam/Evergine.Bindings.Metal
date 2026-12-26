using System;

namespace Evergine.Bindings.Metal;

/// <summary>
/// Goes through a collection. It is a template in metal-cpp, so it is not generated.
/// </summary>
public readonly unsafe partial struct NSEnumerator(nint handle) : IEquatable<NSEnumerator>
{
    public nint Handle { get; } = handle;

    public bool IsNull => Handle == 0;

    public static bool operator ==(NSEnumerator left, NSEnumerator right) => left.Handle == right.Handle;

    public static bool operator !=(NSEnumerator left, NSEnumerator right) => left.Handle != right.Handle;

    public bool Equals(NSEnumerator other) => Handle == other.Handle;

    public override bool Equals(object obj) => obj is NSEnumerator other && Equals(other);

    public override int GetHashCode() => Handle.GetHashCode();

    public override string ToString() => $"NSEnumerator 0x{Handle:X}";

    public NSArray AllObjects => new(((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(Handle, Sel.allObjects));

    public static implicit operator NSObject(NSEnumerator value) => new(value.Handle);

    /// <summary>
    /// The next object, or a null one at the end.
    /// </summary>
    public NSObject NextObject() => new(((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(Handle, Sel.nextObject));

    internal static class Sel
    {
        public static readonly nint allObjects = ObjC.Selector("allObjects"u8);
        public static readonly nint nextObject = ObjC.Selector("nextObject"u8);
    }
}
