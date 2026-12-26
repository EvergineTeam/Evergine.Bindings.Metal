using System;

namespace Evergine.Bindings.Metal;

/// <summary>
/// Any Objective-C object. Every handle converts to it, and back with a cast that is not checked.
/// </summary>
public readonly unsafe partial struct NSObject(nint handle) : IEquatable<NSObject>
{
    public nint Handle { get; } = handle;

    public bool IsNull => Handle == 0;

    public static bool operator ==(NSObject left, NSObject right) => left.Handle == right.Handle;

    public static bool operator !=(NSObject left, NSObject right) => left.Handle != right.Handle;

    public bool Equals(NSObject other) => Handle == other.Handle;

    public override bool Equals(object obj) => obj is NSObject other && Equals(other);

    public override int GetHashCode() => Handle.GetHashCode();

    public override string ToString() => $"NSObject 0x{Handle:X}";

    public nuint Hash => ((delegate* unmanaged<nint, nint, nuint>)ObjC.MsgSend)(Handle, Sel.hash);

    public NSString Description => new(((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(Handle, Sel.description));

    public NSString DebugDescription => new(((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(Handle, Sel.debugDescription));

    public nuint RetainCount => ((delegate* unmanaged<nint, nint, nuint>)ObjC.MsgSend)(Handle, Sel.retainCount);

    public NSObject Retain() => new(ObjC.Retain(Handle));

    public void Release() => ObjC.Release(Handle);

    public NSObject Autorelease() => new(ObjC.Autorelease(Handle));

    public bool IsEqual(NSObject other) => ((delegate* unmanaged<nint, nint, nint, byte>)ObjC.MsgSend)(Handle, Sel.isEqual_, other.Handle) != 0;

    internal static class Sel
    {
        public static readonly nint debugDescription = ObjC.Selector("debugDescription"u8);
        public static readonly nint description = ObjC.Selector("description"u8);
        public static readonly nint hash = ObjC.Selector("hash"u8);
        public static readonly nint isEqual_ = ObjC.Selector("isEqual:"u8);
        public static readonly nint retainCount = ObjC.Selector("retainCount"u8);
    }
}
