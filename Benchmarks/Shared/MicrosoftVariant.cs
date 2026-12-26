#if MACOS || IOS
using Foundation;
using Metal;
using ObjCRuntime;

namespace MetalBench;

/// <summary>
/// Variant A: the Metal binding of .NET for iOS and macOS. It drains its own autorelease pool in CommandBuffer(), so
/// the wrapper holds the only reference and must outlive the wait for the GPU.
/// </summary>
public sealed unsafe class MicrosoftVariant : Variant
{
    private readonly IMTLDevice device;
    private readonly IMTLCommandQueue queue;
    private readonly MTLRenderPassDescriptor pass;
    private readonly IMTLRenderPipelineState pipeline0;
    private readonly IMTLRenderPipelineState pipeline1;
    private readonly IMTLBuffer buffer0;
    private readonly IMTLBuffer buffer1;
    private readonly IMTLBuffer[] buffers;
    private readonly IMTLBuffer indices;
    private readonly IMTLTexture texture0;
    private readonly IMTLTexture texture1;
    private readonly IMTLSamplerState sampler;
    private readonly IMTLComputePipelineState compute0;
    private readonly IMTLComputePipelineState compute1;
    private readonly MTLTextureDescriptor textureDescriptor;
    private readonly NSUrl missing;
    private readonly IMTL4ArgumentTable? arguments;
    private IMTLCommandBuffer? commandBuffer;
    private IMTLRenderCommandEncoder? render;
    private IMTLComputeCommandEncoder? compute;
    private IMTLBlitCommandEncoder? blit;
    private IMTL4RenderCommandEncoder? render4;

    public nuint Sum { get; private set; }

    public MicrosoftVariant(Scene scene)
        : base("A", "Microsoft binding")
    {
        this.device = Runtime.GetINativeObject<IMTLDevice>(scene.Device.Handle, false)!;
        this.queue = Runtime.GetINativeObject<IMTLCommandQueue>(scene.Queue.Handle, false)!;
        this.pass = Runtime.GetNSObject<MTLRenderPassDescriptor>(scene.Pass.Handle)!;
        this.pipeline0 = Runtime.GetINativeObject<IMTLRenderPipelineState>(scene.Pipeline0.Handle, false)!;
        this.pipeline1 = Runtime.GetINativeObject<IMTLRenderPipelineState>(scene.Pipeline1.Handle, false)!;
        this.buffer0 = Runtime.GetINativeObject<IMTLBuffer>(scene.Buffer0.Handle, false)!;
        this.buffer1 = Runtime.GetINativeObject<IMTLBuffer>(scene.Buffer1.Handle, false)!;
        this.buffers = [this.buffer0, this.buffer1];
        this.indices = Runtime.GetINativeObject<IMTLBuffer>(scene.Indices.Handle, false)!;
        this.texture0 = Runtime.GetINativeObject<IMTLTexture>(scene.Texture0.Handle, false)!;
        this.texture1 = Runtime.GetINativeObject<IMTLTexture>(scene.Texture1.Handle, false)!;
        this.sampler = Runtime.GetINativeObject<IMTLSamplerState>(scene.Sampler.Handle, false)!;
        this.compute0 = Runtime.GetINativeObject<IMTLComputePipelineState>(scene.Compute0.Handle, false)!;
        this.compute1 = Runtime.GetINativeObject<IMTLComputePipelineState>(scene.Compute1.Handle, false)!;
        this.textureDescriptor = Runtime.GetNSObject<MTLTextureDescriptor>(scene.TextureDescriptor.Handle)!;
        this.missing = Runtime.GetNSObject<NSUrl>(scene.Missing.Handle)!;
        this.arguments = Runtime.GetINativeObject<IMTL4ArgumentTable>(scene.Arguments.Handle, false);
        this.Loops["SetRenderPipelineState"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetRenderPipelineState((i & 1) == 0 ? this.pipeline0 : this.pipeline1);
            }
        };
        this.Loops["SetVertexBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetVertexBuffer((i & 1) == 0 ? this.buffer0 : this.buffer1, (nuint)(i & 1023) * 256, 1);
            }
        };
        this.Loops["SetVertexBufferOffset"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetVertexBufferOffset((nuint)(i & 1023) * 256, 1);
            }
        };
        this.Loops["SetVertexBytes"] = n =>
        {
            float* bytes = stackalloc float[4];
            for (int i = 0; i < n; i++)
            {
                this.render!.SetVertexBytes((nint)bytes, 16, 1);
            }
        };
        this.Loops["SetVertexBuffers"] = n =>
        {
            nuint* offsets = stackalloc nuint[2];
            for (int i = 0; i < n; i++)
            {
                offsets[1] = (nuint)(i & 1023) * 256;
                this.render!.SetVertexBuffers(this.buffers, (nint)offsets, new NSRange(0, 2));
            }
        };
        this.Loops["SetFragmentBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetFragmentBuffer((i & 1) == 0 ? this.buffer0 : this.buffer1, (nuint)(i & 1023) * 256, 0);
            }
        };
        this.Loops["SetFragmentTexture"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetFragmentTexture((i & 1) == 0 ? this.texture0 : this.texture1, 0);
            }
        };
        this.Loops["SetFragmentSamplerState"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetFragmentSamplerState(this.sampler, 0);
            }
        };
        this.Loops["SetViewport"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetViewport(new MTLViewport(0, 0, 64 - (i & 1), 64, 0, 1));
            }
        };
        this.Loops["SetScissorRect"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetScissorRect(new MTLScissorRect(0, 0, (nuint)(64 - (i & 1)), 64));
            }
        };
        this.Loops["SetCullMode"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetCullMode((MTLCullMode)(i & 1));
            }
        };
        this.Loops["SetBlendColor"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.SetBlendColor(i & 1, 0, 0, 1);
            }
        };
        this.Loops["DrawPrimitives"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
            }
        };
        this.Loops["DrawIndexedPrimitives"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, 3, MTLIndexType.UInt16, this.indices, 0);
            }
        };
        this.Loops["DrawIndexedPrimitivesInstanced"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render!.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, 3, MTLIndexType.UInt16, this.indices, 0, 1, 0, 0);
            }
        };
        this.Loops["SetComputePipelineState"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute!.SetComputePipelineState((i & 1) == 0 ? this.compute0 : this.compute1);
            }
        };
        this.Loops["SetBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute!.SetBuffer((i & 1) == 0 ? this.buffer0 : this.buffer1, (nuint)(i & 1023) * 256, 0);
            }
        };
        this.Loops["SetBytes"] = n =>
        {
            float* bytes = stackalloc float[4];
            for (int i = 0; i < n; i++)
            {
                this.compute!.SetBytes((nint)bytes, 16, 1);
            }
        };
        this.Loops["SetTexture"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute!.SetTexture((i & 1) == 0 ? this.texture0 : this.texture1, 0);
            }
        };
        this.Loops["DispatchThreadgroups"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute!.DispatchThreadgroups(new MTLSize(1, 1, 1), new MTLSize(1, 1, 1));
            }
        };
        this.Loops["CopyFromBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.blit!.CopyFromBuffer(this.buffer0, 0, this.buffer1, (nuint)(i & 1023) * 256, 256);
            }
        };
        this.Loops["FillBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.blit!.FillBuffer(this.buffer1, new NSRange((nint)(i & 1023) * 256, 256), 1);
            }
        };
        this.Loops["Length"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += ((i & 1) == 0 ? this.buffer0 : this.buffer1).Length;
            }

            this.Sum += sum;
        };
        this.Loops["Contents"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += (nuint)((i & 1) == 0 ? this.buffer0 : this.buffer1).Contents;
            }

            this.Sum += sum;
        };
        this.Loops["Width"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += ((i & 1) == 0 ? this.texture0 : this.texture1).Width;
            }

            this.Sum += sum;
        };
        this.Loops["MaxThreadsPerThreadgroup"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += (nuint)this.device.MaxThreadsPerThreadgroup.Width;
            }

            this.Sum += sum;
        };
        this.Loops["SetLabel"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.buffer0.Label = (i & 1) == 0 ? "Positions" : "Vertices";
            }
        };
        this.Loops["GetLabel"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += (nuint)this.buffer1.Label!.Length;
            }

            this.Sum += sum;
        };
        this.Loops["CommandBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.queue.CommandBuffer()!.Dispose();
            }
        };
        this.Loops["RenderCommandEncoder"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                using IMTLRenderCommandEncoder encoder = this.commandBuffer!.CreateRenderCommandEncoder(this.pass);
                encoder.EndEncoding();
            }
        };
        this.Loops["RenderPassDescriptor"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                using MTLRenderPassDescriptor pass = new();
                MTLRenderPassColorAttachmentDescriptor attachment = pass.ColorAttachments[0];
                attachment.Texture = this.texture0;
                attachment.LoadAction = MTLLoadAction.Clear;
                attachment.StoreAction = MTLStoreAction.Store;
            }
        };
        this.Loops["NewBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.device.CreateBuffer(4096, MTLResourceOptions.CpuCacheModeDefault)!.Dispose();
            }
        };
        this.Loops["NewTexture"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.device.CreateTexture(this.textureDescriptor)!.Dispose();
            }
        };
        this.Loops["NewLibraryError"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                this.device.CreateLibrary(this.missing, out NSError? error);
                sum += (nuint)error!.Code;
                error.Dispose();
            }

            this.Sum += sum;
        };
        this.Loops["AddCompletedHandler"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.commandBuffer!.AddCompletedHandler(static _ => { });
            }
        };
        this.Loops["SetAddress"] = n =>
        {
            ulong address = this.buffer0.GpuAddress;
            for (int i = 0; i < n; i++)
            {
                this.arguments!.SetAddress(address + ((ulong)(i & 1023) * 256), 0);
            }
        };
        this.Loops["SetArgumentTexture"] = n =>
        {
            MTLResourceId texture = this.texture0.GpuResourceId;
            for (int i = 0; i < n; i++)
            {
                this.arguments!.SetTexture(texture, 0);
            }
        };
        this.Loops["SetRenderPipelineState4"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render4!.SetRenderPipelineState((i & 1) == 0 ? this.pipeline0 : this.pipeline1);
            }
        };
        this.Loops["SetViewport4"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render4!.SetViewport(new MTLViewport(0, 0, 64 - (i & 1), 64, 0, 1));
            }
        };
        this.Loops["DrawPrimitives4"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render4!.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
            }
        };
    }

    public override void Attach(Scope scope, nint target)
    {
        switch (scope)
        {
            case Scope.CommandBuffer: this.commandBuffer = Runtime.GetINativeObject<IMTLCommandBuffer>(target, false); break;
            case Scope.Render: this.render = Runtime.GetINativeObject<IMTLRenderCommandEncoder>(target, false); break;
            case Scope.Compute: this.compute = Runtime.GetINativeObject<IMTLComputeCommandEncoder>(target, false); break;
            case Scope.Blit: this.blit = Runtime.GetINativeObject<IMTLBlitCommandEncoder>(target, false); break;
            case Scope.Render4: this.render4 = Runtime.GetINativeObject<IMTL4RenderCommandEncoder>(target, false); break;
        }
    }

    public override void Detach()
    {
        this.commandBuffer?.Dispose();
        this.render?.Dispose();
        this.compute?.Dispose();
        this.blit?.Dispose();
        this.render4?.Dispose();
        this.commandBuffer = null;
        this.render = null;
        this.compute = null;
        this.blit = null;
        this.render4 = null;
    }

    public override nint Frame(int draws)
    {
        this.commandBuffer = this.queue.CommandBuffer()!;
        IMTLRenderCommandEncoder encoder = this.commandBuffer.CreateRenderCommandEncoder(this.pass);
        this.render = encoder;
        for (int i = 0; i < draws; i++)
        {
            nuint offset = (nuint)(i & 1023) * 256;
            encoder.SetRenderPipelineState((i & 1) == 0 ? this.pipeline0 : this.pipeline1);
            encoder.SetVertexBuffer(this.buffer0, 0, 0);
            encoder.SetVertexBuffer(this.buffer1, offset, 1);
            encoder.SetFragmentBuffer(this.buffer1, offset, 0);
            encoder.SetFragmentTexture((i & 1) == 0 ? this.texture0 : this.texture1, 0);
            encoder.SetFragmentSamplerState(this.sampler, 0);
            encoder.SetViewport(new MTLViewport(0, 0, 64 - (i & 1), 64, 0, 1));
            encoder.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, 3, MTLIndexType.UInt16, this.indices, 0);
        }

        encoder.EndEncoding();
        this.commandBuffer.Commit();

        return this.commandBuffer.Handle;
    }

    public override void ReleaseFrame() => this.Detach();
}
#endif
