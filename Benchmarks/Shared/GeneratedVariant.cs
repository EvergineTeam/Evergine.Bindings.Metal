namespace MetalBench;

using Evergine.Bindings.Metal;

/// <summary>
/// Variant N: the generated binding, through its public API.
/// </summary>
public sealed unsafe class GeneratedVariant : Variant
{
    private readonly Scene scene;
    private MTLCommandBuffer commandBuffer;
    private MTLRenderCommandEncoder render;
    private MTLComputeCommandEncoder compute;
    private MTLBlitCommandEncoder blit;
    private MTL4RenderCommandEncoder render4;

    public nuint Sum { get; private set; }

    public GeneratedVariant(Scene scene)
        : base("N", "Generated binding")
    {
        this.scene = scene;
        this.Loops["SetRenderPipelineState"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetRenderPipelineState((i & 1) == 0 ? this.scene.Pipeline0 : this.scene.Pipeline1);
            }
        };
        this.Loops["SetVertexBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetVertexBuffer((i & 1) == 0 ? this.scene.Buffer0 : this.scene.Buffer1, (nuint)(i & 1023) * 256, 1);
            }
        };
        this.Loops["SetVertexBufferOffset"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetVertexBufferOffset((nuint)(i & 1023) * 256, 1);
            }
        };
        this.Loops["SetVertexBytes"] = n =>
        {
            float* bytes = stackalloc float[4];
            for (int i = 0; i < n; i++)
            {
                this.render.SetVertexBytes(bytes, 16, 1);
            }
        };
        this.Loops["SetVertexBuffers"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetVertexBuffers([this.scene.Buffer0, this.scene.Buffer1], [0, (nuint)(i & 1023) * 256], 0);
            }
        };
        this.Loops["SetFragmentBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetFragmentBuffer((i & 1) == 0 ? this.scene.Buffer0 : this.scene.Buffer1, (nuint)(i & 1023) * 256, 0);
            }
        };
        this.Loops["SetFragmentTexture"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetFragmentTexture((i & 1) == 0 ? this.scene.Texture0 : this.scene.Texture1, 0);
            }
        };
        this.Loops["SetFragmentSamplerState"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetFragmentSamplerState(this.scene.Sampler, 0);
            }
        };
        this.Loops["SetViewport"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetViewport(new MTLViewport { Width = 64 - (i & 1), Height = 64, Zfar = 1 });
            }
        };
        this.Loops["SetScissorRect"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetScissorRect(new MTLScissorRect { Width = (nuint)(64 - (i & 1)), Height = 64 });
            }
        };
        this.Loops["SetCullMode"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetCullMode((MTLCullMode)(i & 1));
            }
        };
        this.Loops["SetBlendColor"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.SetBlendColor(i & 1, 0, 0, 1);
            }
        };
        this.Loops["DrawPrimitives"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
            }
        };
        this.Loops["DrawIndexedPrimitives"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, 3, MTLIndexType.UInt16, this.scene.Indices, 0);
            }
        };
        this.Loops["DrawIndexedPrimitivesInstanced"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, 3, MTLIndexType.UInt16, this.scene.Indices, 0, 1, 0, 0);
            }
        };
        this.Loops["SetComputePipelineState"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute.SetComputePipelineState((i & 1) == 0 ? this.scene.Compute0 : this.scene.Compute1);
            }
        };
        this.Loops["SetBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute.SetBuffer((i & 1) == 0 ? this.scene.Buffer0 : this.scene.Buffer1, (nuint)(i & 1023) * 256, 0);
            }
        };
        this.Loops["SetBytes"] = n =>
        {
            float* bytes = stackalloc float[4];
            for (int i = 0; i < n; i++)
            {
                this.compute.SetBytes(bytes, 16, 1);
            }
        };
        this.Loops["SetTexture"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute.SetTexture((i & 1) == 0 ? this.scene.Texture0 : this.scene.Texture1, 0);
            }
        };
        this.Loops["DispatchThreadgroups"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.compute.DispatchThreadgroups(new MTLSize { Width = 1, Height = 1, Depth = 1 }, new MTLSize { Width = 1, Height = 1, Depth = 1 });
            }
        };
        this.Loops["CopyFromBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.blit.CopyFromBuffer(this.scene.Buffer0, 0, this.scene.Buffer1, (nuint)(i & 1023) * 256, 256);
            }
        };
        this.Loops["FillBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.blit.FillBuffer(this.scene.Buffer1, new NSRange { Location = (nuint)(i & 1023) * 256, Length = 256 }, 1);
            }
        };
        this.Loops["Length"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += ((i & 1) == 0 ? this.scene.Buffer0 : this.scene.Buffer1).Length;
            }

            this.Sum += sum;
        };
        this.Loops["Contents"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += (nuint)((i & 1) == 0 ? this.scene.Buffer0 : this.scene.Buffer1).Contents();
            }

            this.Sum += sum;
        };
        this.Loops["Width"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += ((i & 1) == 0 ? this.scene.Texture0 : this.scene.Texture1).Width;
            }

            this.Sum += sum;
        };
        this.Loops["MaxThreadsPerThreadgroup"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += this.scene.Device.MaxThreadsPerThreadgroup.Width;
            }

            this.Sum += sum;
        };
        this.Loops["SetLabel"] = n =>
        {
            MTLBuffer buffer = this.scene.Buffer0;
            for (int i = 0; i < n; i++)
            {
                buffer.Label = (i & 1) == 0 ? "Positions" : "Vertices";
            }
        };
        this.Loops["GetLabel"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += (nuint)this.scene.Buffer1.Label.ToString().Length;
            }

            this.Sum += sum;
        };
        this.Loops["CommandBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                using AutoreleasePool pool = AutoreleasePool.Push();
                this.scene.Queue.CommandBuffer();
            }
        };
        this.Loops["RenderCommandEncoder"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.commandBuffer.RenderCommandEncoder(this.scene.Pass).EndEncoding();
            }
        };
        this.Loops["RenderPassDescriptor"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                MTLRenderPassDescriptor pass = MTLRenderPassDescriptor.New();
                MTLRenderPassColorAttachmentDescriptor attachment = pass.ColorAttachments[0];
                attachment.Texture = this.scene.Texture0;
                attachment.LoadAction = MTLLoadAction.Clear;
                attachment.StoreAction = MTLStoreAction.Store;
                pass.Release();
            }
        };
        this.Loops["NewBuffer"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.scene.Device.NewBuffer(4096, MTLResourceOptions.CPUCacheModeDefaultCache).Release();
            }
        };
        this.Loops["NewTexture"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.scene.Device.NewTexture(this.scene.TextureDescriptor).Release();
            }
        };
        this.Loops["NewLibraryError"] = n =>
        {
            nuint sum = 0;
            for (int i = 0; i < n; i++)
            {
                this.scene.Device.NewLibrary(this.scene.Missing, out NSError error);
                sum += (nuint)error.Code;
            }

            this.Sum += sum;
        };
        this.Loops["AddCompletedHandler"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.commandBuffer.AddCompletedHandler(static _ => { });
            }
        };
        this.Loops["SetAddress"] = n =>
        {
            ulong address = this.scene.Buffer0.GpuAddress;
            for (int i = 0; i < n; i++)
            {
                this.scene.Arguments.SetAddress(address + ((ulong)(i & 1023) * 256), 0);
            }
        };
        this.Loops["SetArgumentTexture"] = n =>
        {
            MTLResourceID texture = this.scene.Texture0.GpuResourceID;
            for (int i = 0; i < n; i++)
            {
                this.scene.Arguments.SetTexture(texture, 0);
            }
        };
        this.Loops["SetRenderPipelineState4"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render4.SetRenderPipelineState((i & 1) == 0 ? this.scene.Pipeline0 : this.scene.Pipeline1);
            }
        };
        this.Loops["SetViewport4"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render4.SetViewport(new MTLViewport { Width = 64 - (i & 1), Height = 64, Zfar = 1 });
            }
        };
        this.Loops["DrawPrimitives4"] = n =>
        {
            for (int i = 0; i < n; i++)
            {
                this.render4.DrawPrimitives(MTLPrimitiveType.Triangle, 0, 3);
            }
        };
    }

    public override void Attach(Scope scope, nint target)
    {
        switch (scope)
        {
            case Scope.CommandBuffer: this.commandBuffer = new(target); break;
            case Scope.Render: this.render = new(target); break;
            case Scope.Compute: this.compute = new(target); break;
            case Scope.Blit: this.blit = new(target); break;
            case Scope.Render4: this.render4 = new(target); break;
        }
    }

    public override void Detach()
    {
    }

    public override nint Frame(int draws)
    {
        MTLCommandBuffer commandBuffer = this.scene.Queue.CommandBuffer();
        MTLRenderCommandEncoder encoder = commandBuffer.RenderCommandEncoder(this.scene.Pass);
        for (int i = 0; i < draws; i++)
        {
            nuint offset = (nuint)(i & 1023) * 256;
            encoder.SetRenderPipelineState((i & 1) == 0 ? this.scene.Pipeline0 : this.scene.Pipeline1);
            encoder.SetVertexBuffer(this.scene.Buffer0, 0, 0);
            encoder.SetVertexBuffer(this.scene.Buffer1, offset, 1);
            encoder.SetFragmentBuffer(this.scene.Buffer1, offset, 0);
            encoder.SetFragmentTexture((i & 1) == 0 ? this.scene.Texture0 : this.scene.Texture1, 0);
            encoder.SetFragmentSamplerState(this.scene.Sampler, 0);
            encoder.SetViewport(new MTLViewport { Width = 64 - (i & 1), Height = 64, Zfar = 1 });
            encoder.DrawIndexedPrimitives(MTLPrimitiveType.Triangle, 3, MTLIndexType.UInt16, this.scene.Indices, 0);
        }

        encoder.EndEncoding();
        commandBuffer.Commit();

        return commandBuffer.Handle;
    }

    public override void ReleaseFrame()
    {
    }
}
