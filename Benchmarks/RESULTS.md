# What a Metal call costs from .NET

The generated binding, through its public API, against the one of .NET for iOS and macOS and against C++. Measured on 26 December 2026. Raw data in `results/`; `python Benchmarks/summarize.py` writes these tables and [the one of each call](CALLS.md).

| Id | How the call reaches Metal |
|---|---|
| A | The Metal binding of .NET for iOS and macOS, made by Microsoft |
| **N** | **This binding** |
| F | The same loop in C++ with metal-cpp, the reference |

- There are 35 calls, and 5 more where the device has Metal 4: the ones with iOS 26. The iPhones 12 and 15 have iOS 17 unless the row says otherwise, and the Mac is a virtual machine that does not have it.
- Each time is the average of five passes of 20 samples, with up to 5,000 calls per sample. It includes what Metal does and the release of what the call leaves in the autorelease pool.
- "A / N" is how many times faster this binding is, and "N / F" how far it is from C++. They come from the medians, because an interruption of the machine moves the means. For several calls they are the geometric mean of the ratios, so a slow call does not hide the others.

<!-- tables -->

## Every call

| | Calls | A, mean ns | N, mean ns | F, mean ns | A / N | Worst A / N | N / F | Worst N / F |
|---|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 34 | 6,392 | 1,977 | 1,898 | 10.1 | 1.8 (`NewBuffer`) | 1.2 | 2.9 (`Width`) |
| macOS, .NET 11 | 34 | 6,386 | 1,981 | 1,914 | 10.1 | 2.1 (`NewBuffer`) | 1.2 | 2.9 (`AddCompletedHandler`) |
| macOS, .NET 10, no bundle | 35 | - | 1,803 | 1,777 | - | - | 1.1 | 1.9 (`AddCompletedHandler`) |
| macOS, .NET 11, no bundle | 35 | - | 1,661 | 1,586 | - | - | 1.1 | 2.0 (`AddCompletedHandler`) |
| macOS, .NET 10 NativeAOT | 35 | - | 1,874 | 1,835 | - | - | 1.1 | 2.1 (`MaxThreadsPerThreadgroup`) |
| macOS, .NET 11 NativeAOT | 35 | - | 1,890 | 1,875 | - | - | 1.1 | 2.1 (`MaxThreadsPerThreadgroup`) |
| iPhone 15, .NET 10 | 34 | 3,361 | 837 | 813 | 7.2 | 1.8 (`NewTexture`) | 1.8 | 16.0 (`Width`) |
| iPhone 15 with iOS 26, .NET 10 | 39 | 3,202 | 883 | 837 | 7.6 | 1.6 (`NewLibraryError`) | 1.7 | 16.4 (`Length`) |
| iPhone 17, .NET 10 | 39 | 2,292 | 631 | 583 | 7.1 | 1.6 (`FillBuffer`) | 1.8 | 19.4 (`MaxThreadsPerThreadgroup`) |
| iPhone 12, .NET 11 | 34 | 4,593 | 880 | 922 | 18.4 | 2.3 (`NewTexture`) | 1.3 | 3.3 (`Width`) |
| iPhone 15, .NET 11 | 34 | 3,786 | 735 | 775 | 15.6 | 2.0 (`NewLibraryError`) | 1.3 | 3.4 (`Length`) |
| iPhone 17, .NET 11 | 39 | 2,378 | 576 | 576 | 14.2 | 1.7 (`NewLibraryError`) | 1.3 | 3.7 (`MaxThreadsPerThreadgroup`) |

## Only the calls of an encoder: Render, Compute, Blit and Metal 4

| | Calls | A, mean ns | N, mean ns | F, mean ns | A / N | Worst A / N | N / F | Worst N / F |
|---|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 21 | 600 | 76 | 68 | 9.0 | 4.3 (`SetBytes`) | 1.1 | 1.6 (`SetCullMode`) |
| macOS, .NET 11 | 21 | 563 | 69 | 65 | 8.8 | 4.0 (`SetBytes`) | 1.0 | 1.4 (`DrawPrimitives`) |
| macOS, .NET 10, no bundle | 22 | - | 64 | 58 | - | - | 1.1 | 1.3 (`DrawPrimitives`) |
| macOS, .NET 11, no bundle | 22 | - | 57 | 54 | - | - | 1.0 | 1.1 (`SetViewport`) |
| macOS, .NET 10 NativeAOT | 22 | - | 61 | 58 | - | - | 1.0 | 1.2 (`DrawPrimitives`) |
| macOS, .NET 11 NativeAOT | 22 | - | 55 | 54 | - | - | 1.0 | 1.2 (`DrawPrimitives`) |
| iPhone 15, .NET 10 | 21 | 406 | 92 | 61 | 9.7 | 2.0 (`DispatchThreadgroups`) | 1.4 | 2.2 (`DrawIndexedPrimitivesInstanced`) |
| iPhone 15 with iOS 26, .NET 10 | 26 | 359 | 83 | 58 | 9.7 | 1.9 (`CopyFromBuffer`) | 1.3 | 2.3 (`DrawIndexedPrimitivesInstanced`) |
| iPhone 17, .NET 10 | 26 | 194 | 44 | 31 | 9.3 | 1.6 (`FillBuffer`) | 1.3 | 2.2 (`DrawPrimitives`) |
| iPhone 12, .NET 11 | 21 | 593 | 67 | 63 | 24.1 | 3.3 (`FillBuffer`) | 1.2 | 1.4 (`SetComputePipelineState`) |
| iPhone 15, .NET 11 | 21 | 496 | 52 | 49 | 18.6 | 4.3 (`CopyFromBuffer`) | 1.2 | 1.6 (`SetBlendColor`) |
| iPhone 17, .NET 11 | 26 | 254 | 30 | 28 | 16.1 | 2.3 (`FillBuffer`) | 1.2 | 1.5 (`SetVertexBufferOffset`) |

## Mean by area

A against N, in nanoseconds.

| | Render | Compute | Blit | Getters | Strings | Objects | Metal 4 |
|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 604 / 65 | 568 / 100 | 654 / 96 | 443 / 14 | 609 / 121 | 28,821 / 9,330 | - |
| macOS, .NET 11 | 559 / 60 | 550 / 90 | 627 / 85 | 398 / 11 | 566 / 113 | 28,939 / 9,375 | - |
| iPhone 15, .NET 10 | 367 / 52 | 397 / 125 | 693 / 291 | 162 / 40 | 317 / 179 | 14,924 / 3,713 | - |
| iPhone 15 with iOS 26, .NET 10 | 366 / 49 | 406 / 131 | 709 / 353 | 158 / 38 | 328 / 168 | 16,321 / 4,545 | 151 / 21 |
| iPhone 17, .NET 10 | 214 / 39 | 195 / 36 | 264 / 167 | 88 / 27 | 235 / 160 | 11,933 / 3,290 | 110 / 18 |
| iPhone 12, .NET 11 | 466 / 19 | 783 / 111 | 1,009 / 292 | 319 / 8 | 406 / 143 | 20,230 / 4,027 | - |
| iPhone 15, .NET 11 | 431 / 24 | 544 / 75 | 835 / 189 | 244 / 7 | 290 / 63 | 16,679 / 3,394 | - |
| iPhone 17, .NET 11 | 276 / 20 | 230 / 29 | 348 / 151 | 149 / 5 | 221 / 42 | 12,158 / 3,083 | 178 / 14 |

## A frame of 5,000 draws

| | A, mean ms | A, median | N, mean ms | N, median | F, mean ms | F, median | A / N | N / F | A, managed bytes | N, managed bytes |
|---|---|---|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 25.03 | 24.38 | 3.51 | 3.19 | 3.07 | 2.91 | 7.6 | 1.1 | 6,312 | 0 |
| macOS, .NET 11 | 23.23 | 22.63 | 3.28 | 2.77 | 2.64 | 2.37 | 8.2 | 1.2 | 6,360 | 0 |
| macOS, .NET 10, no bundle | - | - | 2.50 | 2.38 | 2.38 | 2.31 | - | 1.0 | - | 0 |
| macOS, .NET 11, no bundle | - | - | 2.55 | 2.19 | 2.47 | 2.17 | - | 1.0 | - | 0 |
| macOS, .NET 10 NativeAOT | - | - | 2.25 | 2.21 | 2.21 | 2.18 | - | 1.0 | - | 0 |
| macOS, .NET 11 NativeAOT | - | - | 2.29 | 2.23 | 2.29 | 2.17 | - | 1.0 | - | 0 |
| iPhone 15, .NET 10 | 8.04 | 8.00 | 1.24 | 1.24 | 0.95 | 0.95 | 6.4 | 1.3 | 744 | 0 |
| iPhone 15 with iOS 26, .NET 10 | 8.20 | 8.14 | 1.23 | 1.23 | 0.95 | 0.95 | 6.6 | 1.3 | 744 | 0 |
| iPhone 17, .NET 10 | 6.20 | 6.18 | 1.02 | 1.01 | 0.83 | 0.83 | 6.1 | 1.2 | 744 | 0 |
| iPhone 12, .NET 11 | 18.00 | 18.00 | 1.45 | 1.45 | 1.40 | 1.39 | 12.4 | 1.0 | 6,072 | 0 |
| iPhone 15, .NET 11 | 13.41 | 13.37 | 0.97 | 0.97 | 0.95 | 0.95 | 13.8 | 1.0 | 6,072 | 0 |
| iPhone 17, .NET 11 | 9.19 | 9.13 | 0.82 | 0.81 | 0.80 | 0.80 | 11.2 | 1.0 | 6,072 | 0 |

<!-- end of the tables -->

## Reading

- **No call is slower than with Microsoft's binding, on any device.** The one that gains least is creating a buffer or a texture, or failing to open a file, where nearly all the time is Metal's.
- **The setters stay within 1.8 times C++ everywhere**, and the whole frame within 1.3. With .NET 11 on iOS, the frame takes the same as in C++.
- **Nothing is allocated when encoding.** Only a string that is read and a block allocate managed memory.
- **iOS with .NET 10 (Mono) is the weak spot**: the GC transition adds 25 to 50 ns to a getter and 20 to 100 to a draw. The setters do not have it. A draw takes about twice what it takes in C++, although it is still 2.5 to 4 times faster than with Microsoft's binding.

## Further than twice C++

They stay in the tables, and this is why:

| Calls | Where | Why |
|---|---|---|
| `Length`, `Contents`, `Width`, `MaxThreadsPerThreadgroup` | Everywhere | They return a value that is already there: 1 to 8 ns in C++, so the GC transition shows. 4 to 16 ns with this binding, and 26 to 56 with .NET 10 on iOS |
| `AddCompletedHandler` | Mac application, iOS with .NET 10 | It creates a block that holds a .NET delegate: 72 to 152 managed bytes, and 0.2 to 0.3 microseconds |
| Draws, labels and `RenderPassDescriptor` | iOS with .NET 10 | The GC transition of Mono, once per message |

## A call that Microsoft's binding cannot make

`IMTLRenderCommandEncoder.SetVertexBuffers (IMTLBuffer[], IntPtr, NSRange)` turns the array into an `NSArray`, and `setVertexBuffers:offsets:withRange:` expects a C array of objects. The process ends with a segmentation fault: a program that sets one buffer and then an array of two prints the first and dies in the second, on macOS with .NET 10 and with .NET 11. It has no column A for that reason, and it does not count in the averages of the rows that have A.

## Limits

- The Mac is a GitHub Actions virtual machine with a paravirtualized GPU: compare the columns with each other, not with a real Mac. The iPhones are real devices.
- Only CPU time is measured. A game that is limited by the GPU will not notice it.
- The Metal 4 commands are encoded, not committed.
- The applications are built with the dynamic registrar. With the default one the result was the same in [the measurements that chose the design](results/design/README.md).
