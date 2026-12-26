# How the binding should reach Metal

The measurements that chose the design, before the generator existed, with calls written by hand. What the generated binding costs is in [RESULTS.md](../../RESULTS.md). Measured on 26 December 2026. The raw data is in this folder and the tables come from its `summarize.py`. The code of the variants is in the history of `Benchmarks/Shared`, up to commit `e4c37ff`.

## Variants

| Id | How the call reaches Metal |
|---|---|
| A | The Metal binding of .NET for iOS and macOS, as the reference |
| **C** | **Function pointer to `objc_msgSend` and cached selectors: the design of this binding** |
| D | As C, but through `DllImport` |
| E | A C wrapper compiled over metal-cpp |
| F | The same loop in C++ with metal-cpp |
| G | As C, without the GC transition in the calls that only set state |

## A frame of 5,000 draws

Milliseconds of CPU to encode and commit it, with 8 calls per draw. Median of five passes of 40 frames.

| | A | C | D | E | F | G | A / C | C / F |
|---|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 24.47 | 3.08 | 18.61 | 2.96 | 2.52 | 2.76 | 7.9 | 1.2 |
| macOS, .NET 11 | 20.07 | 2.31 | 15.45 | 2.45 | 2.31 | 2.30 | 8.7 | 1.0 |
| macOS, .NET 10, no bundle | - | 2.50 | 2.94 | 2.51 | 2.49 | 2.52 | - | 1.0 |
| macOS, .NET 11, no bundle | - | 2.73 | 3.12 | 2.81 | 2.67 | 2.63 | - | 1.0 |
| macOS, .NET 10 NativeAOT | - | 2.81 | 2.99 | 2.90 | 2.50 | 2.48 | - | 1.1 |
| macOS, .NET 11 NativeAOT | - | 2.52 | 2.88 | 2.67 | 2.36 | 2.43 | - | 1.1 |
| iPhone 15, .NET 10 | 8.15 | 2.00 | 7.75 | 1.90 | 0.94 | 1.18 | 4.1 | 2.1 |
| iPhone 17, .NET 10 | 6.60 | 2.02 | 6.24 | 1.90 | 0.87 | 1.08 | 3.3 | 2.3 |
| iPhone 12, .NET 11 | 18.58 | 1.65 | 13.63 | 1.60 | 1.36 | 1.51 | 11.3 | 1.2 |
| iPhone 15, .NET 11 | 13.43 | 1.09 | 9.92 | 1.08 | 0.94 | 1.01 | 12.3 | 1.2 |
| iPhone 17, .NET 11 | 9.39 | 0.93 | 6.86 | 0.94 | 0.80 | 0.85 | 10.1 | 1.2 |

## One `setVertexBuffer:offset:atIndex:`

Nanoseconds, including what Metal does.

| | A | C | D | E | F | G | A / C | C / F |
|---|---|---|---|---|---|---|---|---|
| macOS, .NET 10 | 523 | 64 | 372 | 63 | 61 | 61 | 8.1 | 1.1 |
| macOS, .NET 11 | 398 | 54 | 313 | 58 | 54 | 54 | 7.4 | 1.0 |
| macOS, .NET 10, no bundle | - | 61 | 67 | 59 | 57 | 56 | - | 1.1 |
| macOS, .NET 11, no bundle | - | 62 | 72 | 64 | 60 | 62 | - | 1.0 |
| macOS, .NET 10 NativeAOT | - | 65 | 75 | 67 | 64 | 59 | - | 1.0 |
| macOS, .NET 11 NativeAOT | - | 60 | 68 | 63 | 56 | 56 | - | 1.1 |
| iPhone 15, .NET 10 | 304 | 67 | 312 | 66 | 17 | 21 | 4.6 | 3.9 |
| iPhone 17, .NET 10 | 190 | 51 | 181 | 49 | 10 | 12 | 3.7 | 5.3 |
| iPhone 12, .NET 11 | 527 | 16 | 369 | 16 | 11 | 11 | 32.5 | 1.5 |
| iPhone 15, .NET 11 | 458 | 19 | 325 | 19 | 14 | 15 | 24.6 | 1.3 |
| iPhone 17, .NET 11 | 220 | 9 | 155 | 9 | 7 | 7 | 23.5 | 1.4 |

## Reading

- **The design works.** On macOS and on iOS with .NET 11, C stays within 25 % of C++ for the whole frame, and allocates nothing.
- **It needs neither the Apple workloads nor an application bundle on macOS.** The rows without A are a plain `net10.0` console program.
- **Most of the cost of A is not the selector.** On CoreCLR, .NET for iOS and macOS routes every `objc_msgSend` made through `DllImport` to a trampoline that catches Objective-C exceptions, and that reads the signature of the method each time. D pays for it only inside an application, where that trampoline is installed: 2.9 ms in the console, 18.6 ms in the bundle. A function pointer does not go through it.
- **iOS with .NET 10 (Mono) is the weak spot.** The transition to native code costs about 30 ns there, so a call from C takes 4 to 5 times what it takes in C++, although it is still 3 to 4 times faster than A. Leaving out the transition (G) brings the setters back to 1.2 times C++.
- **A C wrapper (E) gains nothing** over C.

## Limits

- The Mac is a GitHub Actions virtual machine with a paravirtualized GPU: compare the variants with each other, not with a real Mac. The iPhones are real devices.
- Only CPU time is measured. A game that is limited by the GPU will not notice it.
- 5,000 draws with 8 calls each is a heavy frame, chosen to make the difference visible.
- Calls made through a function pointer do not turn Objective-C exceptions into .NET ones: an invalid call ends the process.
- The applications are built with the dynamic registrar, because the image has Xcode 26. Repeating it with Xcode 27 and the default registrar gives the same result: on the iPhone 15, A takes 8.1 ms with .NET 10 and 13.4 ms with .NET 11 (`default-registrar/`).
