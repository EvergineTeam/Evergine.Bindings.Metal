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

int main()
{
    auto outer = NS::AutoreleasePool::alloc()->init();
    auto device = MTL::CreateSystemDefaultDevice();
    auto kept = device->newLibrary(NS::String::string(Shader, NS::UTF8StringEncoding), nullptr, (NS::Error**)nullptr);
    auto keptFunction = kept->newFunction(NS::String::string("square", NS::UTF8StringEncoding));
    const char* names[] = { "library", "library and function", "pipeline of the same function", "library, function and pipeline" };
    for (int mode = 0; mode < 4; mode++)
    {
        printf("C++ %s:", names[mode]);
        for (int batch = 0; batch < 5; batch++)
        {
            for (int i = 0; i < 300; i++)
            {
                auto pool = NS::AutoreleasePool::alloc()->init();
                if (mode == 2)
                {
                    device->newComputePipelineState(keptFunction, (NS::Error**)nullptr)->release();
                }
                else
                {
                    auto library = device->newLibrary(NS::String::string(Shader, NS::UTF8StringEncoding), nullptr, (NS::Error**)nullptr);
                    auto function = mode == 0 ? nullptr : library->newFunction(NS::String::string("square", NS::UTF8StringEncoding));
                    if (mode == 3)
                    {
                        device->newComputePipelineState(function, (NS::Error**)nullptr)->release();
                    }

                    if (function)
                    {
                        function->release();
                    }

                    library->release();
                }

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
