# Overview

What this binding covers and what it costs, next to the one of .NET for iOS and macOS, made by Microsoft. 26 December 2026.

- **Coverage: every method of Metal, Metal 4 and MetalFX in the SDK 27.3**, the latest one. Microsoft's binding lacks 42, all of `MTLIO`.
- **Time: a call takes between 7 and 18 times less** than with Microsoft's binding, and no measured call is slower. On macOS, and on iOS with .NET 11, it stays close to C++.
- **Independence: nothing of the Microsoft workloads is needed** to call Metal. A console application in plain `net10.0` draws with it.

## Coverage

A method is a class and a selector. Apple is the SDK 27.3, and Microsoft is .NET for iOS and macOS 27.3.11109. Everything is listed in [COVERAGE.md](Coverage/COVERAGE.md).

### macOS

| | Apple | Microsoft | This binding |
|---|---|---|---|
| Metal | 1,904 | 1,862 (97.8 %) | 1,904 (100.0 %) |
| Metal 4 | 628 | 628 (100.0 %) | 628 (100.0 %) |
| MetalFX | 391 | 391 (100.0 %) | 391 (100.0 %) |
| `CAMetalLayer` and `CAMetalDisplayLink` | 45 | 45 (100.0 %) | 45 (100.0 %) |
| **All the methods** | 2,968 | 2,926 (98.6 %) | 2,968 (100.0 %) |
| C functions | 8 | 8 (100.0 %) | 8 (100.0 %) |
| Constants | 35 | 30 (85.7 %) | 35 (100.0 %) |
| Structs | 43 | 26 (60.5 %) | 42 (97.7 %) |
| Enum values | 911 | 911 (100.0 %) | 911 (100.0 %) |

### iOS

| | Apple | Microsoft | This binding |
|---|---|---|---|
| Metal | 1,884 | 1,842 (97.8 %) | 1,884 (100.0 %) |
| Metal 4 | 628 | 628 (100.0 %) | 628 (100.0 %) |
| MetalFX | 391 | 391 (100.0 %) | 391 (100.0 %) |
| `CAMetalLayer` and `CAMetalDisplayLink` | 43 | 43 (100.0 %) | 43 (100.0 %) |
| **All the methods** | 2,946 | 2,904 (98.6 %) | 2,946 (100.0 %) |
| C functions | 6 | 6 (100.0 %) | 6 (100.0 %) |
| Constants | 32 | 30 (93.8 %) | 32 (100.0 %) |
| Structs | 43 | 25 (58.1 %) | 42 (97.7 %) |
| Enum values | 910 | 910 (100.0 %) | 910 (100.0 %) |

- **Only here:** `MTLIO`, which loads resources from disk straight to the GPU, and 17 structs on macOS and 18 on iOS, mostly of ray tracing and counters.
- **Only in Microsoft's:** no method. The struct is `MTLCoordinate2D`, another name of `MTLSamplePosition`, which is here. Out of the table, Microsoft also has UIKit, AppKit and the rest of the system, which this binding does not try to cover.

## Mean time per call

Nanoseconds of CPU, with what Metal does included. "Times faster" is the geometric mean of the ratio of each call: the plain means are dominated by the few slow calls, such as creating a buffer, where nearly all the time is Metal's. Method and limits in [RESULTS.md](Benchmarks/RESULTS.md); each call in [CALLS.md](Benchmarks/CALLS.md).

### Every call

| | Microsoft | This binding | C++ | Times faster |
|---|---|---|---|---|
| macOS, .NET 10 | 6,392 | 1,977 | 1,898 | **10.1** |
| macOS, .NET 11 | 6,386 | 1,981 | 1,914 | **10.1** |
| iPhone 12, .NET 11 | 4,593 | 880 | 922 | **18.4** |
| iPhone 15, .NET 11 | 3,786 | 735 | 775 | **15.6** |
| iPhone 17, .NET 11 | 2,378 | 576 | 576 | **14.2** |
| iPhone 15, .NET 10 | 3,361 | 837 | 813 | **7.2** |
| iPhone 15 with iOS 26, .NET 10 | 3,202 | 883 | 837 | **7.6** |
| iPhone 17, .NET 10 | 2,292 | 631 | 583 | **7.1** |

### Only the calls of an encoder

The ones that a game makes thousands of times per frame.

| | Microsoft | This binding | C++ | Times faster |
|---|---|---|---|---|
| macOS, .NET 10 | 600 | 76 | 68 | **9.0** |
| macOS, .NET 11 | 563 | 69 | 65 | **8.8** |
| iPhone 12, .NET 11 | 593 | 67 | 63 | **24.1** |
| iPhone 15, .NET 11 | 496 | 52 | 49 | **18.6** |
| iPhone 17, .NET 11 | 254 | 30 | 28 | **16.1** |
| iPhone 15, .NET 10 | 406 | 92 | 61 | **9.7** |
| iPhone 15 with iOS 26, .NET 10 | 359 | 83 | 58 | **9.7** |
| iPhone 17, .NET 10 | 194 | 44 | 31 | **9.3** |

### By area

Microsoft / this binding.

| | Render | Compute | Blit | Getters | Strings | Objects | Metal 4 |
|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 604 / 65 | 568 / 100 | 654 / 96 | 443 / 14 | 609 / 121 | 28,821 / 9,330 | - |
| macOS, .NET 11 | 559 / 60 | 550 / 90 | 627 / 85 | 398 / 11 | 566 / 113 | 28,939 / 9,375 | - |
| iPhone 12, .NET 11 | 466 / 19 | 783 / 111 | 1,009 / 292 | 319 / 8 | 406 / 143 | 20,230 / 4,027 | - |
| iPhone 15, .NET 11 | 431 / 24 | 544 / 75 | 835 / 189 | 244 / 7 | 290 / 63 | 16,679 / 3,394 | - |
| iPhone 17, .NET 11 | 276 / 20 | 230 / 29 | 348 / 151 | 149 / 5 | 221 / 42 | 12,158 / 3,083 | 178 / 14 |
| iPhone 15, .NET 10 | 367 / 52 | 397 / 125 | 693 / 291 | 162 / 40 | 317 / 179 | 14,924 / 3,713 | - |
| iPhone 15 with iOS 26, .NET 10 | 366 / 49 | 406 / 131 | 709 / 353 | 158 / 38 | 328 / 168 | 16,321 / 4,545 | 151 / 21 |
| iPhone 17, .NET 10 | 214 / 39 | 195 / 36 | 264 / 167 | 88 / 27 | 235 / 160 | 11,933 / 3,290 | 110 / 18 |

### A frame of 5,000 draws

Milliseconds of CPU to encode it. This binding allocates no managed memory.

| | Microsoft | This binding | C++ | Times faster |
|---|---|---|---|---|
| macOS, .NET 10 | 25.03 | 3.51 | 3.07 | **7.6** |
| macOS, .NET 11 | 23.23 | 3.28 | 2.64 | **8.2** |
| iPhone 12, .NET 11 | 18.00 | 1.45 | 1.40 | **12.4** |
| iPhone 15, .NET 11 | 13.41 | 0.97 | 0.95 | **13.8** |
| iPhone 17, .NET 11 | 9.19 | 0.82 | 0.80 | **11.2** |
| iPhone 15, .NET 10 | 8.04 | 1.24 | 0.95 | **6.4** |
| iPhone 15 with iOS 26, .NET 10 | 8.20 | 1.23 | 0.95 | **6.6** |
| iPhone 17, .NET 10 | 6.20 | 1.02 | 0.83 | **6.1** |

The Mac is a virtual machine of GitHub Actions: compare its columns with each other, not with a real Mac. The iPhones are real.

## What has been tested

| | How |
|---|---|
| The signature of every method | Compared with the headers of the SDK 27.3, on every change |
| 1,635 of the 2,968 methods (55 %) | Called by the tests in macOS 26.7.3, arm64 |
| Triangle, Metal 4 triangle and computation | Every pixel and number compared. Mac, except Metal 4; iPhone 12 with iOS 17, except Metal 4; iPhone 17 with iOS 26 |
| Drawing in a window | iPhone 12 and 17 |
| NativeAOT | Mac |
| Memory | No leak in 10,000 frames, on Mac, iPhone 12 and iPhone 17 |

## What has not

- **The other 1,333 methods have not been called by the tests.** The examples and the benchmarks call some of them, mostly of compute, blit and Metal 4. For the rest only the signature has been checked: mainly the scalers of MetalFX, the indirect commands, `MTLArgumentEncoder` and `MTLIO`.
- Metal 4 with the validation of Metal, because the Mac of GitHub Actions does not have Metal 4.
- Drawing in a window on macOS, macOS on x64, and iOS 18.
- The effect in a real game. Only the CPU time of the calls is measured: a game that is limited by the GPU will not notice it.
