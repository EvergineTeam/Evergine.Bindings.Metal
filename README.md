# Evergine.Bindings.Metal

This repository contains low-level bindings for [Metal](https://developer.apple.com/metal/), Metal 4 and MetalFX, to be used in [Evergine](https://evergine.com/).
They are generated from [metal-cpp](https://github.com/apple/metal-cpp), Apple's official C++ interface to Metal, at the tag
that [`binding.yml`](https://github.com/EvergineTeam/Evergine.Bindings.Metal/blob/main/binding.yml) records.

[![CI](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/CI.yml/badge.svg)](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/CI.yml)
[![CD](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/CD.yml/badge.svg)](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/CD.yml)
[![Test](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/test.yml/badge.svg)](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/test.yml)
[![Examples](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/examples.yml/badge.svg)](https://github.com/EvergineTeam/Evergine.Bindings.Metal/actions/workflows/examples.yml)
[![Nuget](https://img.shields.io/nuget/v/Evergine.Bindings.Metal?logo=nuget)](https://www.nuget.org/packages/Evergine.Bindings.Metal)

[The overview](https://github.com/EvergineTeam/Evergine.Bindings.Metal/blob/main/OVERVIEW.md)
sums up what it covers, what it costs and what has been tested.

## Purpose

metal-cpp has no library to call from C#: each of its functions is an inlined `objc_msgSend`. The generator reads classes,
signatures and selectors from its headers and writes C# that sends the same messages directly:

- **No native binary** to build, sign or ship.
- **Plain `net10.0`**, without the Apple workloads. It works in a console application, and with NativeAOT.
- **Handles are structs** that hold a pointer, so a call allocates no managed memory. Only the overloads that take an
  `Action` do.

## Features

- **All the methods** of Metal, Metal 4, MetalFX, `CAMetalLayer` and `CAMetalDisplayLink` in the SDK 27.3: see
  [the coverage](https://github.com/EvergineTeam/Evergine.Bindings.Metal/blob/main/Coverage/COVERAGE.md), which also says
  what has been executed and what has only been checked against the SDK.
- **Speed close to C++**: a call takes, on average, between 7 and 18 times less than with the binding of .NET for iOS and
  macOS. See [the results](https://github.com/EvergineTeam/Evergine.Bindings.Metal/blob/main/Benchmarks/RESULTS.md).
- **C# conventions**: properties, indexers, `out NSError`, spans in place of a pointer and a count, and `Action` in place
  of a block.

## Supported platforms

- [x] macOS ARM64
- [x] iOS ARM64, tested in iOS 17 and 26, with .NET 10 and .NET 11
- [ ] macOS x64: the code for it is there, but it has never been executed

## Usage

```csharp
using Evergine.Bindings.Metal;

ObjC.ReportExceptions();
using var pool = AutoreleasePool.Push();

var device = MTL.CreateSystemDefaultDevice();
var library = device.NewLibrary("kernel void nothing() { }", default, out var error);
if (library.IsNull)
{
    throw new InvalidOperationException(error.ToString());
}

var queue = device.NewCommandQueue();
var commands = queue.CommandBuffer();
commands.AddCompletedHandler(c => Console.WriteLine(c.Status));
commands.Commit();
commands.WaitUntilCompleted();

queue.Release();
library.Release();
device.Release();
```

[`Examples/`](https://github.com/EvergineTeam/Evergine.Bindings.Metal/tree/main/Examples) has a triangle, the same with
Metal 4, a computation, and the window of an iPhone. In a Mac: `dotnet run --project Examples/Console`.

## Usage notes

**Memory is managed by hand, as in metal-cpp.** What comes from a method that starts with `New`, `Alloc`, `Copy` or `Init`,
and from `MTL.CreateSystemDefaultDevice`, is yours: call `Release()`. Everything else belongs to the autorelease pool, so
each frame needs one: `using var pool = AutoreleasePool.Push();`. To keep an object beyond its pool, call `Retain()`.

**The objects that a handler receives are only valid while it runs**, unless it calls `Retain()`. Handlers run in a thread
of Metal.

**A handle that comes from an indexer needs a variable** before its properties are set, or C# gives the error CS1612:

```csharp
var color = descriptor.ColorAttachments[0];
color.PixelFormat = MTLPixelFormat.BGRA8Unorm;
```

**An exception of Objective-C ends the process**, because only native code can catch it. `ObjC.ReportExceptions()` adds its
reason and the C# stack; it is meant for debugging. The setters of the encoders only give the reason. The
validation of Metal (`MTL_DEBUG_LAYER=1`) finds most of the mistakes before.

**An empty object can end the process too.** Some classes are only meant to be received from Metal, such as
`MTLSharedEventHandle`, and fail when an empty one is asked for its properties. Some descriptors do not take a null label.

**Not everything exists in every system.** Ask before: `device.SupportsFamily(MTLGPUFamily.Metal4)`, or
`ObjC.RespondsTo(handle, selector)` for one method.

**The window comes from elsewhere.** This binding has no UIKit or AppKit. `new CAMetalLayer(pointer)` takes the layer of any
library. `CAMetalDisplayLink` does not keep its delegate alive, and `AddToRunLoop` takes the pointer of an `NSRunLoop`.

## Repository layout

```
binding.yml                    Manifest read by the Evergine.Bindings toolbox
MetalGen/                      Generator; Apple's headers, unmodified, in Headers/metal-cpp
Evergine.Bindings.Metal/       The binding: Generated/ is written by MetalGen, Runtime/ by hand
Coverage/                      What the SDK declares, compared with this binding and with .NET for iOS and macOS
Benchmarks/                    What a call costs, against .NET for iOS and macOS and against C++
Examples/                      Console and iOS examples, which also check the memory
Tests/                         Of the generator, in any system, and of the binding, in a Mac
```

`CD.yml` looks for a new tag of metal-cpp each month. It publishes the binding for it only if the generator understands it and
the tests pass, which compare its signatures with Apple's SDK.

To generate it again, in any system: `dotnet run --project MetalGen`. Do not edit `Generated/`: correct the generator.

## License

MIT. metal-cpp is distributed under the Apache License 2.0; see `THIRD-PARTY-LICENSE-metal-cpp.txt`.
