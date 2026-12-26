# Coverage

What the SDKs 27.3 of Apple declare, compared with this binding and with .NET for iOS and macOS 27.3.11109.
Written by `dotnet run --project MetalGen` from the inventories of this folder: do not edit it.

- A method is a class and a selector. A property counts once to read it and once to write it.
- **Declared is not tested**: the percentages of both bindings say what can be called.
- Checked: the signature of everything that this binding declares is the one of the SDK, which `SdkTests` compares.
- Executed: the tests have called it in macOS 26.7.3, arm64, a virtual machine of GitHub Actions. What is for a later system or for another GPU cannot be executed there.
- The internal members of .NET for iOS and macOS count too, since its public methods use them.
- Metal 4 is the classes that start with `MTL4`. Its additions to other classes count as Metal.
- Not counted: Foundation, what comes from `NSObject`, `NSCopying` and `NSCoding`, and the C functions that are inline in the headers, which only fill a struct.

## macOS

| | Apple | Both | Only .NET for iOS and macOS | Only this binding | Neither | .NET for iOS and macOS | This binding | Executed |
|---|---|---|---|---|---|---|---|---|
| CAMetalLayer and CAMetalDisplayLink | 45 | 45 | 0 | 0 | 0 | 100.0 % | 100.0 % | 39 |
| Metal | 1,904 | 1,862 | 0 | 42 | 0 | 97.8 % | 100.0 % | 1,092 |
| Metal 4 | 628 | 628 | 0 | 0 | 0 | 100.0 % | 100.0 % | 389 |
| MetalFX | 391 | 391 | 0 | 0 | 0 | 100.0 % | 100.0 % | 108 |
| **All the methods** | 2,968 | 2,926 | 0 | 42 | 0 | 98.6 % | 100.0 % | 1,628 |
| C functions | 8 | 8 | 0 | 0 | 0 | 100.0 % | 100.0 % | 1 |
| Constants | 35 | 30 | 0 | 5 | 0 | 85.7 % | 100.0 % | 33 |
| Structs | 43 | 25 | 1 | 17 | 0 | 60.5 % | 97.7 % | - |
| Enum values | 911 | 911 | 0 | 0 | 0 | 100.0 % | 100.0 % | - |

### Not in this binding

- `MTLCoordinate2D`: another name of `MTLSamplePosition`, which is the one that the methods have.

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

| | Apple | Both | Only .NET for iOS and macOS | Only this binding | Neither | .NET for iOS and macOS | This binding | Executed |
|---|---|---|---|---|---|---|---|---|
| CAMetalLayer and CAMetalDisplayLink | 43 | 43 | 0 | 0 | 0 | 100.0 % | 100.0 % | - |
| Metal | 1,884 | 1,842 | 0 | 42 | 0 | 97.8 % | 100.0 % | - |
| Metal 4 | 628 | 628 | 0 | 0 | 0 | 100.0 % | 100.0 % | - |
| MetalFX | 391 | 391 | 0 | 0 | 0 | 100.0 % | 100.0 % | - |
| **All the methods** | 2,946 | 2,904 | 0 | 42 | 0 | 98.6 % | 100.0 % | - |
| C functions | 6 | 6 | 0 | 0 | 0 | 100.0 % | 100.0 % | - |
| Constants | 32 | 30 | 0 | 2 | 0 | 93.8 % | 100.0 % | - |
| Structs | 43 | 24 | 1 | 18 | 0 | 58.1 % | 97.7 % | - |
| Enum values | 910 | 910 | 0 | 0 | 0 | 100.0 % | 100.0 % | - |

### Not in this binding

- `MTLCoordinate2D`: another name of `MTLSamplePosition`, which is the one that the methods have.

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
