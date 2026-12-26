namespace Evergine.Bindings.Metal;

/// <summary>
/// The members that are templates in metal-cpp, which are not generated.
/// </summary>
public readonly unsafe partial record struct NSArray
{
    private static readonly nint objectAtIndex_ = ObjC.Selector("objectAtIndex:"u8);

    public NSObject this[nuint index] => new(((delegate* unmanaged<nint, nint, nuint, nint>)ObjC.MsgSend)(Handle, objectAtIndex_, index));
}
