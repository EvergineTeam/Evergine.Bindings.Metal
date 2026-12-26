using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;
using Xunit;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac with Metal.
/// </summary>
public unsafe class LayerTests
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
        Assert.False(layer.PreferredDevice.IsNull);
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
    public void TheDisplayLinkAsksForFrames()
    {
        using var pool = AutoreleasePool.Push();
        var layer = CAMetalLayer.Layer();
        layer.Device = MTL.CreateSystemDefaultDevice();
        layer.DrawableSize = new CGSize(64, 32);
        var frames = new List<(CAMetalDisplayLink Link, double Target, double Presentation, nuint Width)>();
        var target = CAMetalDisplayLinkDelegate.New((sender, update) => frames.Add((sender, update.TargetTimestamp, update.TargetPresentationTimestamp, update.Drawable.Texture.Width)));

        var link = CAMetalDisplayLink.Alloc().Init(layer);
        link.PreferredFrameLatency = 1;
        link.PreferredFrameRateRange = new CAFrameRateRange(30, 60, 50);
        link.Delegate = target;
        link.AddToRunLoop(((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(ObjC.Class("NSRunLoop"u8), ObjC.Selector("currentRunLoop"u8)), "kCFRunLoopDefaultMode");
        CFRunLoopRunInMode(((NSString)"kCFRunLoopDefaultMode").Handle, 1, 0);

        Assert.Equal(1, link.PreferredFrameLatency);
        Assert.Equal(new CAFrameRateRange(30, 60, 50), link.PreferredFrameRateRange);
        Assert.Equal(target, link.Delegate);
        Assert.NotEmpty(frames);
        Assert.All(frames, f =>
        {
            Assert.Equal(link, f.Link);
            Assert.True(f.Presentation > f.Target);
            Assert.Equal(64u, f.Width);
        });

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
