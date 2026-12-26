using System.Diagnostics;
using Evergine.Bindings.Metal;
using Xunit;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac. An exception of Objective-C ends the process, so each one runs in another.
/// </summary>
public class ExceptionTests
{
    [Theory]
    [InlineData("method", "endEncoding]: unrecognized selector", "Evergine.Bindings.Metal.MTLRenderCommandEncoder.EndEncoding()", "Metal.Tests.ExceptionTests.Main(")]
    [InlineData("setter", "setStencilReferenceValue:]: unrecognized selector")]
    public async Task AnExceptionSaysWhatHappenedAndWhere(string kind, params string[] expected)
    {
        using var process = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, ["exec", typeof(ExceptionTests).Assembly.Location, kind]) { RedirectStandardError = true })!;
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        Assert.NotEqual(0, process.ExitCode);
        Assert.All(expected, e => Assert.Contains(e, error));
    }

    /// <summary>
    /// Sends to an NSObject a message that it does not understand.
    /// </summary>
    private static void Main(string[] args)
    {
        if (args[0] == "sweep")
        {
            PropertyTests.Sweep(args[1..]);
            return;
        }

        ObjC.ReportExceptions();
        var encoder = (MTLRenderCommandEncoder)(NSObject)MTLRenderPassDescriptor.New();
        if (args[0] == "setter")
        {
            encoder.SetStencilReferenceValue(1);
        }
        else
        {
            encoder.EndEncoding();
        }
    }
}
