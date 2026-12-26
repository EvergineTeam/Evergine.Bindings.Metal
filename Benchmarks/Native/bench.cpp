// Reference loops written against Apple's metal-cpp.
#define NS_PRIVATE_IMPLEMENTATION
#define CA_PRIVATE_IMPLEMENTATION
#define MTL_PRIVATE_IMPLEMENTATION
#include <Foundation/Foundation.hpp>
#include <Metal/Metal.hpp>
#include <QuartzCore/QuartzCore.hpp>
#include <cstring>

#define EXPORT extern "C" __attribute__((visibility("default")))

struct Scene
{
    MTL::Device* device;
    MTL::CommandQueue* queue;
    MTL::RenderPassDescriptor* pass;
    MTL::Buffer* indices;
    MTL::SamplerState* sampler;
    MTL::RenderPipelineState* pipelines[2];
    MTL::Buffer* buffers[2];
    MTL::Texture* textures[2];
    MTL::ComputePipelineState* computes[2];
    MTL::TextureDescriptor* textureDescriptor;
    NS::URL* missing;
    MTL4::ArgumentTable* arguments;
    MTL4::CommandAllocator* allocator;
    MTL4::CommandBuffer* commandBuffer4;
    MTL4::RenderPassDescriptor* pass4;
};

using Loop = void (*)(const Scene* s, void* target, int n);

static volatile uint64_t sink;

// A loop over a call to an encoder or a command buffer, and a loop that reads something.
#define CALL(name, type, ...) { name, [](const Scene* s, void* target, int n) { auto* e = static_cast<type*>(target); (void)e; (void)s; for (int i = 0; i < n; i++) { __VA_ARGS__; } } }
#define READ(name, value) { name, [](const Scene* s, void*, int n) { uint64_t sum = 0; for (int i = 0; i < n; i++) sum += uint64_t(value); sink = sum; } }

static const float bytes[4] = {};
static const MTL::Size one(1, 1, 1);

static NS::UInteger offset(int i) { return NS::UInteger(i & 1023) * 256; }

static MTL::Viewport viewport(int i) { return { 0, 0, double(64 - (i & 1)), 64, 0, 1 }; }

static const struct { const char* name; Loop loop; } loops[] =
{
    CALL("SetRenderPipelineState", MTL::RenderCommandEncoder, e->setRenderPipelineState(s->pipelines[i & 1])),
    CALL("SetVertexBuffer", MTL::RenderCommandEncoder, e->setVertexBuffer(s->buffers[i & 1], offset(i), 1)),
    CALL("SetVertexBufferOffset", MTL::RenderCommandEncoder, e->setVertexBufferOffset(offset(i), 1)),
    CALL("SetVertexBytes", MTL::RenderCommandEncoder, e->setVertexBytes(bytes, 16, 1)),
    CALL("SetVertexBuffers", MTL::RenderCommandEncoder,
        const NS::UInteger offsets[] = { 0, offset(i) };
        e->setVertexBuffers(s->buffers, offsets, NS::Range(0, 2))),
    CALL("SetFragmentBuffer", MTL::RenderCommandEncoder, e->setFragmentBuffer(s->buffers[i & 1], offset(i), 0)),
    CALL("SetFragmentTexture", MTL::RenderCommandEncoder, e->setFragmentTexture(s->textures[i & 1], 0)),
    CALL("SetFragmentSamplerState", MTL::RenderCommandEncoder, e->setFragmentSamplerState(s->sampler, 0)),
    CALL("SetViewport", MTL::RenderCommandEncoder, e->setViewport(viewport(i))),
    CALL("SetScissorRect", MTL::RenderCommandEncoder, e->setScissorRect(MTL::ScissorRect { 0, 0, NS::UInteger(64 - (i & 1)), 64 })),
    CALL("SetCullMode", MTL::RenderCommandEncoder, e->setCullMode(MTL::CullMode(i & 1))),
    CALL("SetBlendColor", MTL::RenderCommandEncoder, e->setBlendColor(float(i & 1), 0, 0, 1)),
    CALL("DrawPrimitives", MTL::RenderCommandEncoder, e->drawPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(0), NS::UInteger(3))),
    CALL("DrawIndexedPrimitives", MTL::RenderCommandEncoder, e->drawIndexedPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(3), MTL::IndexTypeUInt16, s->indices, NS::UInteger(0))),
    CALL("DrawIndexedPrimitivesInstanced", MTL::RenderCommandEncoder, e->drawIndexedPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(3), MTL::IndexTypeUInt16, s->indices, NS::UInteger(0), NS::UInteger(1), NS::Integer(0), NS::UInteger(0))),
    CALL("SetComputePipelineState", MTL::ComputeCommandEncoder, e->setComputePipelineState(s->computes[i & 1])),
    CALL("SetBuffer", MTL::ComputeCommandEncoder, e->setBuffer(s->buffers[i & 1], offset(i), 0)),
    CALL("SetBytes", MTL::ComputeCommandEncoder, e->setBytes(bytes, 16, 1)),
    CALL("SetTexture", MTL::ComputeCommandEncoder, e->setTexture(s->textures[i & 1], 0)),
    CALL("DispatchThreadgroups", MTL::ComputeCommandEncoder, e->dispatchThreadgroups(one, one)),
    CALL("CopyFromBuffer", MTL::BlitCommandEncoder, e->copyFromBuffer(s->buffers[0], 0, s->buffers[1], offset(i), 256)),
    CALL("FillBuffer", MTL::BlitCommandEncoder, e->fillBuffer(s->buffers[1], NS::Range(offset(i), 256), 1)),
    READ("Length", s->buffers[i & 1]->length()),
    READ("Contents", s->buffers[i & 1]->contents()),
    READ("Width", s->textures[i & 1]->width()),
    READ("MaxThreadsPerThreadgroup", s->device->maxThreadsPerThreadgroup().width),
    CALL("SetLabel", void, s->buffers[0]->setLabel(NS::String::string(i & 1 ? "Vertices" : "Positions", NS::UTF8StringEncoding))),
    READ("GetLabel", strlen(s->buffers[1]->label()->utf8String())),
    CALL("CommandBuffer", void,
        NS::AutoreleasePool* pool = NS::AutoreleasePool::alloc()->init();
        s->queue->commandBuffer();
        pool->release()),
    CALL("RenderCommandEncoder", MTL::CommandBuffer, e->renderCommandEncoder(s->pass)->endEncoding()),
    CALL("RenderPassDescriptor", void,
        MTL::RenderPassDescriptor* pass = MTL::RenderPassDescriptor::alloc()->init();
        MTL::RenderPassColorAttachmentDescriptor* attachment = pass->colorAttachments()->object(0);
        attachment->setTexture(s->textures[0]);
        attachment->setLoadAction(MTL::LoadActionClear);
        attachment->setStoreAction(MTL::StoreActionStore);
        pass->release()),
    CALL("NewBuffer", void, s->device->newBuffer(4096, MTL::ResourceCPUCacheModeDefaultCache)->release()),
    CALL("NewTexture", void, s->device->newTexture(s->textureDescriptor)->release()),
    CALL("NewLibraryError", void,
        NS::Error* error = nullptr;
        s->device->newLibrary(s->missing, &error);
        sink = uint64_t(error->code())),
    CALL("AddCompletedHandler", MTL::CommandBuffer, e->addCompletedHandler([](MTL::CommandBuffer*) {})),
    { "SetAddress", [](const Scene* s, void*, int n)
        {
            MTL::GPUAddress address = s->buffers[0]->gpuAddress();
            for (int i = 0; i < n; i++)
                s->arguments->setAddress(address + offset(i), 0);
        } },
    { "SetArgumentTexture", [](const Scene* s, void*, int n)
        {
            MTL::ResourceID texture = s->textures[0]->gpuResourceID();
            for (int i = 0; i < n; i++)
                s->arguments->setTexture(texture, 0);
        } },
    CALL("SetRenderPipelineState4", MTL4::RenderCommandEncoder, e->setRenderPipelineState(s->pipelines[i & 1])),
    CALL("SetViewport4", MTL4::RenderCommandEncoder, e->setViewport(viewport(i))),
    CALL("DrawPrimitives4", MTL4::RenderCommandEncoder, e->drawPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(0), NS::UInteger(3))),
};

EXPORT Loop native_find(const char* name)
{
    for (auto& entry : loops)
        if (strcmp(entry.name, name) == 0)
            return entry.loop;
    return nullptr;
}

EXPORT MTL::CommandBuffer* native_frame(const Scene* s, int draws)
{
    MTL::CommandBuffer* commandBuffer = s->queue->commandBuffer();
    MTL::RenderCommandEncoder* e = commandBuffer->renderCommandEncoder(s->pass);
    for (int i = 0; i < draws; i++)
    {
        e->setRenderPipelineState(s->pipelines[i & 1]);
        e->setVertexBuffer(s->buffers[0], 0, 0);
        e->setVertexBuffer(s->buffers[1], offset(i), 1);
        e->setFragmentBuffer(s->buffers[1], offset(i), 0);
        e->setFragmentTexture(s->textures[i & 1], 0);
        e->setFragmentSamplerState(s->sampler, 0);
        e->setViewport(viewport(i));
        e->drawIndexedPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(3), MTL::IndexTypeUInt16, s->indices, NS::UInteger(0));
    }
    e->endEncoding();
    commandBuffer->commit();
    return commandBuffer;
}
