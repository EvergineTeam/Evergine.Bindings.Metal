using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;
using Xunit;
using Xunit.Abstractions;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac with Metal.
/// </summary>
public unsafe class LayerTests(ITestOutputHelper output)
{
    [Fact]
    public void TheLayerKeepsWhatItIsGiven()
    {
        using var pool = AutoreleasePool.Push();
        var layer = CAMetalLayer.Layer();
        var properties = NSDictionary.Dictionary((NSObject)(NSString)"default", (NSObject)(NSString)"mode");

        layer.PresentsWithTransaction = true;
        layer.DeveloperHUDProperties = properties;

        Assert.True(layer.PresentsWithTransaction);
        Assert.Equal("default", ((NSString)layer.DeveloperHUDProperties[(NSString)"mode"]).ToString());
        Assert.True(layer.EDRMetadata.IsNull);
        output.WriteLine($"preferred device {layer.PreferredDevice}");
    }

    [Fact]
    public void TheDelegateCallsBackAndDoesNotLeak()
    {
        var captured = CallBack();
        for (var i = 0; i < 100 && captured.IsAlive; i++)
        {
            Thread.Sleep(20);
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        Assert.False(captured.IsAlive);
    }

    [Fact]
    public void Experiment()
    {
        using var pool = AutoreleasePool.Push();
        var layer = CAMetalLayer.Layer();
        layer.Device = MTL.CreateSystemDefaultDevice();
        layer.PixelFormat = MTLPixelFormat.BGRA8Unorm;
        layer.DrawableSize = new CGSize(64, 32);

        var link = CAMetalDisplayLink.Alloc().Init(layer);
        output.WriteLine($"link {link}, latency {link.PreferredFrameLatency}, paused {link.Paused}, range {link.PreferredFrameRateRange.Minimum} {link.PreferredFrameRateRange.Maximum} {link.PreferredFrameRateRange.Preferred}");
        link.PreferredFrameRateRange = new CAFrameRateRange(30, 60, 60);
        link.PreferredFrameLatency = 2;
        output.WriteLine($"latency {link.PreferredFrameLatency}, range {link.PreferredFrameRateRange.Minimum} {link.PreferredFrameRateRange.Maximum} {link.PreferredFrameRateRange.Preferred}");

        var frames = new List<string>();
        var target = CAMetalDisplayLinkDelegate.New((sender, update) => frames.Add($"{sender == link} {update.TargetTimestamp:0.000} {update.TargetPresentationTimestamp:0.000} {update.Drawable.Texture.Width}x{update.Drawable.Texture.Height}"));
        link.Delegate = target;
        output.WriteLine($"same delegate {link.Delegate == target}");
        var runLoop = ((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(ObjC.Class("NSRunLoop"u8), ObjC.Selector("currentRunLoop"u8));
        link.AddToRunLoop(runLoop, "kCFRunLoopDefaultMode");
        CFRunLoopRunInMode(((NSString)"kCFRunLoopDefaultMode").Handle, 1, 0);
        output.WriteLine($"{frames.Count} frames: {string.Join(" | ", frames.Take(5))}");
        link.Invalidate();
        link.Release();
        target.Release();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CallBack()
    {
        using var pool = AutoreleasePool.Push();
        var received = new List<(CAMetalDisplayLink Link, CAMetalDisplayLinkUpdate Update)>();
        var target = CAMetalDisplayLinkDelegate.New((link, update) => received.Add((link, update)));

        target.MetalDisplayLink(new(1), new(2));
        target.MetalDisplayLink(new(3), new(4));
        target.Release();

        Assert.Equal([(new(1), new(2)), (new(3), new(4))], received);
        return new WeakReference(received);
    }

    [DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
    private static extern int CFRunLoopRunInMode(nint mode, double seconds, byte returnAfterSourceHandled);
}
