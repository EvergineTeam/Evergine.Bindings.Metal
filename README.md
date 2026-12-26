# Evergine.Bindings.Metal

**Experimental.** Low-level C# bindings for [Metal](https://developer.apple.com/metal/), to be used in [Evergine](https://evergine.com/).

The binding is generated from [metal-cpp](https://github.com/apple/metal-cpp), Apple's official C++ interface to Metal, at tag [`release/metal-cpp_macOS27.0.1_iOS27.0.1`](https://github.com/apple/metal-cpp/tree/release/metal-cpp_macOS27.0.1_iOS27.0.1).

## How it works

metal-cpp is header-only: each function is an inlined `objc_msgSend`, so there is no library to call from C#. The headers are used as the specification instead. The generator reads classes, signatures and selectors from them and emits C# that sends the same messages directly:

- no native binary to build, sign or ship;
- plain `net10.0`, without the Apple workloads;
- handles are structs that hold a pointer, so nothing is allocated per call.

## Status

| Part | State |
|---|---|
| `Benchmarks/` | Done: see [the results](Benchmarks/RESULTS.md) |
| Generator and package | Not started |

## Layout

- `MetalGen/Headers/metal-cpp`: Apple's headers, unmodified.
- `MetalGen/Headers/stubs`: minimal system headers, so that metal-cpp can be parsed without Xcode.
- `Examples/`: a triangle, the same with Metal 4, and a computation, in the `Console` or in an `iOS` application that also draws in its window. In a Mac: `dotnet run --project Examples/Console`.
- `Benchmarks/`: `Native` (C++ reference), `Shared` (the variants), `Console` (plain .NET), `Mac` and `iOS` (applications).

## License

MIT. metal-cpp is distributed under the Apache License 2.0; see `THIRD-PARTY-LICENSE-metal-cpp.txt`.
