// Reference loops written against Apple's metal-cpp, and a minimal C wrapper over it.
#define NS_PRIVATE_IMPLEMENTATION
#define CA_PRIVATE_IMPLEMENTATION
#define MTL_PRIVATE_IMPLEMENTATION
#include <Foundation/Foundation.hpp>
#include <Metal/Metal.hpp>
#include <QuartzCore/QuartzCore.hpp>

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
};

EXPORT uint64_t native_length(const Scene* s, int n)
{
    uint64_t sum = 0;
    for (int i = 0; i < n; i++)
        sum += s->buffers[i & 1]->length();
    return sum;
}

EXPORT void native_set_vertex_buffer(const Scene* s, MTL::RenderCommandEncoder* e, int n)
{
    for (int i = 0; i < n; i++)
        e->setVertexBuffer(s->buffers[i & 1], NS::UInteger(i & 1023) * 256, 1);
}

EXPORT void native_set_fragment_texture(const Scene* s, MTL::RenderCommandEncoder* e, int n)
{
    for (int i = 0; i < n; i++)
        e->setFragmentTexture(s->textures[i & 1], 0);
}

EXPORT void native_set_viewport(const Scene*, MTL::RenderCommandEncoder* e, int n)
{
    for (int i = 0; i < n; i++)
        e->setViewport(MTL::Viewport { 0, 0, double(64 - (i & 1)), 64, 0, 1 });
}

EXPORT void native_draw_indexed(const Scene* s, MTL::RenderCommandEncoder* e, int n)
{
    for (int i = 0; i < n; i++)
        e->drawIndexedPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(3), MTL::IndexTypeUInt16, s->indices, NS::UInteger(0));
}

EXPORT MTL::CommandBuffer* native_frame(const Scene* s, int draws)
{
    MTL::CommandBuffer* commandBuffer = s->queue->commandBuffer();
    MTL::RenderCommandEncoder* e = commandBuffer->renderCommandEncoder(s->pass);
    for (int i = 0; i < draws; i++)
    {
        NS::UInteger offset = NS::UInteger(i & 1023) * 256;
        e->setRenderPipelineState(s->pipelines[i & 1]);
        e->setVertexBuffer(s->buffers[0], 0, 0);
        e->setVertexBuffer(s->buffers[1], offset, 1);
        e->setFragmentBuffer(s->buffers[1], offset, 0);
        e->setFragmentTexture(s->textures[i & 1], 0);
        e->setFragmentSamplerState(s->sampler, 0);
        e->setViewport(MTL::Viewport { 0, 0, double(64 - (i & 1)), 64, 0, 1 });
        e->drawIndexedPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(3), MTL::IndexTypeUInt16, s->indices, NS::UInteger(0));
    }
    e->endEncoding();
    commandBuffer->commit();
    return commandBuffer;
}

EXPORT NS::UInteger wrap_length(MTL::Buffer* b) { return b->length(); }
EXPORT MTL::CommandBuffer* wrap_command_buffer(MTL::CommandQueue* q) { return q->commandBuffer(); }
EXPORT MTL::RenderCommandEncoder* wrap_render_encoder(MTL::CommandBuffer* c, MTL::RenderPassDescriptor* p) { return c->renderCommandEncoder(p); }
EXPORT void wrap_end_encoding(MTL::RenderCommandEncoder* e) { e->endEncoding(); }
EXPORT void wrap_commit(MTL::CommandBuffer* c) { c->commit(); }
EXPORT void wrap_set_pipeline(MTL::RenderCommandEncoder* e, MTL::RenderPipelineState* p) { e->setRenderPipelineState(p); }
EXPORT void wrap_set_vertex_buffer(MTL::RenderCommandEncoder* e, MTL::Buffer* b, NS::UInteger offset, NS::UInteger index) { e->setVertexBuffer(b, offset, index); }
EXPORT void wrap_set_fragment_buffer(MTL::RenderCommandEncoder* e, MTL::Buffer* b, NS::UInteger offset, NS::UInteger index) { e->setFragmentBuffer(b, offset, index); }
EXPORT void wrap_set_fragment_texture(MTL::RenderCommandEncoder* e, MTL::Texture* t, NS::UInteger index) { e->setFragmentTexture(t, index); }
EXPORT void wrap_set_fragment_sampler(MTL::RenderCommandEncoder* e, MTL::SamplerState* s, NS::UInteger index) { e->setFragmentSamplerState(s, index); }
EXPORT void wrap_set_viewport(MTL::RenderCommandEncoder* e, MTL::Viewport v) { e->setViewport(v); }
EXPORT void wrap_draw_indexed(MTL::RenderCommandEncoder* e, NS::UInteger count, MTL::Buffer* indices, NS::UInteger offset)
{
    e->drawIndexedPrimitives(MTL::PrimitiveTypeTriangle, count, MTL::IndexTypeUInt16, indices, offset);
}
