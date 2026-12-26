using CppAst;

namespace MetalGen;

/// <summary>
/// Parses metal-cpp.
/// </summary>
public static class MetalHeaders
{
    /// <summary>
    /// The C++ namespaces that hold Apple's API, which are also the prefixes of Apple's names.
    /// </summary>
    public static readonly string[] Namespaces = ["NS", "MTL", "MTL4", "MTLFX", "MTL4FX", "CA"];

    /// <summary>
    /// Parses against the stub system headers and a fixed Apple target, so no SDK is needed and
    /// the result does not depend on the machine. Any error of clang is fatal.
    /// </summary>
    public static CppCompilation Parse(string headersPath)
    {
        var options = new CppParserOptions
        {
            ParseAsCpp = true,
            ParseMacros = false,
            TargetCpu = CppTargetCpu.ARM64,
            TargetVendor = "apple",
            TargetSystem = "macosx27.0",
            TargetAbi = string.Empty,
        };

        options.AdditionalArguments.Add("-std=c++17");
        options.AdditionalArguments.Add("-nostdinc");
        options.AdditionalArguments.Add("-nostdinc++");
        options.IncludeFolders.Add(Path.Combine(headersPath, "stubs"));
        options.IncludeFolders.Add(Path.Combine(headersPath, "metal-cpp"));

        var compilation = CppParser.Parse(
            """
            #include "Foundation/Foundation.hpp"
            #include "Metal/Metal.hpp"
            #include "MetalFX/MetalFX.hpp"
            #include "QuartzCore/QuartzCore.hpp"
            """,
            options,
            "metal.hpp");

        if (compilation.HasErrors)
        {
            throw new GenerationException(string.Join('\n', compilation.Diagnostics.Messages.Where(m => m.Type == CppLogMessageType.Error)));
        }

        return compilation;
    }
}
