namespace MetalGen;

/// <summary>
/// Where metal-cpp does not say the same as the headers of the SDK, which SdkTests compares. The
/// generation stops when Apple fixes something from here, so that it can be deleted.
/// </summary>
internal static class Corrections
{
    private static readonly Translation Bool = new("bool", Passing.Bool);
    private static readonly Translation Void = new("void", Passing.Plain);

    /// <summary>
    /// The methods that are not in the SDK, and the ones that are there with another signature, which
    /// Added has. isDistortionTextureEnabled results in an integer in metal-cpp, so its value has
    /// bytes that nobody wrote.
    /// </summary>
    public static readonly (string Owner, string Selector)[] Removed =
    [
        ("MTLFXFrameInterpolatorDescriptor", "isDistortionTextureEnabled"),
        ("MTLFXTemporalDenoisedScalerDescriptor", "inputContentMaxScale"),
        ("MTLFXTemporalDenoisedScalerDescriptor", "inputContentMinScale"),
        ("MTLFXTemporalDenoisedScalerDescriptor", "isInputContentPropertiesEnabled"),
        ("MTLFXTemporalDenoisedScalerDescriptor", "setInputContentMaxScale:"),
        ("MTLFXTemporalDenoisedScalerDescriptor", "setInputContentMinScale:"),
        ("MTLFXTemporalDenoisedScalerDescriptor", "setInputContentPropertiesEnabled:"),
    ];

    public static readonly MetalMethod[] Added =
    [
        Getter("MTLCaptureScope", "mtl4CommandQueue", "mtl4CommandQueue", new Translation("MTL4CommandQueue", Passing.Handle)),
        Getter("MTLFXFrameInterpolatorDescriptor", "isDistortionTextureEnabled", "isDistortionTextureEnabled", Bool),
        Getter("MTLFXFrameInterpolatorDescriptor", "requiresPrevColorTexture", "requiresPrevColorTexture", Bool),
        Setter("MTLFXFrameInterpolatorDescriptor", "setRequiresPrevColorTexture", "setRequiresPrevColorTexture:", Bool),
        Getter("MTLFXTemporalScalerDescriptor", "isJitteredMotionVectorsEnabled", "isJitteredMotionVectorsEnabled", Bool),
        Setter("MTLFXTemporalScalerDescriptor", "setJitteredMotionVectorsEnabled", "setJitteredMotionVectorsEnabled:", Bool),
    ];

    /// <summary>
    /// The enums with another underlying type.
    /// </summary>
    public static readonly Dictionary<string, string> Underlying = new() { ["MTLSamplerReductionMode"] = "ulong" };

    private static MetalMethod Getter(string owner, string name, string selector, Translation type) =>
        new(owner, name, selector, false, true, false, type, 8, []);

    private static MetalMethod Setter(string owner, string name, string selector, Translation type) =>
        new(owner, name, selector, false, false, false, Void, 0, [(type, "value")]);
}
