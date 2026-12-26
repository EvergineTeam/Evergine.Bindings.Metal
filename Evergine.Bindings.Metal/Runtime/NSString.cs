namespace Evergine.Bindings.Metal;

/// <summary>
/// The conversions with the strings of .NET, which copy the text.
/// </summary>
public readonly unsafe partial struct NSString
{
    private static readonly nint getCharacters_range_ = ObjC.Selector("getCharacters:range:"u8);
    private static readonly nint stringWithCharacters_length_ = ObjC.Selector("stringWithCharacters:length:"u8);

    /// <summary>
    /// Creates an autoreleased string. A null one stays null.
    /// </summary>
    public static implicit operator NSString(string value)
    {
        if (value == null)
        {
            return default;
        }

        fixed (char* characters = value)
        {
            return new(((delegate* unmanaged<nint, nint, char*, nuint, nint>)ObjC.MsgSend)(Sel.Class, stringWithCharacters_length_, characters, (nuint)value.Length));
        }
    }

    public override string ToString() => string.Create((int)Length, Handle, static (span, handle) =>
    {
        fixed (char* characters = span)
        {
            ((delegate* unmanaged<nint, nint, char*, NSRange, void>)ObjC.MsgSend)(handle, getCharacters_range_, characters, new NSRange { Length = (nuint)span.Length });
        }
    });
}
