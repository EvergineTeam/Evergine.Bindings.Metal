using System;

namespace Evergine.Bindings.Metal;

/// <summary>
/// An Objective-C block.
/// </summary>
public readonly unsafe partial struct ObjCBlock(nint handle) : IEquatable<ObjCBlock>
{
    public nint Handle { get; } = handle;

    public bool IsNull => Handle == 0;

    public static bool operator ==(ObjCBlock left, ObjCBlock right) => left.Handle == right.Handle;

    public static bool operator !=(ObjCBlock left, ObjCBlock right) => left.Handle != right.Handle;

    public bool Equals(ObjCBlock other) => Handle == other.Handle;

    public override bool Equals(object obj) => obj is ObjCBlock other && Equals(other);

    public override int GetHashCode() => Handle.GetHashCode();

    public override string ToString() => $"ObjCBlock 0x{Handle:X}";
}

