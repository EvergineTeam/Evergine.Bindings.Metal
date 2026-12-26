using System;
using System.Runtime.InteropServices;

namespace Evergine.Bindings.Metal;

public readonly unsafe partial struct CAMetalDisplayLinkDelegate
{
    private const string Library = "/usr/lib/libobjc.dylib";
    private const nint RetainAssociation = 0x301;

    private static readonly nint type = CreateClass();

    /// <summary>
    /// Creates the object that a CAMetalDisplayLink tells when it is time to draw, in the thread of its
    /// run loop. The link does not keep a reference to it: whoever creates it releases it, after
    /// invalidating the link.
    /// </summary>
    public static CAMetalDisplayLinkDelegate New(Action<CAMetalDisplayLink, CAMetalDisplayLinkUpdate> needsUpdate)
    {
        var block = ObjCBlock.New(needsUpdate);
        var result = ((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(type, ObjC.Selector("new"u8));
        objc_setAssociatedObject(result, type, block.Handle, RetainAssociation);
        block.Release();
        return new(result);
    }

    /// <summary>
    /// The class has one method. Its objects keep the function to call as a block, which goes away
    /// with them.
    /// </summary>
    private static nint CreateClass()
    {
        fixed (byte* name = "EvergineMetalDisplayLinkDelegate"u8, types = "v@:@@"u8)
        {
            var result = objc_allocateClassPair(ObjC.Class("NSObject"u8), name, 0);
            class_addMethod(result, ObjC.Selector("metalDisplayLink:needsUpdate:"u8), &NeedsUpdate, types);
            objc_registerClassPair(result);
            return result;
        }
    }

    [UnmanagedCallersOnly]
    private static void NeedsUpdate(nint self, nint selector, nint link, nint update) =>
        new ObjCBlock(objc_getAssociatedObject(self, type)).Invoke(link, update);

    [DllImport(Library)]
    private static extern nint objc_allocateClassPair(nint superclass, byte* name, nuint extraBytes);

    [DllImport(Library)]
    private static extern void objc_registerClassPair(nint type);

    [DllImport(Library)]
    private static extern byte class_addMethod(nint type, nint selector, delegate* unmanaged<nint, nint, nint, nint, void> function, byte* types);

    [DllImport(Library)]
    private static extern void objc_setAssociatedObject(nint self, nint key, nint value, nint policy);

    [DllImport(Library)]
    private static extern nint objc_getAssociatedObject(nint self, nint key);
}
