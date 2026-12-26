#!/usr/bin/env bash
# Builds the native reference: a dylib for macOS and a static library for iOS devices.
set -euo pipefail
cd "$(dirname "$0")"
flags=(-std=c++17 -O2 -fno-objc-arc -fvisibility=hidden -I../../MetalGen/Headers/metal-cpp)
mkdir -p bin
xcrun -sdk macosx clang++ "${flags[@]}" -target arm64-apple-macos14 -dynamiclib bench.cpp -o bin/libmetalbench.dylib \
    -install_name @rpath/libmetalbench.dylib -framework Foundation -framework Metal -framework QuartzCore
xcrun -sdk iphoneos clang++ "${flags[@]}" -target arm64-apple-ios15.0 -c bench.cpp -o bin/bench-ios.o
xcrun -sdk iphoneos ar rcs bin/libmetalbench.a bin/bench-ios.o
ls -la bin
