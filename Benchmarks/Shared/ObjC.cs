using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: DisableRuntimeMarshalling]

namespace MetalBench;

/// <summary>
/// The Objective-C runtime entry points every variant shares.
/// </summary>
public static unsafe class ObjC
{
    public const string Library = "/usr/lib/libobjc.dylib";

    public static readonly nint MsgSend = NativeLibrary.GetExport(NativeLibrary.Load(Library), "objc_msgSend");

    /// <summary>
    /// Registers a selector. The name must be a null-terminated UTF-8 literal.
    /// </summary>
    public static nint Selector(ReadOnlySpan<byte> name)
    {
        fixed (byte* pointer = name)
        {
            return sel_registerName(pointer);
        }
    }

    /// <summary>
    /// Creates an autoreleased NSString.
    /// </summary>
    public static nint String(string text)
    {
        nint utf8 = Marshal.StringToCoTaskMemUTF8(text);
        nint result = ((delegate* unmanaged<nint, nint, nint, nint>)MsgSend)(Class("NSString"u8), Selector("stringWithUTF8String:"u8), utf8);
        Marshal.FreeCoTaskMem(utf8);

        return result;
    }

    /// <summary>
    /// Reads an NSString.
    /// </summary>
    public static string ReadString(nint text) =>
        Marshal.PtrToStringUTF8(((delegate* unmanaged<nint, nint, nint>)MsgSend)(text, Selector("UTF8String"u8))) ?? string.Empty;

    /// <summary>
    /// Sends a message without arguments that returns an object.
    /// </summary>
    public static nint Send(nint self, ReadOnlySpan<byte> selector) =>
        ((delegate* unmanaged<nint, nint, nint>)MsgSend)(self, Selector(selector));

    /// <summary>
    /// Sends a message with one pointer-sized argument that returns an object.
    /// </summary>
    public static nint Send(nint self, ReadOnlySpan<byte> selector, nint argument) =>
        ((delegate* unmanaged<nint, nint, nint, nint>)MsgSend)(self, Selector(selector), argument);

    /// <summary>
    /// Finds a class. The name must be a null-terminated UTF-8 literal.
    /// </summary>
    public static nint Class(ReadOnlySpan<byte> name)
    {
        fixed (byte* pointer = name)
        {
            return objc_getClass(pointer);
        }
    }

    [DllImport(Library)]
    public static extern nint objc_autoreleasePoolPush();

    [DllImport(Library)]
    public static extern void objc_autoreleasePoolPop(nint pool);

    [DllImport(Library)]
    private static extern nint sel_registerName(byte* name);

    [DllImport(Library)]
    private static extern nint objc_getClass(byte* name);
}
