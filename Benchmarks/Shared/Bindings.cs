using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MetalBench;

/// <summary>
/// The layout of MTLViewport.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct Viewport
{
    public double OriginX;
    public double OriginY;
    public double Width;
    public double Height;
    public double ZNear;
    public double ZFar;

    public Viewport(double width, double height)
    {
        this.OriginX = 0;
        this.OriginY = 0;
        this.Width = width;
        this.Height = height;
        this.ZNear = 0;
        this.ZFar = 1;
    }
}

/// <summary>
/// Selectors registered once, as the generated binding would do.
/// </summary>
public static class Selectors
{
    public static readonly nint Length = ObjC.Selector("length"u8);
    public static readonly nint CommandBuffer = ObjC.Selector("commandBuffer"u8);
    public static readonly nint RenderCommandEncoder = ObjC.Selector("renderCommandEncoderWithDescriptor:"u8);
    public static readonly nint EndEncoding = ObjC.Selector("endEncoding"u8);
    public static readonly nint Commit = ObjC.Selector("commit"u8);
    public static readonly nint SetRenderPipelineState = ObjC.Selector("setRenderPipelineState:"u8);
    public static readonly nint SetVertexBuffer = ObjC.Selector("setVertexBuffer:offset:atIndex:"u8);
    public static readonly nint SetFragmentBuffer = ObjC.Selector("setFragmentBuffer:offset:atIndex:"u8);
    public static readonly nint SetFragmentTexture = ObjC.Selector("setFragmentTexture:atIndex:"u8);
    public static readonly nint SetFragmentSamplerState = ObjC.Selector("setFragmentSamplerState:atIndex:"u8);
    public static readonly nint SetViewport = ObjC.Selector("setViewport:"u8);
    public static readonly nint DrawIndexedPrimitives = ObjC.Selector("drawIndexedPrimitives:indexCount:indexType:indexBuffer:indexBufferOffset:"u8);
}

/// <summary>
/// The same messages through DllImport.
/// </summary>
public static class Imports
{
    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern nuint SendNUInt(nint self, nint selector);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern nint SendPointer(nint self, nint selector);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern nint SendPointer(nint self, nint selector, nint a);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern void Send(nint self, nint selector);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern void Send(nint self, nint selector, nint a);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern void Send(nint self, nint selector, nint a, nuint b);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern void Send(nint self, nint selector, nint a, nuint b, nuint c);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern void Send(nint self, nint selector, Viewport a);

    [DllImport(ObjC.Library, EntryPoint = "objc_msgSend")]
    public static extern void Send(nint self, nint selector, nuint a, nuint b, nuint c, nint d, nuint e);
}

/// <summary>
/// The native library of Benchmarks/Native.
/// </summary>
public static unsafe class Native
{
#if IOS
    private const string Library = "__Internal";
#else
    private const string Library = "metalbench";
#endif

    [DllImport(Library)]
    public static extern ulong native_length(Scene* scene, int n);

    [DllImport(Library)]
    public static extern void native_set_vertex_buffer(Scene* scene, nint encoder, int n);

    [DllImport(Library)]
    public static extern void native_set_fragment_texture(Scene* scene, nint encoder, int n);

    [DllImport(Library)]
    public static extern void native_set_viewport(Scene* scene, nint encoder, int n);

    [DllImport(Library)]
    public static extern void native_draw_indexed(Scene* scene, nint encoder, int n);

    [DllImport(Library)]
    public static extern nint native_frame(Scene* scene, int draws);

    [DllImport(Library)]
    public static extern nuint wrap_length(nint buffer);

    [DllImport(Library)]
    public static extern nint wrap_command_buffer(nint queue);

    [DllImport(Library)]
    public static extern nint wrap_render_encoder(nint commandBuffer, nint pass);

    [DllImport(Library)]
    public static extern void wrap_end_encoding(nint encoder);

    [DllImport(Library)]
    public static extern void wrap_commit(nint commandBuffer);

    [DllImport(Library)]
    public static extern void wrap_set_pipeline(nint encoder, nint pipeline);

    [DllImport(Library)]
    public static extern void wrap_set_vertex_buffer(nint encoder, nint buffer, nuint offset, nuint index);

    [DllImport(Library)]
    public static extern void wrap_set_fragment_buffer(nint encoder, nint buffer, nuint offset, nuint index);

    [DllImport(Library)]
    public static extern void wrap_set_fragment_texture(nint encoder, nint texture, nuint index);

    [DllImport(Library)]
    public static extern void wrap_set_fragment_sampler(nint encoder, nint sampler, nuint index);

    [DllImport(Library)]
    public static extern void wrap_set_viewport(nint encoder, Viewport viewport);

    [DllImport(Library)]
    public static extern void wrap_draw_indexed(nint encoder, nuint count, nint indices, nuint offset);
}
