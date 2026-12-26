#define NS_PRIVATE_IMPLEMENTATION
#define MTL_PRIVATE_IMPLEMENTATION
#include <Metal/Metal.hpp>

static NS::String* Text(const char* text) { return NS::String::string(text, NS::UTF8StringEncoding); }

extern "C" __attribute__((visibility("default"))) void native_step(MTL::Device* device, int mode, const char* compute, const char* triangle)
{
    auto pool = NS::AutoreleasePool::alloc()->init();
    NS::Error* error = nullptr;
    auto library = device->newLibrary(Text(mode == 4 ? triangle : compute), nullptr, &error);
    if (mode == 4)
    {
        auto vertexFunction = library->newFunction(Text("vs"));
        auto fragmentFunction = library->newFunction(Text("fs"));
        auto descriptor = MTL::RenderPipelineDescriptor::alloc()->init();
        descriptor->setVertexFunction(vertexFunction);
        descriptor->setFragmentFunction(fragmentFunction);
        descriptor->colorAttachments()->object(0)->setPixelFormat(MTL::PixelFormatRGBA8Unorm);
        auto pipeline = device->newRenderPipelineState(descriptor, &error);
        auto vertices = device->newBuffer(60, MTL::ResourceStorageModeShared);
        auto textureDescriptor = MTL::TextureDescriptor::texture2DDescriptor(MTL::PixelFormatRGBA8Unorm, 16, 16, false);
        textureDescriptor->setUsage(MTL::TextureUsageRenderTarget);
        textureDescriptor->setStorageMode(MTL::StorageModeShared);
        auto texture = device->newTexture(textureDescriptor);
        auto pass = MTL::RenderPassDescriptor::renderPassDescriptor();
        auto color = pass->colorAttachments()->object(0);
        color->setTexture(texture);
        color->setLoadAction(MTL::LoadActionClear);
        color->setStoreAction(MTL::StoreActionStore);
        auto queue = device->newCommandQueue();
        auto commands = queue->commandBuffer();
        auto encoder = commands->renderCommandEncoder(pass);
        encoder->setRenderPipelineState(pipeline);
        encoder->setVertexBuffer(vertices, 0, 0);
        encoder->drawPrimitives(MTL::PrimitiveTypeTriangle, NS::UInteger(0), NS::UInteger(3));
        encoder->endEncoding();
        commands->commit();
        commands->waitUntilCompleted();
        queue->release();
        texture->release();
        vertices->release();
        pipeline->release();
        descriptor->release();
        fragmentFunction->release();
        vertexFunction->release();
    }
    else if (mode >= 1)
    {
        auto function = library->newFunction(Text("square"));
        if (mode >= 2)
        {
            auto pipeline = device->newComputePipelineState(function, &error);
            if (mode == 3)
            {
                auto buffer = device->newBuffer(256, MTL::ResourceStorageModeShared);
                auto queue = device->newCommandQueue();
                auto commands = queue->commandBuffer();
                auto encoder = commands->computeCommandEncoder();
                encoder->setComputePipelineState(pipeline);
                encoder->setBuffer(buffer, 0, 0);
                encoder->dispatchThreadgroups(MTL::Size(1, 1, 1), MTL::Size(64, 1, 1));
                encoder->endEncoding();
                commands->commit();
                commands->waitUntilCompleted();
                queue->release();
                buffer->release();
            }

            pipeline->release();
        }

        function->release();
    }

    library->release();
    pool->release();
}
