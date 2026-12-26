using System.Diagnostics;
using Evergine.Bindings.Metal;
using Xunit;
using Xunit.Abstractions;

namespace Metal.Tests;

/// <summary>
/// These tests need a Mac. An exception of Objective-C ends the process, so each one runs in another.
/// </summary>
public class ExceptionTests(ITestOutputHelper output)
{
    [Theory]
    [InlineData("method")]
    [InlineData("method", "report")]
    [InlineData("setter")]
    [InlineData("setter", "report")]
    public void Experiment(params string[] arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, ["exec", typeof(ExceptionTests).Assembly.Location, .. arguments]) { RedirectStandardError = true, RedirectStandardOutput = true })!;
        var error = process.StandardError.ReadToEndAsync();
        output.WriteLine($"{string.Join(' ', arguments)}: {process.StandardOutput.ReadToEnd()}{error.Result}");
        process.WaitForExit();
        output.WriteLine($"exit {process.ExitCode}");
    }

    /// <summary>
    /// Sends to an NSObject a message that it does not understand.
    /// </summary>
    private static void Main(string[] args)
    {
        if (args.Contains("report"))
        {
            ObjC.ReportExceptions();
        }

        var encoder = (MTLRenderCommandEncoder)(NSObject)MTLRenderPassDescriptor.New();
        if (args.Contains("setter"))
        {
            encoder.SetStencilReferenceValue(1);
        }
        else
        {
            encoder.EndEncoding();
        }
    }
}
