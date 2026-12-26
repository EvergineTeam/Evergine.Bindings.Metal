using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

[assembly: DisableRuntimeMarshalling]

namespace Evergine.Bindings.Metal;

/// <summary>
/// The Objective-C runtime.
/// </summary>
public static unsafe class ObjC
{
    internal const string MetalLibrary = "/System/Library/Frameworks/Metal.framework/Metal";

    private const string Library = "/usr/lib/libobjc.dylib";

    /// <summary>
    /// objc_msgSend. The binding calls it through a function pointer, because a DllImport of it
    /// goes through the trampoline that the Microsoft workloads install to catch exceptions.
    /// </summary>
    public static readonly nint MsgSend;

    /// <summary>
    /// The entry point for the methods that return a struct of more than 16 bytes, which only
    /// exists on x64.
    /// </summary>
    public static readonly nint MsgSendStret;

    private static readonly nint metal;
    private static readonly nint respondsToSelector;
    private static readonly nint methodSignatureForSelector;
    private static readonly nint copy;

    /// <summary>
    /// Loads the frameworks before anybody looks for their classes.
    /// </summary>
    static ObjC()
    {
        var library = NativeLibrary.Load(Library);
        MsgSend = NativeLibrary.GetExport(library, "objc_msgSend");
        MsgSendStret = NativeLibrary.TryGetExport(library, "objc_msgSend_stret", out var stret) ? stret : MsgSend;

        NativeLibrary.Load("/System/Library/Frameworks/Foundation.framework/Foundation");
        metal = NativeLibrary.Load(MetalLibrary);
        NativeLibrary.Load("/System/Library/Frameworks/QuartzCore.framework/QuartzCore");

        respondsToSelector = Selector("respondsToSelector:"u8);
        methodSignatureForSelector = Selector("methodSignatureForSelector:"u8);
        copy = Selector("copy"u8);
    }

    /// <summary>
    /// Registers a selector. The name must be a UTF-8 literal, which ends in zero.
    /// </summary>
    public static nint Selector(ReadOnlySpan<byte> name)
    {
        fixed (byte* pointer = name)
        {
            return sel_registerName(pointer);
        }
    }

    /// <summary>
    /// Finds a class, or zero when this version of the system does not have it. The name must be a
    /// UTF-8 literal, which ends in zero. MetalFX is only loaded when somebody asks for its classes.
    /// </summary>
    public static nint Class(ReadOnlySpan<byte> name)
    {
        if (name.StartsWith("MTLFX"u8))
        {
            NativeLibrary.TryLoad("/System/Library/Frameworks/MetalFX.framework/MetalFX", out _);
        }

        fixed (byte* pointer = name)
        {
            return objc_lookUpClass(pointer);
        }
    }

    /// <summary>
    /// Whether an object understands a selector, itself or by forwarding it, as the Metal debug
    /// layer does.
    /// </summary>
    public static bool RespondsTo(nint self, nint selector) =>
        ((delegate* unmanaged<nint, nint, nint, byte>)MsgSend)(self, respondsToSelector, selector) != 0
        || ((delegate* unmanaged<nint, nint, nint, nint>)MsgSend)(self, methodSignatureForSelector, selector) != 0;

    /// <summary>
    /// The value of a symbol of Metal or of Foundation, or zero when this version of the system does
    /// not have it. Metal has some of those of Foundation, and a search in it reaches the frameworks
    /// that it depends on.
    /// </summary>
    internal static T Constant<T>(string name)
        where T : unmanaged => NativeLibrary.TryGetExport(metal, name, out var address) ? *(T*)address : default;

    /// <summary>
    /// Makes an exception of Objective-C, such as a message that an object does not understand, end the
    /// process with its reason and the managed stack. The process ends anyway, because only native code
    /// can catch these exceptions, but by default nothing says which line of C# was to blame. The
    /// setters of the encoders, which skip the transition of the garbage collector, only have the
    /// reason. It replaces the handler of the application, if there is one, so it is meant for debugging.
    /// </summary>
    public static void ReportExceptions() => NSSetUncaughtExceptionHandler(&FailFast);

    public static nint Retain(nint self) => objc_retain(self);

    public static void Release(nint self) => objc_release(self);

    public static nint Autorelease(nint self) => objc_autorelease(self);

    public static nint Copy(nint self) => ((delegate* unmanaged<nint, nint, nint>)MsgSend)(self, copy);

    /// <summary>
    /// Reads a simd_float4x4. An arm64 processor returns it in four vector registers, and an x64
    /// one in memory.
    /// </summary>
    internal static Matrix4x4 GetMatrix(nint self, nint selector)
    {
        if (RuntimeInformation.ProcessArchitecture != Architecture.Arm64)
        {
            return ((delegate* unmanaged<nint, nint, Matrix4x4>)MsgSendStret)(self, selector);
        }

        var columns = ((delegate* unmanaged<nint, nint, Columns>)MsgSend)(self, selector);
        return *(Matrix4x4*)&columns;
    }

    /// <summary>
    /// Writes a simd_float4x4. Its columns are the rows of the .NET matrix, which multiplies
    /// vectors from the other side.
    /// </summary>
    internal static void SetMatrix(nint self, nint selector, Matrix4x4 value)
    {
        if (RuntimeInformation.ProcessArchitecture != Architecture.Arm64)
        {
            ((delegate* unmanaged<nint, nint, Matrix4x4, void>)MsgSend)(self, selector, value);
        }
        else
        {
            ((delegate* unmanaged<nint, nint, Columns, void>)MsgSend)(self, selector, *(Columns*)&value);
        }
    }

    [UnmanagedCallersOnly]
    private static void FailFast(nint exception)
    {
        var name = new NSString(((delegate* unmanaged<nint, nint, nint>)MsgSend)(exception, Selector("name"u8)));
        var reason = new NSString(((delegate* unmanaged<nint, nint, nint>)MsgSend)(exception, Selector("reason"u8)));
        Environment.FailFast($"{name}: {reason}");
    }

    [DllImport(Library)]
    internal static extern nint objc_autoreleasePoolPush();

    [DllImport(Library)]
    internal static extern void objc_autoreleasePoolPop(nint token);

    [DllImport("/System/Library/Frameworks/Foundation.framework/Foundation")]
    private static extern void NSSetUncaughtExceptionHandler(delegate* unmanaged<nint, void> handler);

    [DllImport(Library)]
    private static extern nint sel_registerName(byte* name);

    [DllImport(Library)]
    private static extern nint objc_lookUpClass(byte* name);

    [DllImport(Library)]
    private static extern nint objc_retain(nint self);

    [DllImport(Library)]
    private static extern void objc_release(nint self);

    [DllImport(Library)]
    private static extern nint objc_autorelease(nint self);

    private struct Columns
    {
        public Vector128<float> X;
        public Vector128<float> Y;
        public Vector128<float> Z;
        public Vector128<float> W;
    }
}
