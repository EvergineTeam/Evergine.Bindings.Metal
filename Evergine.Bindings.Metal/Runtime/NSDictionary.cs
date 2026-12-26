namespace Evergine.Bindings.Metal;

/// <summary>
/// The members that are templates in metal-cpp, which are not generated.
/// </summary>
public readonly unsafe partial record struct NSDictionary
{
    private static readonly nint keyEnumerator = ObjC.Selector("keyEnumerator"u8);
    private static readonly nint objectForKey_ = ObjC.Selector("objectForKey:"u8);

    public NSEnumerator KeyEnumerator => new(((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(Handle, keyEnumerator));

    public NSObject this[NSObject key] => new(((delegate* unmanaged<nint, nint, nint, nint>)ObjC.MsgSend)(Handle, objectForKey_, key.Handle));
}
