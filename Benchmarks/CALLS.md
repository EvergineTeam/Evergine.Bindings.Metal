# Every call, one by one

Nanoseconds, including what Metal does. Written by `summarize.py`; what each column is, in [RESULTS.md](RESULTS.md).

## macOS, .NET 10

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 578 | 527 | 76 | 69 | 57-115 | 68 | 62 | 7.6 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffer` | 634 | 546 | 123 | 81 | 67-163 | 84 | 77 | 6.7 | 1.0 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 512 | 504 | 32 | 26 | 23-48 | 27 | 25 | 19.1 | 1.0 | 0 | 0 |
| Render | `SetVertexBytes` | 869 | 602 | 133 | 124 | 106-187 | 134 | 126 | 4.8 | 1.0 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 136 | 133 | 108-193 | 128 | 116 | - | 1.1 | - | 0 |
| Render | `SetFragmentBuffer` | 556 | 498 | 89 | 77 | 68-129 | 77 | 71 | 6.4 | 1.1 | 0 | 0 |
| Render | `SetFragmentTexture` | 530 | 495 | 65 | 60 | 50-95 | 56 | 51 | 8.2 | 1.2 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 682 | 569 | 76 | 73 | 56-103 | 115 | 64 | 7.8 | 1.1 | 0 | 0 |
| Render | `SetViewport` | 565 | 498 | 37 | 31 | 22-58 | 26 | 22 | 16.2 | 1.4 | 0 | 0 |
| Render | `SetScissorRect` | 508 | 489 | 30 | 25 | 22-47 | 24 | 20 | 19.9 | 1.2 | 0 | 0 |
| Render | `SetCullMode` | 524 | 402 | 29 | 28 | 19-44 | 21 | 17 | 14.5 | 1.6 | 0 | 0 |
| Render | `SetBlendColor` | 626 | 517 | 33 | 28 | 22-53 | 26 | 28 | 18.6 | 1.0 | 0 | 0 |
| Render | `DrawPrimitives` | 557 | 523 | 34 | 29 | 23-52 | 23 | 24 | 18.3 | 1.2 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 616 | 551 | 73 | 65 | 59-108 | 68 | 61 | 8.5 | 1.1 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 699 | 628 | 84 | 73 | 64-124 | 76 | 73 | 8.6 | 1.0 | 0 | 0 |
| Compute | `SetComputePipelineState` | 513 | 435 | 96 | 60 | 55-132 | 61 | 55 | 7.3 | 1.1 | 0 | 0 |
| Compute | `SetBuffer` | 527 | 461 | 82 | 73 | 65-123 | 75 | 66 | 6.3 | 1.1 | 0 | 0 |
| Compute | `SetBytes` | 621 | 562 | 141 | 131 | 112-199 | 139 | 132 | 4.3 | 1.0 | 0 | 0 |
| Compute | `SetTexture` | 554 | 499 | 67 | 56 | 51-100 | 62 | 52 | 8.8 | 1.1 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 627 | 545 | 114 | 94 | 75-158 | 95 | 83 | 5.8 | 1.1 | 0 | 0 |
| Blit | `CopyFromBuffer` | 648 | 595 | 113 | 97 | 85-160 | 103 | 90 | 6.1 | 1.1 | 0 | 0 |
| Blit | `FillBuffer` | 659 | 580 | 78 | 73 | 58-107 | 69 | 69 | 8.0 | 1.1 | 0 | 0 |
| Getters | `Length` | 430 | 399 | 19 | 16 | 13-35 | 10 | 7 | 25.6 | 2.1 | 0 | 0 |
| Getters | `Contents` | 464 | 424 | 16 | 13 | 9-25 | 7 | 6 | 32.2 | 2.3 | 0 | 0 |
| Getters | `Width` | 468 | 409 | 10 | 8 | 6-17 | 3 | 3 | 51.5 | 2.9 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 410 | 348 | 12 | 8 | 6-24 | 3 | 3 | 41.5 | 2.7 | 0 | 0 |
| Strings | `SetLabel` | 674 | 566 | 125 | 106 | 82-220 | 88 | 79 | 5.3 | 1.3 | 0 | 0 |
| Strings | `GetLabel` | 543 | 484 | 118 | 98 | 86-171 | 307 | 113 | 5.0 | 0.9 | 40 | 40 |
| Objects | `CommandBuffer` | 17,507 | 16,325 | 1,315 | 757 | 672-1,348 | 854 | 745 | 21.6 | 1.0 | 1,848 | 0 |
| Objects | `RenderCommandEncoder` | 38,271 | 32,832 | 6,587 | 5,764 | 4,386-8,986 | 6,360 | 5,918 | 5.7 | 1.0 | 4,464 | 0 |
| Objects | `RenderPassDescriptor` | 22,497 | 20,699 | 413 | 328 | 298-643 | 313 | 256 | 63.2 | 1.3 | 336 | 0 |
| Objects | `NewBuffer` | 45,898 | 41,974 | 25,423 | 23,106 | 14,989-41,796 | 23,609 | 20,880 | 1.8 | 1.1 | 1,048 | 0 |
| Objects | `NewTexture` | 56,785 | 55,002 | 27,485 | 26,762 | 15,741-43,504 | 27,567 | 26,782 | 2.1 | 1.0 | 1,864 | 0 |
| Objects | `NewLibraryError` | 13,630 | 10,582 | 3,855 | 2,810 | 2,343-7,438 | 3,918 | 2,936 | 3.8 | 1.0 | 112 | 0 |
| Objects | `AddCompletedHandler` | 7,157 | 5,427 | 229 | 198 | 175-385 | 80 | 71 | 27.3 | 2.8 | 1,816 | 88 |

## macOS, .NET 11

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 528 | 420 | 71 | 59 | 53-109 | 75 | 64 | 7.2 | 0.9 | 0 | 0 |
| Render | `SetVertexBuffer` | 621 | 472 | 85 | 75 | 61-124 | 77 | 72 | 6.3 | 1.0 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 565 | 484 | 32 | 26 | 20-42 | 30 | 31 | 18.8 | 0.8 | 0 | 0 |
| Render | `SetVertexBytes` | 618 | 483 | 128 | 109 | 105-185 | 130 | 113 | 4.4 | 1.0 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 132 | 133 | 99-185 | 136 | 125 | - | 1.1 | - | 0 |
| Render | `SetFragmentBuffer` | 615 | 503 | 91 | 86 | 63-152 | 83 | 76 | 5.9 | 1.1 | 0 | 0 |
| Render | `SetFragmentTexture` | 541 | 427 | 56 | 48 | 45-84 | 55 | 46 | 8.9 | 1.0 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 463 | 403 | 58 | 52 | 50-78 | 56 | 51 | 7.7 | 1.0 | 0 | 0 |
| Render | `SetViewport` | 492 | 444 | 25 | 24 | 18-33 | 22 | 21 | 18.9 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 562 | 382 | 69 | 21 | 19-51 | 23 | 19 | 18.2 | 1.1 | 0 | 0 |
| Render | `SetCullMode` | 456 | 374 | 22 | 19 | 16-32 | 19 | 16 | 20.0 | 1.2 | 0 | 0 |
| Render | `SetBlendColor` | 542 | 408 | 27 | 22 | 18-39 | 25 | 23 | 19.0 | 0.9 | 0 | 0 |
| Render | `DrawPrimitives` | 505 | 409 | 29 | 29 | 19-43 | 22 | 21 | 13.9 | 1.4 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 594 | 474 | 66 | 58 | 55-99 | 69 | 62 | 8.2 | 0.9 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 721 | 620 | 80 | 68 | 59-126 | 74 | 66 | 9.1 | 1.0 | 0 | 0 |
| Compute | `SetComputePipelineState` | 408 | 370 | 60 | 53 | 50-86 | 55 | 50 | 7.0 | 1.1 | 0 | 0 |
| Compute | `SetBuffer` | 594 | 462 | 91 | 78 | 62-121 | 99 | 75 | 5.9 | 1.0 | 0 | 0 |
| Compute | `SetBytes` | 576 | 466 | 134 | 115 | 108-201 | 132 | 116 | 4.0 | 1.0 | 0 | 0 |
| Compute | `SetTexture` | 511 | 409 | 63 | 56 | 47-78 | 60 | 56 | 7.2 | 1.0 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 662 | 439 | 103 | 83 | 70-145 | 87 | 74 | 5.3 | 1.1 | 0 | 0 |
| Blit | `CopyFromBuffer` | 599 | 495 | 100 | 84 | 79-138 | 94 | 80 | 5.9 | 1.1 | 0 | 0 |
| Blit | `FillBuffer` | 655 | 511 | 70 | 58 | 54-106 | 68 | 57 | 8.8 | 1.0 | 0 | 0 |
| Getters | `Length` | 399 | 334 | 16 | 13 | 11-28 | 9 | 8 | 25.8 | 1.7 | 0 | 0 |
| Getters | `Contents` | 392 | 338 | 12 | 10 | 8-24 | 6 | 6 | 34.8 | 1.7 | 0 | 0 |
| Getters | `Width` | 407 | 352 | 8 | 6 | 5-18 | 3 | 3 | 61.5 | 2.1 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 395 | 362 | 9 | 7 | 5-19 | 3 | 3 | 50.8 | 2.1 | 0 | 0 |
| Strings | `SetLabel` | 614 | 479 | 113 | 96 | 83-163 | 76 | 65 | 5.0 | 1.5 | 0 | 0 |
| Strings | `GetLabel` | 518 | 438 | 112 | 97 | 89-144 | 107 | 90 | 4.5 | 1.1 | 40 | 40 |
| Objects | `CommandBuffer` | 16,885 | 14,968 | 858 | 738 | 673-1,235 | 787 | 691 | 20.3 | 1.1 | 1,940 | 0 |
| Objects | `RenderCommandEncoder` | 33,392 | 28,932 | 5,660 | 4,457 | 4,178-9,403 | 6,090 | 4,584 | 6.5 | 1.0 | 4,472 | 0 |
| Objects | `RenderPassDescriptor` | 20,381 | 18,270 | 393 | 378 | 296-642 | 315 | 281 | 48.3 | 1.3 | 772 | 0 |
| Objects | `NewBuffer` | 50,328 | 48,263 | 25,675 | 22,906 | 15,720-41,312 | 25,153 | 23,569 | 2.1 | 1.0 | 1,056 | 0 |
| Objects | `NewTexture` | 62,633 | 59,712 | 28,921 | 27,530 | 15,956-45,871 | 27,593 | 24,606 | 2.2 | 1.1 | 1,872 | 0 |
| Objects | `NewLibraryError` | 12,539 | 9,920 | 3,895 | 2,852 | 2,349-7,168 | 3,496 | 2,618 | 3.5 | 1.1 | 144 | 0 |
| Objects | `AddCompletedHandler` | 6,417 | 5,258 | 226 | 193 | 163-400 | 76 | 66 | 27.2 | 2.9 | 1,817 | 80 |

## macOS, .NET 10, no bundle

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | - | - | 58 | 56 | 53-67 | 55 | 54 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffer` | - | - | 69 | 66 | 61-89 | 62 | 62 | - | 1.1 | - | 0 |
| Render | `SetVertexBufferOffset` | - | - | 27 | 26 | 23-34 | 24 | 23 | - | 1.1 | - | 0 |
| Render | `SetVertexBytes` | - | - | 112 | 109 | 104-127 | 112 | 111 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffers` | - | - | 185 | 106 | 99-151 | 137 | 102 | - | 1.0 | - | 0 |
| Render | `SetFragmentBuffer` | - | - | 70 | 65 | 61-87 | 64 | 62 | - | 1.0 | - | 0 |
| Render | `SetFragmentTexture` | - | - | 55 | 50 | 47-76 | 49 | 47 | - | 1.1 | - | 0 |
| Render | `SetFragmentSamplerState` | - | - | 52 | 50 | 48-64 | 51 | 47 | - | 1.1 | - | 0 |
| Render | `SetViewport` | - | - | 25 | 23 | 22-30 | 22 | 21 | - | 1.1 | - | 0 |
| Render | `SetScissorRect` | - | - | 25 | 23 | 22-32 | 23 | 22 | - | 1.1 | - | 0 |
| Render | `SetCullMode` | - | - | 26 | 24 | 21-46 | 23 | 22 | - | 1.1 | - | 0 |
| Render | `SetBlendColor` | - | - | 30 | 28 | 24-43 | 26 | 24 | - | 1.1 | - | 0 |
| Render | `DrawPrimitives` | - | - | 24 | 22 | 19-33 | 19 | 17 | - | 1.3 | - | 0 |
| Render | `DrawIndexedPrimitives` | - | - | 61 | 59 | 54-74 | 56 | 54 | - | 1.1 | - | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | - | - | 66 | 63 | 58-92 | 62 | 58 | - | 1.1 | - | 0 |
| Compute | `SetComputePipelineState` | - | - | 55 | 53 | 49-63 | 52 | 50 | - | 1.1 | - | 0 |
| Compute | `SetBuffer` | - | - | 67 | 66 | 62-73 | 63 | 63 | - | 1.1 | - | 0 |
| Compute | `SetBytes` | - | - | 118 | 111 | 107-152 | 123 | 117 | - | 0.9 | - | 0 |
| Compute | `SetTexture` | - | - | 51 | 49 | 46-60 | 48 | 46 | - | 1.1 | - | 0 |
| Compute | `DispatchThreadgroups` | - | - | 72 | 69 | 65-84 | 70 | 65 | - | 1.1 | - | 0 |
| Blit | `CopyFromBuffer` | - | - | 87 | 84 | 80-107 | 84 | 81 | - | 1.0 | - | 0 |
| Blit | `FillBuffer` | - | - | 63 | 52 | 49-72 | 52 | 49 | - | 1.1 | - | 0 |
| Getters | `Length` | - | - | 12 | 11 | 10-15 | 7 | 7 | - | 1.6 | - | 0 |
| Getters | `Contents` | - | - | 8 | 7 | 7-9 | 5 | 5 | - | 1.4 | - | 0 |
| Getters | `Width` | - | - | 10 | 9 | 8-12 | 7 | 7 | - | 1.3 | - | 0 |
| Getters | `MaxThreadsPerThreadgroup` | - | - | 21 | 4 | 4-10 | 2 | 2 | - | 1.9 | - | 0 |
| Strings | `SetLabel` | - | - | 100 | 74 | 70-173 | 62 | 60 | - | 1.2 | - | 0 |
| Strings | `GetLabel` | - | - | 138 | 70 | 65-89 | 86 | 84 | - | 0.8 | - | 40 |
| Objects | `CommandBuffer` | - | - | 643 | 615 | 593-739 | 646 | 628 | - | 1.0 | - | 0 |
| Objects | `RenderCommandEncoder` | - | - | 4,494 | 4,258 | 4,040-5,567 | 4,662 | 4,250 | - | 1.0 | - | 0 |
| Objects | `RenderPassDescriptor` | - | - | 274 | 266 | 248-310 | 246 | 240 | - | 1.1 | - | 0 |
| Objects | `NewBuffer` | - | - | 23,756 | 21,752 | 15,575-33,865 | 23,196 | 21,934 | - | 1.0 | - | 0 |
| Objects | `NewTexture` | - | - | 28,424 | 27,227 | 20,557-41,788 | 28,437 | 28,568 | - | 1.0 | - | 0 |
| Objects | `NewLibraryError` | - | - | 3,675 | 3,023 | 2,450-6,218 | 3,460 | 2,706 | - | 1.1 | - | 0 |
| Objects | `AddCompletedHandler` | - | - | 159 | 133 | 101-310 | 84 | 70 | - | 1.9 | - | 88 |

## macOS, .NET 11, no bundle

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | - | - | 55 | 52 | 50-77 | 52 | 50 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffer` | - | - | 64 | 61 | 59-77 | 61 | 60 | - | 1.0 | - | 0 |
| Render | `SetVertexBufferOffset` | - | - | 25 | 24 | 22-29 | 24 | 23 | - | 1.0 | - | 0 |
| Render | `SetVertexBytes` | - | - | 123 | 106 | 102-146 | 113 | 106 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffers` | - | - | 102 | 100 | 96-109 | 101 | 99 | - | 1.0 | - | 0 |
| Render | `SetFragmentBuffer` | - | - | 64 | 62 | 60-69 | 68 | 61 | - | 1.0 | - | 0 |
| Render | `SetFragmentTexture` | - | - | 50 | 46 | 44-65 | 46 | 44 | - | 1.0 | - | 0 |
| Render | `SetFragmentSamplerState` | - | - | 50 | 48 | 46-58 | 48 | 47 | - | 1.0 | - | 0 |
| Render | `SetViewport` | - | - | 26 | 22 | 20-37 | 21 | 21 | - | 1.1 | - | 0 |
| Render | `SetScissorRect` | - | - | 25 | 23 | 21-31 | 22 | 22 | - | 1.1 | - | 0 |
| Render | `SetCullMode` | - | - | 22 | 20 | 19-29 | 21 | 20 | - | 1.0 | - | 0 |
| Render | `SetBlendColor` | - | - | 28 | 25 | 23-36 | 25 | 24 | - | 1.0 | - | 0 |
| Render | `DrawPrimitives` | - | - | 20 | 18 | 17-26 | 19 | 17 | - | 1.0 | - | 0 |
| Render | `DrawIndexedPrimitives` | - | - | 57 | 54 | 52-68 | 56 | 53 | - | 1.0 | - | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | - | - | 61 | 57 | 55-80 | 58 | 56 | - | 1.0 | - | 0 |
| Compute | `SetComputePipelineState` | - | - | 49 | 48 | 47-54 | 47 | 46 | - | 1.0 | - | 0 |
| Compute | `SetBuffer` | - | - | 63 | 61 | 58-70 | 60 | 59 | - | 1.0 | - | 0 |
| Compute | `SetBytes` | - | - | 108 | 106 | 104-115 | 110 | 107 | - | 1.0 | - | 0 |
| Compute | `SetTexture` | - | - | 48 | 46 | 44-56 | 46 | 45 | - | 1.0 | - | 0 |
| Compute | `DispatchThreadgroups` | - | - | 70 | 65 | 62-87 | 66 | 65 | - | 1.0 | - | 0 |
| Blit | `CopyFromBuffer` | - | - | 83 | 80 | 77-95 | 81 | 78 | - | 1.0 | - | 0 |
| Blit | `FillBuffer` | - | - | 52 | 50 | 48-56 | 48 | 47 | - | 1.1 | - | 0 |
| Getters | `Length` | - | - | 13 | 11 | 10-16 | 8 | 7 | - | 1.5 | - | 0 |
| Getters | `Contents` | - | - | 8 | 7 | 6-11 | 5 | 5 | - | 1.3 | - | 0 |
| Getters | `Width` | - | - | 10 | 9 | 8-13 | 8 | 8 | - | 1.1 | - | 0 |
| Getters | `MaxThreadsPerThreadgroup` | - | - | 4 | 4 | 3-6 | 3 | 3 | - | 1.5 | - | 0 |
| Strings | `SetLabel` | - | - | 78 | 72 | 67-98 | 64 | 63 | - | 1.1 | - | 0 |
| Strings | `GetLabel` | - | - | 81 | 71 | 65-84 | 89 | 88 | - | 0.8 | - | 40 |
| Objects | `CommandBuffer` | - | - | 624 | 613 | 589-697 | 633 | 615 | - | 1.0 | - | 0 |
| Objects | `RenderCommandEncoder` | - | - | 5,694 | 4,341 | 4,032-9,490 | 4,448 | 4,262 | - | 1.0 | - | 0 |
| Objects | `RenderPassDescriptor` | - | - | 257 | 254 | 242-283 | 238 | 237 | - | 1.1 | - | 0 |
| Objects | `NewBuffer` | - | - | 22,226 | 22,317 | 15,546-32,736 | 20,885 | 20,558 | - | 1.1 | - | 0 |
| Objects | `NewTexture` | - | - | 24,680 | 24,186 | 18,458-32,703 | 25,095 | 23,974 | - | 1.0 | - | 0 |
| Objects | `NewLibraryError` | - | - | 3,056 | 2,442 | 2,288-5,648 | 2,772 | 2,436 | - | 1.0 | - | 0 |
| Objects | `AddCompletedHandler` | - | - | 148 | 144 | 114-204 | 73 | 71 | - | 2.0 | - | 80 |

## macOS, .NET 10 NativeAOT

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | - | - | 54 | 52 | 50-60 | 53 | 52 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffer` | - | - | 67 | 62 | 59-70 | 61 | 61 | - | 1.0 | - | 0 |
| Render | `SetVertexBufferOffset` | - | - | 25 | 23 | 22-31 | 39 | 23 | - | 1.0 | - | 0 |
| Render | `SetVertexBytes` | - | - | 114 | 107 | 102-157 | 119 | 107 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffers` | - | - | 104 | 98 | 96-117 | 99 | 96 | - | 1.0 | - | 0 |
| Render | `SetFragmentBuffer` | - | - | 62 | 60 | 58-74 | 62 | 59 | - | 1.0 | - | 0 |
| Render | `SetFragmentTexture` | - | - | 48 | 45 | 44-59 | 48 | 45 | - | 1.0 | - | 0 |
| Render | `SetFragmentSamplerState` | - | - | 52 | 47 | 45-61 | 52 | 46 | - | 1.0 | - | 0 |
| Render | `SetViewport` | - | - | 21 | 20 | 19-26 | 21 | 20 | - | 1.0 | - | 0 |
| Render | `SetScissorRect` | - | - | 24 | 22 | 21-34 | 25 | 23 | - | 1.0 | - | 0 |
| Render | `SetCullMode` | - | - | 22 | 20 | 19-30 | 21 | 20 | - | 1.0 | - | 0 |
| Render | `SetBlendColor` | - | - | 25 | 23 | 22-27 | 25 | 23 | - | 1.0 | - | 0 |
| Render | `DrawPrimitives` | - | - | 23 | 21 | 20-31 | 18 | 17 | - | 1.2 | - | 0 |
| Render | `DrawIndexedPrimitives` | - | - | 61 | 57 | 55-75 | 57 | 54 | - | 1.1 | - | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | - | - | 69 | 61 | 58-74 | 60 | 56 | - | 1.1 | - | 0 |
| Compute | `SetComputePipelineState` | - | - | 58 | 57 | 48-73 | 56 | 55 | - | 1.0 | - | 0 |
| Compute | `SetBuffer` | - | - | 71 | 72 | 60-83 | 71 | 71 | - | 1.0 | - | 0 |
| Compute | `SetBytes` | - | - | 121 | 112 | 107-163 | 119 | 115 | - | 1.0 | - | 0 |
| Compute | `SetTexture` | - | - | 51 | 48 | 45-69 | 52 | 47 | - | 1.0 | - | 0 |
| Compute | `DispatchThreadgroups` | - | - | 75 | 70 | 66-85 | 68 | 65 | - | 1.1 | - | 0 |
| Blit | `CopyFromBuffer` | - | - | 130 | 86 | 80-320 | 94 | 82 | - | 1.0 | - | 0 |
| Blit | `FillBuffer` | - | - | 57 | 54 | 50-77 | 52 | 52 | - | 1.0 | - | 0 |
| Getters | `Length` | - | - | 12 | 12 | 11-14 | 8 | 7 | - | 1.7 | - | 0 |
| Getters | `Contents` | - | - | 8 | 8 | 7-11 | 6 | 5 | - | 1.5 | - | 0 |
| Getters | `Width` | - | - | 10 | 10 | 9-11 | 8 | 7 | - | 1.3 | - | 0 |
| Getters | `MaxThreadsPerThreadgroup` | - | - | 6 | 5 | 5-9 | 3 | 3 | - | 2.1 | - | 0 |
| Strings | `SetLabel` | - | - | 74 | 70 | 67-96 | 62 | 61 | - | 1.1 | - | 0 |
| Strings | `GetLabel` | - | - | 137 | 77 | 69-112 | 93 | 89 | - | 0.9 | - | 40 |
| Objects | `CommandBuffer` | - | - | 700 | 660 | 593-984 | 699 | 662 | - | 1.0 | - | 0 |
| Objects | `RenderCommandEncoder` | - | - | 5,376 | 4,639 | 4,128-8,825 | 7,570 | 4,542 | - | 1.0 | - | 0 |
| Objects | `RenderPassDescriptor` | - | - | 278 | 275 | 256-332 | 251 | 246 | - | 1.1 | - | 0 |
| Objects | `NewBuffer` | - | - | 25,660 | 25,306 | 17,729-36,536 | 25,247 | 25,158 | - | 1.0 | - | 0 |
| Objects | `NewTexture` | - | - | 27,499 | 26,758 | 19,671-37,540 | 25,581 | 25,179 | - | 1.1 | - | 0 |
| Objects | `NewLibraryError` | - | - | 4,384 | 2,463 | 2,265-7,567 | 3,354 | 2,484 | - | 1.0 | - | 0 |
| Objects | `AddCompletedHandler` | - | - | 126 | 118 | 96-177 | 72 | 71 | - | 1.7 | - | 72 |

## macOS, .NET 11 NativeAOT

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | - | - | 53 | 51 | 49-63 | 53 | 50 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffer` | - | - | 64 | 61 | 58-80 | 61 | 60 | - | 1.0 | - | 0 |
| Render | `SetVertexBufferOffset` | - | - | 23 | 23 | 21-28 | 25 | 23 | - | 1.0 | - | 0 |
| Render | `SetVertexBytes` | - | - | 114 | 104 | 101-163 | 128 | 105 | - | 1.0 | - | 0 |
| Render | `SetVertexBuffers` | - | - | 103 | 100 | 97-118 | 100 | 99 | - | 1.0 | - | 0 |
| Render | `SetFragmentBuffer` | - | - | 62 | 60 | 59-70 | 61 | 60 | - | 1.0 | - | 0 |
| Render | `SetFragmentTexture` | - | - | 45 | 44 | 43-49 | 44 | 43 | - | 1.0 | - | 0 |
| Render | `SetFragmentSamplerState` | - | - | 47 | 46 | 45-51 | 47 | 46 | - | 1.0 | - | 0 |
| Render | `SetViewport` | - | - | 20 | 20 | 19-23 | 20 | 20 | - | 1.0 | - | 0 |
| Render | `SetScissorRect` | - | - | 21 | 21 | 20-24 | 21 | 21 | - | 1.0 | - | 0 |
| Render | `SetCullMode` | - | - | 20 | 20 | 19-22 | 20 | 20 | - | 1.0 | - | 0 |
| Render | `SetBlendColor` | - | - | 24 | 23 | 22-27 | 23 | 23 | - | 1.0 | - | 0 |
| Render | `DrawPrimitives` | - | - | 21 | 21 | 20-23 | 17 | 17 | - | 1.2 | - | 0 |
| Render | `DrawIndexedPrimitives` | - | - | 57 | 55 | 53-66 | 52 | 51 | - | 1.1 | - | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | - | - | 58 | 57 | 56-63 | 54 | 53 | - | 1.1 | - | 0 |
| Compute | `SetComputePipelineState` | - | - | 47 | 46 | 46-50 | 46 | 46 | - | 1.0 | - | 0 |
| Compute | `SetBuffer` | - | - | 61 | 59 | 57-64 | 59 | 58 | - | 1.0 | - | 0 |
| Compute | `SetBytes` | - | - | 109 | 106 | 104-132 | 107 | 105 | - | 1.0 | - | 0 |
| Compute | `SetTexture` | - | - | 46 | 45 | 44-50 | 46 | 44 | - | 1.0 | - | 0 |
| Compute | `DispatchThreadgroups` | - | - | 76 | 68 | 64-119 | 69 | 63 | - | 1.1 | - | 0 |
| Blit | `CopyFromBuffer` | - | - | 85 | 83 | 80-98 | 82 | 80 | - | 1.0 | - | 0 |
| Blit | `FillBuffer` | - | - | 54 | 52 | 50-60 | 50 | 48 | - | 1.1 | - | 0 |
| Getters | `Length` | - | - | 12 | 12 | 11-13 | 7 | 7 | - | 1.7 | - | 0 |
| Getters | `Contents` | - | - | 8 | 8 | 7-8 | 5 | 5 | - | 1.4 | - | 0 |
| Getters | `Width` | - | - | 10 | 10 | 9-11 | 7 | 7 | - | 1.3 | - | 0 |
| Getters | `MaxThreadsPerThreadgroup` | - | - | 5 | 5 | 5-6 | 3 | 3 | - | 2.1 | - | 0 |
| Strings | `SetLabel` | - | - | 76 | 74 | 70-90 | 68 | 64 | - | 1.1 | - | 0 |
| Strings | `GetLabel` | - | - | 103 | 78 | 71-99 | 93 | 90 | - | 0.9 | - | 40 |
| Objects | `CommandBuffer` | - | - | 651 | 646 | 600-723 | 686 | 654 | - | 1.0 | - | 0 |
| Objects | `RenderCommandEncoder` | - | - | 4,788 | 4,269 | 4,062-7,861 | 5,021 | 4,245 | - | 1.0 | - | 0 |
| Objects | `RenderPassDescriptor` | - | - | 301 | 274 | 256-371 | 265 | 243 | - | 1.1 | - | 0 |
| Objects | `NewBuffer` | - | - | 26,665 | 26,606 | 16,830-37,208 | 24,603 | 23,927 | - | 1.1 | - | 0 |
| Objects | `NewTexture` | - | - | 29,104 | 28,967 | 20,397-40,948 | 30,434 | 30,449 | - | 1.0 | - | 0 |
| Objects | `NewLibraryError` | - | - | 3,086 | 2,592 | 2,334-5,754 | 3,153 | 2,619 | - | 1.0 | - | 0 |
| Objects | `AddCompletedHandler` | - | - | 129 | 127 | 106-163 | 77 | 75 | - | 1.7 | - | 72 |

## iPhone 15, .NET 10

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 259 | 253 | 33 | 32 | 27-49 | 31 | 29 | 8.0 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffer` | 223 | 220 | 15 | 15 | 13-20 | 13 | 13 | 14.8 | 1.2 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 222 | 226 | 9 | 8 | 7-14 | 6 | 6 | 26.6 | 1.4 | 0 | 0 |
| Render | `SetVertexBytes` | 265 | 273 | 21 | 21 | 19-25 | 21 | 21 | 13.0 | 1.0 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 47 | 46 | 44-52 | 32 | 31 | - | 1.5 | - | 0 |
| Render | `SetFragmentBuffer` | 292 | 294 | 21 | 21 | 17-24 | 17 | 17 | 14.1 | 1.2 | 0 | 0 |
| Render | `SetFragmentTexture` | 303 | 327 | 23 | 25 | 19-28 | 20 | 21 | 13.2 | 1.2 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 309 | 327 | 15 | 16 | 12-18 | 12 | 13 | 20.4 | 1.3 | 0 | 0 |
| Render | `SetViewport` | 383 | 389 | 38 | 38 | 34-47 | 34 | 34 | 10.4 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 364 | 372 | 19 | 19 | 17-21 | 15 | 15 | 19.7 | 1.2 | 0 | 0 |
| Render | `SetCullMode` | 343 | 345 | 20 | 20 | 18-23 | 17 | 16 | 17.0 | 1.2 | 0 | 0 |
| Render | `SetBlendColor` | 368 | 373 | 11 | 11 | 10-12 | 7 | 7 | 35.2 | 1.5 | 0 | 0 |
| Render | `DrawPrimitives` | 541 | 553 | 164 | 161 | 129-226 | 72 | 74 | 3.4 | 2.2 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 660 | 669 | 182 | 178 | 159-213 | 79 | 82 | 3.8 | 2.2 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 612 | 604 | 160 | 156 | 146-191 | 71 | 71 | 3.9 | 2.2 | 0 | 0 |
| Compute | `SetComputePipelineState` | 276 | 266 | 17 | 16 | 14-23 | 13 | 13 | 16.2 | 1.3 | 0 | 0 |
| Compute | `SetBuffer` | 194 | 194 | 13 | 13 | 11-14 | 11 | 11 | 15.5 | 1.2 | 0 | 0 |
| Compute | `SetBytes` | 160 | 160 | 10 | 10 | 9-11 | 8 | 8 | 15.7 | 1.2 | 0 | 0 |
| Compute | `SetTexture` | 146 | 146 | 11 | 11 | 10-11 | 9 | 9 | 13.3 | 1.2 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 1,209 | 1,366 | 576 | 693 | 146-973 | 368 | 376 | 2.0 | 1.8 | 0 | 0 |
| Blit | `CopyFromBuffer` | 772 | 710 | 340 | 325 | 229-563 | 267 | 258 | 2.2 | 1.3 | 0 | 0 |
| Blit | `FillBuffer` | 614 | 623 | 242 | 244 | 197-283 | 183 | 181 | 2.6 | 1.3 | 0 | 0 |
| Getters | `Length` | 207 | 209 | 57 | 56 | 48-76 | 4 | 4 | 3.7 | 15.7 | 0 | 0 |
| Getters | `Contents` | 154 | 154 | 41 | 40 | 36-46 | 6 | 6 | 3.8 | 7.0 | 0 | 0 |
| Getters | `Width` | 151 | 151 | 32 | 32 | 30-35 | 2 | 2 | 4.7 | 16.0 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 136 | 136 | 30 | 30 | 30-31 | 2 | 2 | 4.5 | 15.9 | 0 | 0 |
| Strings | `SetLabel` | 267 | 266 | 99 | 99 | 97-102 | 50 | 50 | 2.7 | 2.0 | 0 | 0 |
| Strings | `GetLabel` | 367 | 254 | 259 | 129 | 125-1,250 | 70 | 69 | 2.0 | 1.9 | 40 | 40 |
| Objects | `CommandBuffer` | 8,061 | 6,724 | 653 | 653 | 640-672 | 604 | 604 | 10.3 | 1.1 | 468 | 0 |
| Objects | `RenderCommandEncoder` | 48,352 | 49,688 | 11,703 | 11,880 | 4,005-21,031 | 13,192 | 13,485 | 4.2 | 0.9 | 328 | 0 |
| Objects | `RenderPassDescriptor` | 15,760 | 13,622 | 474 | 392 | 371-916 | 238 | 196 | 34.7 | 2.0 | 558 | 0 |
| Objects | `NewBuffer` | 5,116 | 4,080 | 1,705 | 1,696 | 1,677-1,764 | 1,630 | 1,629 | 2.4 | 1.0 | 296 | 0 |
| Objects | `NewTexture` | 11,845 | 11,054 | 6,318 | 6,262 | 6,111-6,701 | 6,191 | 6,136 | 1.8 | 1.0 | 304 | 0 |
| Objects | `NewLibraryError` | 9,012 | 8,099 | 4,450 | 4,407 | 4,359-4,589 | 4,351 | 4,315 | 1.8 | 1.0 | 233 | 0 |
| Objects | `AddCompletedHandler` | 6,320 | 4,000 | 689 | 240 | 236-3,503 | 42 | 40 | 16.7 | 6.1 | 864 | 152 |

## iPhone 15 with iOS 26, .NET 10

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 273 | 261 | 35 | 34 | 29-52 | 33 | 31 | 7.7 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffer` | 216 | 216 | 15 | 14 | 13-19 | 12 | 12 | 15.6 | 1.2 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 210 | 209 | 8 | 7 | 7-10 | 5 | 5 | 28.5 | 1.4 | 0 | 0 |
| Render | `SetVertexBytes` | 261 | 260 | 21 | 20 | 19-23 | 19 | 19 | 12.9 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 41 | 40 | 38-44 | 27 | 27 | - | 1.5 | - | 0 |
| Render | `SetFragmentBuffer` | 291 | 290 | 18 | 18 | 16-19 | 15 | 15 | 16.5 | 1.2 | 0 | 0 |
| Render | `SetFragmentTexture` | 321 | 324 | 26 | 26 | 24-29 | 23 | 23 | 12.5 | 1.1 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 304 | 305 | 14 | 14 | 13-16 | 12 | 11 | 22.3 | 1.2 | 0 | 0 |
| Render | `SetViewport` | 399 | 420 | 43 | 44 | 38-48 | 37 | 38 | 9.6 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 369 | 376 | 15 | 15 | 15-17 | 12 | 12 | 24.3 | 1.3 | 0 | 0 |
| Render | `SetCullMode` | 352 | 350 | 18 | 18 | 16-21 | 15 | 14 | 19.2 | 1.3 | 0 | 0 |
| Render | `SetBlendColor` | 382 | 384 | 12 | 12 | 11-14 | 9 | 9 | 32.9 | 1.3 | 0 | 0 |
| Render | `DrawPrimitives` | 519 | 529 | 145 | 143 | 113-183 | 65 | 67 | 3.7 | 2.1 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 627 | 655 | 168 | 167 | 148-197 | 71 | 74 | 3.9 | 2.3 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 603 | 598 | 151 | 148 | 147-164 | 67 | 65 | 4.0 | 2.3 | 0 | 0 |
| Compute | `SetComputePipelineState` | 290 | 285 | 14 | 13 | 11-17 | 10 | 9 | 21.1 | 1.4 | 0 | 0 |
| Compute | `SetBuffer` | 208 | 207 | 13 | 12 | 11-15 | 10 | 10 | 16.8 | 1.2 | 0 | 0 |
| Compute | `SetBytes` | 173 | 170 | 18 | 17 | 17-19 | 16 | 16 | 9.8 | 1.1 | 0 | 0 |
| Compute | `SetTexture` | 158 | 158 | 14 | 14 | 14-15 | 12 | 12 | 11.1 | 1.2 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 1,204 | 1,422 | 597 | 626 | 145-1,018 | 408 | 489 | 2.3 | 1.3 | 0 | 0 |
| Blit | `CopyFromBuffer` | 791 | 729 | 406 | 381 | 324-683 | 343 | 321 | 1.9 | 1.2 | 0 | 0 |
| Blit | `FillBuffer` | 627 | 636 | 299 | 295 | 277-339 | 248 | 244 | 2.2 | 1.2 | 0 | 0 |
| Getters | `Length` | 193 | 190 | 52 | 52 | 44-66 | 3 | 3 | 3.7 | 16.4 | 0 | 0 |
| Getters | `Contents` | 149 | 149 | 38 | 38 | 34-43 | 5 | 5 | 3.9 | 7.5 | 0 | 0 |
| Getters | `Width` | 150 | 150 | 31 | 31 | 29-33 | 2 | 2 | 4.9 | 15.9 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 141 | 141 | 30 | 30 | 30-31 | 2 | 2 | 4.7 | 14.8 | 0 | 0 |
| Strings | `SetLabel` | 268 | 267 | 94 | 93 | 91-99 | 43 | 42 | 2.9 | 2.2 | 0 | 0 |
| Strings | `GetLabel` | 388 | 252 | 242 | 126 | 124-834 | 69 | 68 | 2.0 | 1.9 | 40 | 40 |
| Objects | `CommandBuffer` | 9,144 | 7,598 | 639 | 637 | 624-665 | 583 | 580 | 11.9 | 1.1 | 468 | 0 |
| Objects | `RenderCommandEncoder` | 47,609 | 53,239 | 12,914 | 14,651 | 5,065-21,250 | 13,495 | 15,189 | 3.6 | 1.0 | 328 | 0 |
| Objects | `RenderPassDescriptor` | 19,954 | 17,906 | 451 | 384 | 374-798 | 228 | 198 | 46.6 | 1.9 | 571 | 0 |
| Objects | `NewBuffer` | 4,936 | 4,063 | 1,579 | 1,565 | 1,550-1,650 | 1,517 | 1,511 | 2.6 | 1.0 | 296 | 0 |
| Objects | `NewTexture` | 12,501 | 11,571 | 6,769 | 6,630 | 6,500-7,452 | 6,563 | 6,476 | 1.7 | 1.0 | 304 | 0 |
| Objects | `NewLibraryError` | 14,006 | 13,348 | 8,629 | 8,593 | 8,542-8,805 | 8,531 | 8,502 | 1.6 | 1.0 | 168 | 0 |
| Objects | `AddCompletedHandler` | 6,095 | 3,994 | 835 | 250 | 246-4,727 | 68 | 68 | 16.0 | 3.6 | 864 | 152 |
| Metal 4 | `SetAddress` | 133 | 132 | 4 | 4 | 4-4 | 2 | 2 | 33.7 | 1.8 | 0 | 0 |
| Metal 4 | `SetArgumentTexture` | 162 | 161 | 17 | 17 | 17-18 | 19 | 19 | 9.6 | 0.9 | 0 | 0 |
| Metal 4 | `SetRenderPipelineState4` | 146 | 145 | 19 | 19 | 19-20 | 18 | 18 | 7.6 | 1.1 | 0 | 0 |
| Metal 4 | `SetViewport4` | 165 | 164 | 19 | 19 | 19-21 | 18 | 18 | 8.6 | 1.1 | 0 | 0 |
| Metal 4 | `DrawPrimitives4` | 149 | 149 | 46 | 45 | 45-47 | 21 | 21 | 3.3 | 2.2 | 0 | 0 |

## iPhone 17, .NET 10

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 223 | 209 | 37 | 35 | 35-46 | 35 | 33 | 5.9 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffer` | 182 | 186 | 11 | 10 | 10-11 | 9 | 9 | 18.0 | 1.1 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 147 | 160 | 5 | 5 | 4-6 | 3 | 4 | 31.4 | 1.4 | 0 | 0 |
| Render | `SetVertexBytes` | 136 | 131 | 6 | 6 | 6-6 | 5 | 5 | 23.5 | 1.2 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 19 | 18 | 17-25 | 13 | 12 | - | 1.5 | - | 0 |
| Render | `SetFragmentBuffer` | 162 | 165 | 10 | 10 | 9-10 | 8 | 8 | 17.0 | 1.2 | 0 | 0 |
| Render | `SetFragmentTexture` | 142 | 142 | 11 | 11 | 10-12 | 9 | 9 | 13.4 | 1.1 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 131 | 136 | 6 | 6 | 6-6 | 5 | 5 | 22.1 | 1.3 | 0 | 0 |
| Render | `SetViewport` | 168 | 168 | 15 | 15 | 14-15 | 13 | 13 | 11.6 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 150 | 151 | 8 | 8 | 7-9 | 6 | 6 | 19.6 | 1.3 | 0 | 0 |
| Render | `SetCullMode` | 133 | 133 | 7 | 7 | 7-8 | 6 | 6 | 18.1 | 1.3 | 0 | 0 |
| Render | `SetBlendColor` | 153 | 153 | 5 | 5 | 5-5 | 4 | 4 | 31.3 | 1.4 | 0 | 0 |
| Render | `DrawPrimitives` | 223 | 216 | 85 | 82 | 71-107 | 39 | 38 | 2.6 | 2.2 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 419 | 418 | 144 | 147 | 122-171 | 72 | 72 | 2.9 | 2.0 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 630 | 635 | 194 | 199 | 181-218 | 102 | 102 | 3.2 | 1.9 | 0 | 0 |
| Compute | `SetComputePipelineState` | 302 | 305 | 19 | 18 | 14-25 | 15 | 14 | 17.0 | 1.3 | 0 | 0 |
| Compute | `SetBuffer` | 189 | 187 | 11 | 10 | 9-14 | 9 | 8 | 18.0 | 1.3 | 0 | 0 |
| Compute | `SetBytes` | 146 | 147 | 10 | 9 | 9-11 | 9 | 8 | 15.5 | 1.1 | 0 | 0 |
| Compute | `SetTexture` | 118 | 118 | 9 | 9 | 9-10 | 8 | 8 | 12.8 | 1.2 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 220 | 218 | 134 | 133 | 132-142 | 105 | 104 | 1.6 | 1.3 | 0 | 0 |
| Blit | `CopyFromBuffer` | 263 | 264 | 166 | 166 | 164-169 | 147 | 146 | 1.6 | 1.1 | 0 | 0 |
| Blit | `FillBuffer` | 265 | 265 | 167 | 167 | 164-172 | 148 | 148 | 1.6 | 1.1 | 0 | 0 |
| Getters | `Length` | 78 | 78 | 26 | 26 | 26-27 | 1 | 1 | 3.0 | 17.8 | 0 | 0 |
| Getters | `Contents` | 80 | 80 | 26 | 26 | 26-27 | 3 | 3 | 3.0 | 9.0 | 0 | 0 |
| Getters | `Width` | 99 | 98 | 26 | 26 | 26-27 | 1 | 1 | 3.7 | 17.8 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 96 | 96 | 28 | 28 | 28-29 | 1 | 1 | 3.4 | 19.4 | 0 | 0 |
| Strings | `SetLabel` | 205 | 205 | 74 | 75 | 72-77 | 27 | 26 | 2.8 | 2.9 | 0 | 0 |
| Strings | `GetLabel` | 265 | 188 | 245 | 112 | 109-791 | 50 | 49 | 1.7 | 2.3 | 40 | 40 |
| Objects | `CommandBuffer` | 6,718 | 5,457 | 489 | 489 | 470-515 | 443 | 444 | 11.2 | 1.1 | 475 | 0 |
| Objects | `RenderCommandEncoder` | 31,391 | 36,796 | 9,577 | 11,628 | 3,542-14,166 | 9,435 | 11,516 | 3.2 | 1.0 | 328 | 0 |
| Objects | `RenderPassDescriptor` | 17,187 | 14,993 | 381 | 301 | 289-827 | 158 | 128 | 49.9 | 2.4 | 548 | 0 |
| Objects | `NewBuffer` | 4,239 | 3,033 | 1,189 | 1,182 | 1,162-1,254 | 1,130 | 1,121 | 2.6 | 1.1 | 296 | 0 |
| Objects | `NewTexture` | 9,483 | 8,574 | 5,160 | 5,159 | 4,946-5,526 | 5,063 | 5,009 | 1.7 | 1.0 | 304 | 0 |
| Objects | `NewLibraryError` | 9,766 | 8,980 | 5,613 | 5,591 | 5,562-5,720 | 5,546 | 5,540 | 1.6 | 1.0 | 299 | 0 |
| Objects | `AddCompletedHandler` | 4,748 | 2,835 | 617 | 205 | 194-3,195 | 42 | 42 | 13.9 | 4.9 | 864 | 152 |
| Metal 4 | `SetAddress` | 97 | 96 | 3 | 3 | 3-3 | 2 | 2 | 36.3 | 1.5 | 0 | 0 |
| Metal 4 | `SetArgumentTexture` | 114 | 114 | 11 | 11 | 11-11 | 10 | 10 | 10.2 | 1.1 | 0 | 0 |
| Metal 4 | `SetRenderPipelineState4` | 107 | 107 | 18 | 18 | 18-19 | 17 | 17 | 5.8 | 1.1 | 0 | 0 |
| Metal 4 | `SetViewport4` | 121 | 119 | 13 | 12 | 12-13 | 11 | 12 | 9.6 | 1.1 | 0 | 0 |
| Metal 4 | `DrawPrimitives4` | 112 | 112 | 44 | 44 | 44-45 | 21 | 21 | 2.5 | 2.1 | 0 | 0 |

## iPhone 12, .NET 11

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 503 | 482 | 32 | 28 | 26-44 | 27 | 26 | 17.1 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffer` | 433 | 440 | 11 | 11 | 11-11 | 9 | 9 | 41.5 | 1.2 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 372 | 370 | 6 | 6 | 5-6 | 4 | 4 | 65.8 | 1.4 | 0 | 0 |
| Render | `SetVertexBytes` | 412 | 410 | 9 | 8 | 8-9 | 7 | 7 | 48.3 | 1.3 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 24 | 23 | 22-25 | 21 | 18 | - | 1.3 | - | 0 |
| Render | `SetFragmentBuffer` | 439 | 444 | 11 | 11 | 11-12 | 9 | 9 | 39.5 | 1.2 | 0 | 0 |
| Render | `SetFragmentTexture` | 404 | 402 | 16 | 16 | 15-16 | 13 | 13 | 25.6 | 1.2 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 396 | 397 | 7 | 7 | 7-7 | 6 | 6 | 55.7 | 1.2 | 0 | 0 |
| Render | `SetViewport` | 407 | 408 | 21 | 20 | 20-21 | 19 | 19 | 19.9 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 393 | 390 | 12 | 12 | 12-13 | 10 | 10 | 32.5 | 1.2 | 0 | 0 |
| Render | `SetCullMode` | 363 | 357 | 5 | 4 | 4-5 | 3 | 3 | 79.6 | 1.4 | 0 | 0 |
| Render | `SetBlendColor` | 414 | 415 | 10 | 10 | 10-11 | 8 | 8 | 40.8 | 1.2 | 0 | 0 |
| Render | `DrawPrimitives` | 516 | 518 | 38 | 38 | 35-42 | 32 | 32 | 13.6 | 1.2 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 667 | 674 | 45 | 46 | 41-48 | 39 | 40 | 14.6 | 1.2 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 803 | 796 | 43 | 42 | 41-47 | 37 | 37 | 18.8 | 1.2 | 0 | 0 |
| Compute | `SetComputePipelineState` | 397 | 378 | 8 | 8 | 8-10 | 6 | 6 | 47.1 | 1.4 | 0 | 0 |
| Compute | `SetBuffer` | 381 | 381 | 11 | 11 | 11-12 | 9 | 9 | 34.6 | 1.2 | 0 | 0 |
| Compute | `SetBytes` | 385 | 380 | 9 | 9 | 9-9 | 7 | 7 | 43.9 | 1.2 | 0 | 0 |
| Compute | `SetTexture` | 364 | 363 | 12 | 12 | 12-12 | 10 | 10 | 30.5 | 1.2 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 2,389 | 2,790 | 514 | 610 | 118-839 | 501 | 597 | 4.6 | 1.0 | 0 | 0 |
| Blit | `CopyFromBuffer` | 1,265 | 1,074 | 353 | 327 | 264-554 | 342 | 313 | 3.3 | 1.0 | 0 | 0 |
| Blit | `FillBuffer` | 752 | 740 | 231 | 228 | 219-253 | 224 | 221 | 3.3 | 1.0 | 0 | 0 |
| Getters | `Length` | 306 | 299 | 7 | 7 | 7-9 | 2 | 2 | 41.6 | 3.3 | 0 | 0 |
| Getters | `Contents` | 297 | 297 | 9 | 9 | 9-10 | 5 | 5 | 31.9 | 2.1 | 0 | 0 |
| Getters | `Width` | 328 | 328 | 7 | 7 | 7-7 | 2 | 2 | 47.0 | 3.3 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 344 | 344 | 7 | 7 | 7-7 | 2 | 2 | 52.0 | 3.1 | 0 | 0 |
| Strings | `SetLabel` | 419 | 419 | 117 | 116 | 114-121 | 102 | 102 | 3.6 | 1.1 | 0 | 0 |
| Strings | `GetLabel` | 394 | 391 | 170 | 93 | 91-101 | 147 | 145 | 4.2 | 0.6 | 40 | 40 |
| Objects | `CommandBuffer` | 10,894 | 10,564 | 957 | 957 | 949-977 | 990 | 989 | 11.0 | 1.0 | 1,773 | 0 |
| Objects | `RenderCommandEncoder` | 73,853 | 78,511 | 12,908 | 13,421 | 6,351-18,897 | 14,905 | 16,078 | 5.8 | 0.8 | 4,313 | 0 |
| Objects | `RenderPassDescriptor` | 15,390 | 11,841 | 369 | 315 | 305-707 | 329 | 275 | 37.6 | 1.1 | 488 | 0 |
| Objects | `NewBuffer` | 9,425 | 8,230 | 2,578 | 2,431 | 2,393-2,613 | 2,416 | 2,408 | 3.4 | 1.0 | 776 | 0 |
| Objects | `NewTexture` | 19,449 | 18,441 | 8,308 | 8,143 | 7,794-9,452 | 8,132 | 7,992 | 2.3 | 1.0 | 1,689 | 0 |
| Objects | `NewLibraryError` | 7,958 | 7,902 | 2,941 | 2,920 | 2,902-3,026 | 2,909 | 2,903 | 2.7 | 1.0 | 144 | 0 |
| Objects | `AddCompletedHandler` | 4,641 | 4,375 | 127 | 126 | 123-136 | 90 | 89 | 34.8 | 1.4 | 1,745 | 80 |

## iPhone 15, .NET 11

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 399 | 381 | 31 | 29 | 25-42 | 27 | 25 | 13.1 | 1.2 | 0 | 0 |
| Render | `SetVertexBuffer` | 367 | 362 | 14 | 12 | 12-21 | 12 | 11 | 29.0 | 1.2 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 334 | 335 | 10 | 10 | 9-14 | 8 | 8 | 34.7 | 1.3 | 0 | 0 |
| Render | `SetVertexBytes` | 367 | 365 | 24 | 24 | 21-30 | 17 | 17 | 15.2 | 1.4 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 28 | 28 | 27-32 | 24 | 23 | - | 1.2 | - | 0 |
| Render | `SetFragmentBuffer` | 415 | 413 | 17 | 16 | 15-21 | 14 | 13 | 25.2 | 1.2 | 0 | 0 |
| Render | `SetFragmentTexture` | 382 | 382 | 16 | 16 | 15-20 | 14 | 14 | 24.4 | 1.2 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 371 | 373 | 10 | 9 | 9-13 | 8 | 7 | 40.8 | 1.2 | 0 | 0 |
| Render | `SetViewport` | 403 | 396 | 25 | 24 | 23-28 | 23 | 22 | 16.5 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 377 | 374 | 13 | 12 | 11-17 | 10 | 10 | 30.5 | 1.3 | 0 | 0 |
| Render | `SetCullMode` | 358 | 355 | 13 | 13 | 12-15 | 10 | 10 | 28.3 | 1.3 | 0 | 0 |
| Render | `SetBlendColor` | 385 | 379 | 7 | 6 | 6-9 | 4 | 4 | 62.2 | 1.6 | 0 | 0 |
| Render | `DrawPrimitives` | 479 | 482 | 46 | 47 | 41-53 | 40 | 41 | 10.3 | 1.1 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 667 | 688 | 54 | 55 | 49-58 | 47 | 48 | 12.5 | 1.2 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 730 | 739 | 50 | 50 | 45-54 | 43 | 43 | 14.7 | 1.2 | 0 | 0 |
| Compute | `SetComputePipelineState` | 344 | 342 | 11 | 11 | 10-14 | 9 | 9 | 30.1 | 1.3 | 0 | 0 |
| Compute | `SetBuffer` | 275 | 271 | 10 | 10 | 9-10 | 8 | 8 | 28.3 | 1.2 | 0 | 0 |
| Compute | `SetBytes` | 263 | 263 | 9 | 9 | 9-10 | 8 | 8 | 28.7 | 1.2 | 0 | 0 |
| Compute | `SetTexture` | 259 | 259 | 11 | 10 | 10-11 | 9 | 9 | 24.7 | 1.1 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 1,581 | 1,745 | 335 | 382 | 91-624 | 352 | 402 | 4.6 | 1.0 | 0 | 0 |
| Blit | `CopyFromBuffer` | 983 | 893 | 234 | 208 | 170-411 | 223 | 200 | 4.3 | 1.0 | 0 | 0 |
| Blit | `FillBuffer` | 686 | 683 | 145 | 145 | 138-156 | 138 | 137 | 4.7 | 1.1 | 0 | 0 |
| Getters | `Length` | 279 | 277 | 9 | 9 | 7-10 | 3 | 3 | 32.1 | 3.4 | 0 | 0 |
| Getters | `Contents` | 216 | 215 | 9 | 9 | 8-10 | 4 | 5 | 24.5 | 2.0 | 0 | 0 |
| Getters | `Width` | 227 | 226 | 6 | 6 | 6-7 | 2 | 2 | 36.4 | 3.1 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 253 | 250 | 6 | 6 | 6-6 | 2 | 2 | 42.8 | 3.0 | 0 | 0 |
| Strings | `SetLabel` | 291 | 290 | 59 | 59 | 57-62 | 50 | 50 | 4.9 | 1.2 | 0 | 0 |
| Strings | `GetLabel` | 289 | 288 | 66 | 65 | 58-77 | 71 | 69 | 4.4 | 0.9 | 40 | 40 |
| Objects | `CommandBuffer` | 8,965 | 8,483 | 592 | 590 | 574-629 | 604 | 601 | 14.4 | 1.0 | 1,773 | 0 |
| Objects | `RenderCommandEncoder` | 60,761 | 66,328 | 10,555 | 11,184 | 4,072-18,407 | 12,122 | 13,110 | 5.9 | 0.9 | 4,312 | 0 |
| Objects | `RenderPassDescriptor` | 14,577 | 10,841 | 272 | 216 | 208-584 | 246 | 194 | 50.2 | 1.1 | 501 | 0 |
| Objects | `NewBuffer` | 5,907 | 5,704 | 1,642 | 1,643 | 1,615-1,677 | 1,634 | 1,634 | 3.5 | 1.0 | 776 | 0 |
| Objects | `NewTexture` | 13,998 | 13,120 | 6,307 | 6,250 | 6,059-6,757 | 6,248 | 6,196 | 2.1 | 1.0 | 1,688 | 0 |
| Objects | `NewLibraryError` | 8,773 | 8,726 | 4,321 | 4,288 | 4,256-4,507 | 4,293 | 4,271 | 2.0 | 1.0 | 144 | 0 |
| Objects | `AddCompletedHandler` | 3,771 | 3,547 | 71 | 70 | 68-80 | 39 | 38 | 50.7 | 1.8 | 1,745 | 80 |

## iPhone 17, .NET 11

| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Render | `SetRenderPipelineState` | 315 | 319 | 32 | 31 | 30-37 | 31 | 29 | 10.4 | 1.1 | 0 | 0 |
| Render | `SetVertexBuffer` | 242 | 251 | 9 | 9 | 8-10 | 8 | 8 | 27.0 | 1.2 | 0 | 0 |
| Render | `SetVertexBufferOffset` | 176 | 174 | 4 | 4 | 3-4 | 3 | 3 | 45.9 | 1.5 | 0 | 0 |
| Render | `SetVertexBytes` | 188 | 188 | 5 | 5 | 5-6 | 4 | 4 | 35.2 | 1.2 | 0 | 0 |
| Render | `SetVertexBuffers` | - | - | 15 | 14 | 13-18 | 12 | 11 | - | 1.2 | - | 0 |
| Render | `SetFragmentBuffer` | 224 | 222 | 8 | 8 | 8-8 | 6 | 7 | 28.0 | 1.2 | 0 | 0 |
| Render | `SetFragmentTexture` | 211 | 211 | 10 | 10 | 10-10 | 9 | 9 | 21.4 | 1.2 | 0 | 0 |
| Render | `SetFragmentSamplerState` | 206 | 206 | 6 | 6 | 5-6 | 4 | 4 | 36.5 | 1.3 | 0 | 0 |
| Render | `SetViewport` | 229 | 229 | 13 | 13 | 13-14 | 12 | 12 | 17.5 | 1.1 | 0 | 0 |
| Render | `SetScissorRect` | 217 | 219 | 7 | 7 | 7-8 | 6 | 6 | 29.7 | 1.2 | 0 | 0 |
| Render | `SetCullMode` | 192 | 192 | 7 | 7 | 7-8 | 6 | 6 | 26.7 | 1.2 | 0 | 0 |
| Render | `SetBlendColor` | 220 | 216 | 4 | 4 | 4-5 | 3 | 3 | 50.1 | 1.3 | 0 | 0 |
| Render | `DrawPrimitives` | 271 | 253 | 36 | 34 | 29-49 | 31 | 28 | 7.5 | 1.2 | 0 | 0 |
| Render | `DrawIndexedPrimitives` | 512 | 512 | 62 | 62 | 56-67 | 52 | 53 | 8.3 | 1.2 | 0 | 0 |
| Render | `DrawIndexedPrimitivesInstanced` | 667 | 654 | 70 | 70 | 64-76 | 61 | 61 | 9.4 | 1.1 | 0 | 0 |
| Compute | `SetComputePipelineState` | 287 | 259 | 10 | 9 | 8-16 | 8 | 7 | 27.4 | 1.3 | 0 | 0 |
| Compute | `SetBuffer` | 203 | 204 | 7 | 7 | 6-8 | 6 | 6 | 29.1 | 1.2 | 0 | 0 |
| Compute | `SetBytes` | 181 | 180 | 8 | 8 | 8-9 | 7 | 7 | 21.9 | 1.2 | 0 | 0 |
| Compute | `SetTexture` | 175 | 175 | 9 | 9 | 8-9 | 8 | 8 | 20.0 | 1.1 | 0 | 0 |
| Compute | `DispatchThreadgroups` | 304 | 299 | 108 | 107 | 106-115 | 104 | 103 | 2.8 | 1.0 | 0 | 0 |
| Blit | `CopyFromBuffer` | 353 | 350 | 152 | 151 | 150-153 | 148 | 149 | 2.3 | 1.0 | 0 | 0 |
| Blit | `FillBuffer` | 343 | 343 | 151 | 151 | 150-153 | 148 | 148 | 2.3 | 1.0 | 0 | 0 |
| Getters | `Length` | 132 | 132 | 5 | 5 | 5-5 | 1 | 1 | 25.4 | 3.5 | 0 | 0 |
| Getters | `Contents` | 135 | 134 | 6 | 6 | 6-6 | 3 | 3 | 21.5 | 2.1 | 0 | 0 |
| Getters | `Width` | 158 | 158 | 5 | 5 | 5-6 | 1 | 1 | 31.0 | 3.6 | 0 | 0 |
| Getters | `MaxThreadsPerThreadgroup` | 172 | 172 | 5 | 5 | 5-6 | 1 | 1 | 32.1 | 3.7 | 0 | 0 |
| Strings | `SetLabel` | 197 | 196 | 36 | 36 | 33-37 | 29 | 30 | 5.5 | 1.2 | 0 | 0 |
| Strings | `GetLabel` | 245 | 182 | 48 | 41 | 38-44 | 49 | 49 | 4.5 | 0.8 | 40 | 40 |
| Objects | `CommandBuffer` | 6,613 | 6,399 | 460 | 459 | 438-497 | 462 | 462 | 13.9 | 1.0 | 1,799 | 0 |
| Objects | `RenderCommandEncoder` | 36,629 | 46,208 | 8,681 | 9,331 | 3,453-13,404 | 8,875 | 9,708 | 5.0 | 1.0 | 4,312 | 0 |
| Objects | `RenderPassDescriptor` | 15,262 | 11,847 | 185 | 151 | 143-377 | 163 | 132 | 78.4 | 1.1 | 514 | 0 |
| Objects | `NewBuffer` | 4,213 | 3,712 | 1,141 | 1,139 | 1,126-1,165 | 1,137 | 1,134 | 3.3 | 1.0 | 776 | 0 |
| Objects | `NewTexture` | 9,907 | 9,710 | 5,190 | 5,146 | 5,016-5,497 | 5,189 | 5,116 | 1.9 | 1.0 | 1,688 | 0 |
| Objects | `NewLibraryError` | 9,876 | 9,770 | 5,850 | 5,789 | 5,685-6,094 | 5,776 | 5,762 | 1.7 | 1.0 | 144 | 0 |
| Objects | `AddCompletedHandler` | 2,604 | 2,448 | 78 | 59 | 52-65 | 38 | 38 | 41.8 | 1.6 | 1,746 | 80 |
| Metal 4 | `SetAddress` | 158 | 158 | 2 | 2 | 2-2 | 2 | 2 | 73.3 | 1.4 | 0 | 0 |
| Metal 4 | `SetArgumentTexture` | 179 | 178 | 10 | 10 | 10-11 | 10 | 10 | 17.0 | 1.0 | 0 | 0 |
| Metal 4 | `SetRenderPipelineState4` | 184 | 183 | 20 | 20 | 19-20 | 18 | 18 | 9.3 | 1.1 | 0 | 0 |
| Metal 4 | `SetViewport4` | 187 | 187 | 13 | 13 | 12-13 | 12 | 12 | 14.7 | 1.1 | 0 | 0 |
| Metal 4 | `DrawPrimitives4` | 185 | 184 | 25 | 25 | 25-26 | 21 | 21 | 7.3 | 1.2 | 0 | 0 |
