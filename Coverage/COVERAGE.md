# Coverage

What the SDKs 27.3 of Apple declare, compared with this binding and with .NET for iOS and macOS 27.3.11109.
Written by `dotnet run --project MetalGen` from the inventories of this folder: do not edit it.

- A method is a class and a selector. A property counts once to read it and once to write it.
- **Declared is not tested**: this says what can be called, not what has been run.
- The internal members of .NET for iOS and macOS count too, since its public methods use them.
- Metal 4 is the classes that start with `MTL4`. Its additions to other classes count as Metal.
- Not counted: Foundation, what comes from `NSObject`, `NSCopying` and `NSCoding`, and the C functions that are inline in the headers, which only fill a struct.

## macOS

| | Apple | Both | Only .NET for iOS and macOS | Only this binding | Neither | .NET for iOS and macOS | This binding |
|---|---|---|---|---|---|---|---|
| CAMetalLayer and CAMetalDisplayLink | 45 | 22 | 23 | 0 | 0 | 100.0 % | 48.9 % |
| Metal | 1,904 | 1,862 | 0 | 42 | 0 | 97.8 % | 100.0 % |
| Metal 4 | 628 | 628 | 0 | 0 | 0 | 100.0 % | 100.0 % |
| MetalFX | 391 | 390 | 1 | 0 | 0 | 100.0 % | 99.7 % |
| **All the methods** | 2,968 | 2,902 | 24 | 42 | 0 | 98.6 % | 99.2 % |
| C functions | 8 | 8 | 0 | 0 | 0 | 100.0 % | 100.0 % |
| Constants | 35 | 24 | 6 | 5 | 0 | 85.7 % | 82.9 % |
| Structs | 43 | 25 | 1 | 17 | 0 | 60.5 % | 97.7 % |
| Enum values | 911 | 911 | 0 | 0 | 0 | 100.0 % | 100.0 % |

### Not in this binding

- CAMetalDisplayLink: `-addToRunLoop:forMode:`, `-delegate`, `-initWithMetalLayer:`, `-invalidate`, `-isPaused`, `-preferredFrameLatency`, `-preferredFrameRateRange`, `-removeFromRunLoop:forMode:`, `-setDelegate:`, `-setPaused:`, `-setPreferredFrameLatency:`, `-setPreferredFrameRateRange:`
- CAMetalDisplayLinkDelegate: `-metalDisplayLink:needsUpdate:`
- CAMetalDisplayLinkUpdate: `-drawable`, `-targetPresentationTimestamp`, `-targetTimestamp`
- CAMetalLayer: `-EDRMetadata`, `-developerHUDProperties`, `-preferredDevice`, `-presentsWithTransaction`, `-setDeveloperHUDProperties:`, `-setEDRMetadata:`, `-setPresentsWithTransaction:`
- MTLFXTemporalScalerBase: `-reactiveMaskTextureFormat`
- Constants: `MTL4CommandQueueErrorDomain`, `MTLCaptureErrorDomain`, `MTLCommandBufferErrorDomain`, `MTLDeviceErrorDomain`, `MTLDynamicLibraryDomain`, `MTLLibraryErrorDomain`
- Structs: `MTLCoordinate2D`

### Not in .NET for iOS and macOS

- MTLDevice: `-newIOCommandQueueWithDescriptor:error:`, `-newIOFileHandleWithURL:compressionMethod:error:`, `-newIOFileHandleWithURL:error:`, `-newIOHandleWithURL:compressionMethod:error:`, `-newIOHandleWithURL:error:`
- MTLIOCommandBuffer: `-addBarrier`, `-addCompletedHandler:`, `-commit`, `-copyStatusToBuffer:offset:`, `-enqueue`, `-error`, `-label`, `-loadBuffer:offset:size:sourceHandle:sourceHandleOffset:`, `-loadBytes:size:sourceHandle:sourceHandleOffset:`, `-loadTexture:slice:level:size:sourceBytesPerRow:sourceBytesPerImage:destinationOrigin:sourceHandle:sourceHandleOffset:`, `-popDebugGroup`, `-pushDebugGroup:`, `-setLabel:`, `-signalEvent:value:`, `-status`, `-tryCancel`, `-waitForEvent:value:`, `-waitUntilCompleted`
- MTLIOCommandQueue: `-commandBuffer`, `-commandBufferWithUnretainedReferences`, `-enqueueBarrier`, `-label`, `-setLabel:`
- MTLIOCommandQueueDescriptor: `-maxCommandBufferCount`, `-maxCommandsInFlight`, `-priority`, `-scratchBufferAllocator`, `-setMaxCommandBufferCount:`, `-setMaxCommandsInFlight:`, `-setPriority:`, `-setScratchBufferAllocator:`, `-setType:`, `-type`
- MTLIOFileHandle: `-label`, `-setLabel:`
- MTLIOScratchBuffer: `-buffer`
- MTLIOScratchBufferAllocator: `-newScratchBufferWithMinimumSize:`
- Constants: `MTLAttributeStrideStatic`, `MTLBufferLayoutStrideDynamic`, `MTLDeviceRemovalRequestedNotification`, `MTLDeviceWasAddedNotification`, `MTLDeviceWasRemovedNotification`
- Structs: `MTL4TimestampHeapEntry`, `MTLAccelerationStructureInstanceDescriptor`, `MTLAccelerationStructureMotionInstanceDescriptor`, `MTLAccelerationStructureUserIDInstanceDescriptor`, `MTLAxisAlignedBoundingBox`, `MTLComponentTransform`, `MTLCounterResultStageUtilization`, `MTLCounterResultStatistic`, `MTLCounterResultTimestamp`, `MTLDispatchThreadsIndirectArguments`, `MTLIndirectAccelerationStructureInstanceDescriptor`, `MTLIndirectAccelerationStructureMotionInstanceDescriptor`, `MTLIntersectionFunctionBufferArguments`, `MTLMapIndirectArguments`, `MTLPackedFloat3`, `MTLPackedFloat4x3`, `MTLPackedFloatQuaternion`

## iOS

| | Apple | Both | Only .NET for iOS and macOS | Only this binding | Neither | .NET for iOS and macOS | This binding |
|---|---|---|---|---|---|---|---|
| CAMetalLayer and CAMetalDisplayLink | 43 | 20 | 23 | 0 | 0 | 100.0 % | 46.5 % |
| Metal | 1,884 | 1,842 | 0 | 42 | 0 | 97.8 % | 100.0 % |
| Metal 4 | 628 | 628 | 0 | 0 | 0 | 100.0 % | 100.0 % |
| MetalFX | 391 | 390 | 1 | 0 | 0 | 100.0 % | 99.7 % |
| **All the methods** | 2,946 | 2,880 | 24 | 42 | 0 | 98.6 % | 99.2 % |
| C functions | 6 | 6 | 0 | 0 | 0 | 100.0 % | 100.0 % |
| Constants | 32 | 24 | 6 | 2 | 0 | 93.8 % | 81.3 % |
| Structs | 43 | 24 | 1 | 18 | 0 | 58.1 % | 97.7 % |
| Enum values | 910 | 910 | 0 | 0 | 0 | 100.0 % | 100.0 % |

### Not in this binding

- CAMetalDisplayLink: `-addToRunLoop:forMode:`, `-delegate`, `-initWithMetalLayer:`, `-invalidate`, `-isPaused`, `-preferredFrameLatency`, `-preferredFrameRateRange`, `-removeFromRunLoop:forMode:`, `-setDelegate:`, `-setPaused:`, `-setPreferredFrameLatency:`, `-setPreferredFrameRateRange:`
- CAMetalDisplayLinkDelegate: `-metalDisplayLink:needsUpdate:`
- CAMetalDisplayLinkUpdate: `-drawable`, `-targetPresentationTimestamp`, `-targetTimestamp`
- CAMetalLayer: `-EDRMetadata`, `-developerHUDProperties`, `-preferredDevice`, `-presentsWithTransaction`, `-setDeveloperHUDProperties:`, `-setEDRMetadata:`, `-setPresentsWithTransaction:`
- MTLFXTemporalScalerBase: `-reactiveMaskTextureFormat`
- Constants: `MTL4CommandQueueErrorDomain`, `MTLCaptureErrorDomain`, `MTLCommandBufferErrorDomain`, `MTLDeviceErrorDomain`, `MTLDynamicLibraryDomain`, `MTLLibraryErrorDomain`
- Structs: `MTLCoordinate2D`

### Not in .NET for iOS and macOS

- MTLDevice: `-newIOCommandQueueWithDescriptor:error:`, `-newIOFileHandleWithURL:compressionMethod:error:`, `-newIOFileHandleWithURL:error:`, `-newIOHandleWithURL:compressionMethod:error:`, `-newIOHandleWithURL:error:`
- MTLIOCommandBuffer: `-addBarrier`, `-addCompletedHandler:`, `-commit`, `-copyStatusToBuffer:offset:`, `-enqueue`, `-error`, `-label`, `-loadBuffer:offset:size:sourceHandle:sourceHandleOffset:`, `-loadBytes:size:sourceHandle:sourceHandleOffset:`, `-loadTexture:slice:level:size:sourceBytesPerRow:sourceBytesPerImage:destinationOrigin:sourceHandle:sourceHandleOffset:`, `-popDebugGroup`, `-pushDebugGroup:`, `-setLabel:`, `-signalEvent:value:`, `-status`, `-tryCancel`, `-waitForEvent:value:`, `-waitUntilCompleted`
- MTLIOCommandQueue: `-commandBuffer`, `-commandBufferWithUnretainedReferences`, `-enqueueBarrier`, `-label`, `-setLabel:`
- MTLIOCommandQueueDescriptor: `-maxCommandBufferCount`, `-maxCommandsInFlight`, `-priority`, `-scratchBufferAllocator`, `-setMaxCommandBufferCount:`, `-setMaxCommandsInFlight:`, `-setPriority:`, `-setScratchBufferAllocator:`, `-setType:`, `-type`
- MTLIOFileHandle: `-label`, `-setLabel:`
- MTLIOScratchBuffer: `-buffer`
- MTLIOScratchBufferAllocator: `-newScratchBufferWithMinimumSize:`
- Constants: `MTLAttributeStrideStatic`, `MTLBufferLayoutStrideDynamic`
- Structs: `MTL4TimestampHeapEntry`, `MTLAccelerationStructureInstanceDescriptor`, `MTLAccelerationStructureMotionInstanceDescriptor`, `MTLAccelerationStructureUserIDInstanceDescriptor`, `MTLAxisAlignedBoundingBox`, `MTLComponentTransform`, `MTLCounterResultStageUtilization`, `MTLCounterResultStatistic`, `MTLCounterResultTimestamp`, `MTLDispatchThreadsIndirectArguments`, `MTLIndirectAccelerationStructureInstanceDescriptor`, `MTLIndirectAccelerationStructureMotionInstanceDescriptor`, `MTLIndirectCommandBufferExecutionRange`, `MTLIntersectionFunctionBufferArguments`, `MTLMapIndirectArguments`, `MTLPackedFloat3`, `MTLPackedFloat4x3`, `MTLPackedFloatQuaternion`
