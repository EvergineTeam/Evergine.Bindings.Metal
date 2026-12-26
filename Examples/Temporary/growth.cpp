#define NS_PRIVATE_IMPLEMENTATION
#define MTL_PRIVATE_IMPLEMENTATION
#include <Metal/Metal.hpp>
#include <malloc/malloc.h>
#include <cstdio>

static const char* Shader = R"(
#include <metal_stdlib>
using namespace metal;
kernel void square(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]]) { values[id] *= values[id]; }
)";

static const char* Other = R"(
#include <metal_stdlib>
using namespace metal;
kernel void cube(device float* values [[buffer(0)]], uint id [[thread_position_in_grid]]) { values[id] *= values[id] * values[id]; }
)";

int main()
{
    auto outer = NS::AutoreleasePool::alloc()->init();
    auto device = MTL::CreateSystemDefaultDevice();
    auto keptLibrary = device->newLibrary(NS::String::string(Other, NS::UTF8StringEncoding), nullptr, (NS::Error**)nullptr);
    auto keptPipeline = device->newComputePipelineState(keptLibrary->newFunction(NS::String::string("cube", NS::UTF8StringEncoding)), (NS::Error**)nullptr);
    auto keptQueue = device->newCommandQueue();
    const char* names[] = { "same pipeline, same queue", "same pipeline, new queue", "new pipeline, same queue", "new pipeline, new queue", "new pipeline, new queue, not dispatched" };
    for (int mode = 0; mode < 5; mode++)
    {
        printf("C++ %s:", names[mode]);
        for (int batch = 0; batch < 5; batch++)
        {
            for (int i = 0; i < 300; i++)
            {
                auto pool = NS::AutoreleasePool::alloc()->init();
                auto pipeline = keptPipeline->retain();
                if (mode >= 2)
                {
                    pipeline->release();
                    auto library = device->newLibrary(NS::String::string(Shader, NS::UTF8StringEncoding), nullptr, (NS::Error**)nullptr);
                    auto function = library->newFunction(NS::String::string("square", NS::UTF8StringEncoding));
                    pipeline = device->newComputePipelineState(function, (NS::Error**)nullptr);
                    function->release();
                    library->release();
                }

                auto buffer = device->newBuffer(256, MTL::ResourceStorageModeShared);
                auto queue = mode == 0 || mode == 2 ? keptQueue->retain() : device->newCommandQueue();
                auto commands = queue->commandBuffer();
                auto encoder = commands->computeCommandEncoder();
                encoder->setComputePipelineState(pipeline);
                encoder->setBuffer(buffer, 0, 0);
                if (mode != 4)
                {
                    encoder->dispatchThreadgroups(MTL::Size(1, 1, 1), MTL::Size(64, 1, 1));
                }

                encoder->endEncoding();
                commands->commit();
                commands->waitUntilCompleted();
                queue->release();
                buffer->release();
                pipeline->release();
                pool->release();
            }

            malloc_statistics_t statistics;
            malloc_zone_statistics(nullptr, &statistics);
            printf("  %luK/%u", (unsigned long)device->currentAllocatedSize() / 1024, statistics.blocks_in_use);
        }

        printf("\n");
    }

    outer->release();
}
