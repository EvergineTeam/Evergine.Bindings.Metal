namespace Evergine.Bindings.Metal;

/// <summary>
/// Releases, when it is disposed, the objects that this thread autoreleased since it was pushed.
/// Those are the ones that come from methods that are not called New, Alloc, Copy or Init, and the
/// strings converted from .NET. A frame needs one: <c>using var pool = AutoreleasePool.Push();</c>
/// </summary>
public readonly ref struct AutoreleasePool
{
    private readonly nint token;

    private AutoreleasePool(nint token)
    {
        this.token = token;
    }

    public static AutoreleasePool Push() => new(ObjC.objc_autoreleasePoolPush());

    public void Dispose() => ObjC.objc_autoreleasePoolPop(this.token);
}
