using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Evergine.Bindings.Metal;
using Xunit;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac.
/// </summary>
public unsafe class RuntimeTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [Theory]
    [InlineData("")]
    [InlineData("Metal")]
    [InlineData("ñ 金属 😀")]
    [InlineData("one\0two")]
    public void StringsGoAndComeBack(string text)
    {
        using var pool = AutoreleasePool.Push();

        Assert.Equal(text, ((NSString)text).ToString());
    }

    [Fact]
    public void ANullStringIsANullObject()
    {
        Assert.True(((NSString)(string)null!).IsNull);
        Assert.Equal(string.Empty, default(NSString).ToString());
    }

    /// <summary>
    /// A matrix keeps the translation in its last row in .NET, and in its last column in Metal: the
    /// numbers are in the same place in memory.
    /// </summary>
    [Fact]
    public void MatricesGoAndComeBack()
    {
        NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, "libEcho.dylib"));
        var echo = ((delegate* unmanaged<nint, nint, nint>)ObjC.MsgSend)(ObjC.Class("Echo"u8), ObjC.Selector("new"u8));
        var scaler = new MTLFXTemporalDenoisedScaler(echo);
        var matrix = new Matrix4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);

        scaler.WorldToViewMatrix = matrix;

        Assert.Equal(matrix, scaler.WorldToViewMatrix);
        var element = (delegate* unmanaged<nint, nint, nuint, nuint, float>)ObjC.MsgSend;
        for (nuint i = 0; i < 16; i++)
        {
            Assert.Equal(i + 1f, element(echo, ObjC.Selector("column:row:"u8), i / 4, i % 4));
        }

        scaler.Release();
    }

    [Fact]
    public void ThePoolReleasesWhatWasAutoreleased()
    {
        var descriptor = MTLRenderPassDescriptor.New();
        using (AutoreleasePool.Push())
        {
            descriptor.Retain().Autorelease();
            Assert.Equal(2u, ((NSObject)descriptor).RetainCount);
        }

        Assert.Equal(1u, ((NSObject)descriptor).RetainCount);
        descriptor.Release();
    }

    [Fact]
    public void CallsBackWhenTheCommandsAreScheduledAndCompleted()
    {
        using var pool = AutoreleasePool.Push();
        using var done = new CountdownEvent(2);
        var status = MTLCommandBufferStatus.NotEnqueued;
        var commands = MTL.CreateSystemDefaultDevice().NewCommandQueue().CommandBuffer();
        MTLCommandBuffer scheduled = default, completed = default;

        commands.AddScheduledHandler(b =>
        {
            scheduled = b;
            done.Signal();
        });
        commands.AddCompletedHandler(b =>
        {
            completed = b;
            status = b.Status;
            done.Signal();
        });
        commands.Commit();

        Assert.True(done.Wait(Timeout));
        Assert.Equal((commands, commands), (scheduled, completed));
        Assert.Equal(MTLCommandBufferStatus.Completed, status);
    }

    [Fact]
    public void CompilesWithoutWaiting()
    {
        using var pool = AutoreleasePool.Push();
        using var done = new CountdownEvent(2);
        var device = MTL.CreateSystemDefaultDevice();
        string function = null!, message = null!;

        device.NewLibrary("kernel void good() { }", default, (library, _) =>
        {
            function = library.FunctionNames[0].Description.ToString();
            done.Signal();
        });
        device.NewLibrary("this is not a shader", default, (_, error) =>
        {
            message = error.ToString();
            done.Signal();
        });

        Assert.True(done.Wait(Timeout));
        Assert.Equal("good", function);
        Assert.Contains("error:", message);
    }

    [Fact]
    public void CallsBackWhenAnEventReachesItsValue()
    {
        using var pool = AutoreleasePool.Push();
        using var done = new ManualResetEventSlim();
        var signal = MTL.CreateSystemDefaultDevice().NewSharedEvent();
        (MTLSharedEvent Event, ulong Value) received = default;

        signal.NotifyListener(MTLSharedEventListener.New(), 5, (e, value) =>
        {
            received = (e, value);
            done.Set();
        });
        signal.SignaledValue = 5;

        Assert.True(done.Wait(Timeout));
        Assert.Equal((signal, 5ul), received);
    }

    /// <summary>
    /// Runs the blocks as the code that a compiler writes does: the function is the third field.
    /// </summary>
    [Fact]
    public void BlocksHaveFromNoneToFourParameters()
    {
        var calls = new List<string>();
        ObjCBlock[] blocks =
        [
            ObjCBlock.New(() => calls.Add("none")),
            ObjCBlock.New<bool>(a => calls.Add($"{a}")),
            ObjCBlock.New<long, ulong>((a, b) => calls.Add($"{a} {b}")),
            ObjCBlock.New<int, long, NSObject>((a, b, c) => calls.Add($"{a} {b} {c.Handle}")),
            ObjCBlock.New<long, long, long, long>((a, b, c, d) => calls.Add($"{a} {b} {c} {d}")),
        ];

        foreach (var block in blocks)
        {
            ((delegate* unmanaged<nint, nint, nint, nint, nint, void>)((nint*)block.Handle)[2])(block.Handle, 1, 2, 3, 4);
            block.Release();
        }

        Assert.Equal(["none", "True", "1 2", "1 2 3", "1 2 3 4"], calls);
        Assert.Throws<ArgumentNullException>(() => ObjCBlock.New(null!));
    }

    /// <summary>
    /// What a handler captures can be collected once Metal is done with it, whether each frame
    /// creates its own or all of them share one block.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BlocksDoNotLeak(bool shared)
    {
        const int Frames = 500;
        var captured = Submit(Frames, shared);
        for (var i = 0; i < 100 && captured.Exists(c => c.IsAlive); i++)
        {
            Thread.Sleep(20);
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        Assert.Equal(shared ? 1 : Frames, captured.Count);
        Assert.Equal(0, captured.Count(c => c.IsAlive));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static List<WeakReference> Submit(int frames, bool shared)
    {
        using var done = new CountdownEvent(frames);
        var captured = new List<WeakReference>();
        var queue = MTL.CreateSystemDefaultDevice().NewCommandQueue();
        ObjCBlock block = default;
        for (var i = 0; i < frames; i++)
        {
            using var pool = AutoreleasePool.Push();
            if (block.IsNull || !shared)
            {
                var data = new object();
                captured.Add(new WeakReference(data));
                block = ObjCBlock.New<MTLCommandBuffer>(_ =>
                {
                    GC.KeepAlive(data);
                    done.Signal();
                });
            }

            var commands = queue.CommandBuffer();
            commands.AddCompletedHandler(block);
            commands.Commit();
            if (!shared)
            {
                block.Release();
            }
        }

        Assert.True(done.Wait(Timeout));
        if (shared)
        {
            block.Release();
        }

        return captured;
    }
}
