using System.Runtime.InteropServices;

namespace MetalBench;

/// <summary>
/// The Metal objects every variant draws with. The layout matches the struct of bench.cpp.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct Scene
{
    public nint Device;
    public nint Queue;
    public nint Pass;
    public nint Indices;
    public nint Sampler;
    public nint Pipeline0;
    public nint Pipeline1;
    public nint Buffer0;
    public nint Buffer1;
    public nint Texture0;
    public nint Texture1;

    private const string Shader = """
        #include <metal_stdlib>
        using namespace metal;
        struct Varyings { float4 position [[position]]; float2 uv; };
        vertex Varyings vs(uint id [[vertex_id]], const device float4* positions [[buffer(0)]], constant float4& offset [[buffer(1)]])
        {
            Varyings result;
            result.position = float4(positions[id].xy + offset.xy, 0, 1);
            result.uv = positions[id].zw;
            return result;
        }
        fragment float4 fs0(Varyings in [[stage_in]], constant float4& color [[buffer(0)]], texture2d<float> t [[texture(0)]], sampler s [[sampler(0)]])
        {
            return t.sample(s, in.uv) + color;
        }
        fragment float4 fs1(Varyings in [[stage_in]], constant float4& color [[buffer(0)]], texture2d<float> t [[texture(0)]], sampler s [[sampler(0)]])
        {
            return t.sample(s, in.uv) * color;
        }
        """;

    /// <summary>
    /// Creates the device and the objects. They live until the process ends.
    /// </summary>
    public static Scene Create()
    {
        nint metal = NativeLibrary.Load("/System/Library/Frameworks/Metal.framework/Metal");
        Scene scene = default;
        scene.Device = ((delegate* unmanaged<nint>)NativeLibrary.GetExport(metal, "MTLCreateSystemDefaultDevice"))();
        if (scene.Device == 0)
        {
            throw new InvalidOperationException("Metal has no device here.");
        }

        scene.Queue = ObjC.Send(scene.Device, "newCommandQueue"u8);

        nint error = 0;
        nint library = ((delegate* unmanaged<nint, nint, nint, nint, nint*, nint>)ObjC.MsgSend)(
            scene.Device, ObjC.Selector("newLibraryWithSource:options:error:"u8), ObjC.String(Shader), 0, &error);
        if (library == 0)
        {
            throw new InvalidOperationException(ObjC.ReadString(ObjC.Send(error, "localizedDescription"u8)));
        }

        scene.Pipeline0 = CreatePipeline(scene.Device, library, "fs0");
        scene.Pipeline1 = CreatePipeline(scene.Device, library, "fs1");
        scene.Buffer0 = CreateBuffer(scene.Device);
        scene.Buffer1 = CreateBuffer(scene.Device);
        scene.Indices = CreateBuffer(scene.Device);

        nint contents = ObjC.Send(scene.Buffer0, "contents"u8);
        float[] positions = [-0.5f, -0.5f, 0, 0, 0.5f, -0.5f, 1, 0, 0, 0.5f, 0, 1];
        Marshal.Copy(positions, 0, contents, positions.Length);
        Marshal.Copy(new short[] { 0, 1, 2 }, 0, ObjC.Send(scene.Indices, "contents"u8), 3);

        scene.Texture0 = CreateTexture(scene.Device);
        scene.Texture1 = CreateTexture(scene.Device);

        nint samplerDescriptor = ObjC.Send(ObjC.Class("MTLSamplerDescriptor"u8), "new"u8);
        scene.Sampler = ObjC.Send(scene.Device, "newSamplerStateWithDescriptor:"u8, samplerDescriptor);

        scene.Pass = ObjC.Send(ObjC.Class("MTLRenderPassDescriptor"u8), "new"u8);
        nint attachment = ObjC.Send(ObjC.Send(scene.Pass, "colorAttachments"u8), "objectAtIndexedSubscript:"u8, 0);
        ObjC.Send(attachment, "setTexture:"u8, CreateTexture(scene.Device));
        ObjC.Send(attachment, "setLoadAction:"u8, 2);
        ObjC.Send(attachment, "setStoreAction:"u8, 1);

        return scene;
    }

    private static nint CreatePipeline(nint device, nint library, string fragment)
    {
        nint descriptor = ObjC.Send(ObjC.Class("MTLRenderPipelineDescriptor"u8), "new"u8);
        ObjC.Send(descriptor, "setVertexFunction:"u8, ObjC.Send(library, "newFunctionWithName:"u8, ObjC.String("vs")));
        ObjC.Send(descriptor, "setFragmentFunction:"u8, ObjC.Send(library, "newFunctionWithName:"u8, ObjC.String(fragment)));
        nint attachment = ObjC.Send(ObjC.Send(descriptor, "colorAttachments"u8), "objectAtIndexedSubscript:"u8, 0);
        ObjC.Send(attachment, "setPixelFormat:"u8, 70);

        nint error = 0;
        nint pipeline = ((delegate* unmanaged<nint, nint, nint, nint*, nint>)ObjC.MsgSend)(
            device, ObjC.Selector("newRenderPipelineStateWithDescriptor:error:"u8), descriptor, &error);
        if (pipeline == 0)
        {
            throw new InvalidOperationException(ObjC.ReadString(ObjC.Send(error, "localizedDescription"u8)));
        }

        return pipeline;
    }

    private static nint CreateBuffer(nint device) =>
        ((delegate* unmanaged<nint, nint, nuint, nuint, nint>)ObjC.MsgSend)(device, ObjC.Selector("newBufferWithLength:options:"u8), 1024 * 256, 0);

    private static nint CreateTexture(nint device)
    {
        nint descriptor = ((delegate* unmanaged<nint, nint, nuint, nuint, nuint, byte, nint>)ObjC.MsgSend)(
            ObjC.Class("MTLTextureDescriptor"u8), ObjC.Selector("texture2DDescriptorWithPixelFormat:width:height:mipmapped:"u8), 70, 64, 64, 0);
        ObjC.Send(descriptor, "setUsage:"u8, 5);

        return ObjC.Send(device, "newTextureWithDescriptor:"u8, descriptor);
    }
}
