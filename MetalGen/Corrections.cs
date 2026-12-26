namespace MetalGen;

/// <summary>
/// Where metal-cpp does not say the same as the headers of the SDK, which SdkTests compares. The
/// generation stops when Apple fixes something from here, so that it can be deleted.
/// </summary>
public static class Corrections
{
    private static readonly Translation Bool = new("bool", Passing.Bool);
    private static readonly Translation Void = new("void", Passing.Plain);
    private static readonly Translation Pointer = new("nint", Passing.Plain);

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

    /// <summary>
    /// The classes that are only in the SDK. The delegate is a protocol that the application
    /// implements, so CAMetalDisplayLinkDelegate.New is written by hand in the Runtime folder.
    /// </summary>
    public static readonly MetalClass[] AddedClasses =
    [
        new("CAMetalDisplayLink", "NSObject", false, "CAMetalDisplayLink", []),
        new("CAMetalDisplayLinkDelegate", "NSObject", false, null, []),
        new("CAMetalDisplayLinkUpdate", "NSObject", false, null, []),
    ];

    /// <summary>
    /// A run loop is a nint, because Foundation is only here for what Metal needs.
    /// </summary>
    public static readonly MetalMethod[] Added =
    [
        new("CAMetalDisplayLink", "alloc", "alloc", true, false, false, Object("CAMetalDisplayLink"), 8, []),
        new("CAMetalDisplayLink", "init", "initWithMetalLayer:", false, false, false, Object("CAMetalDisplayLink"), 8, [(Object("CAMetalLayer"), "layer")]),
        new("CAMetalDisplayLink", "addToRunLoop", "addToRunLoop:forMode:", false, false, false, Void, 0, [(Pointer, "runLoop"), (Object("NSString"), "mode")]),
        new("CAMetalDisplayLink", "removeFromRunLoop", "removeFromRunLoop:forMode:", false, false, false, Void, 0, [(Pointer, "runLoop"), (Object("NSString"), "mode")]),
        new("CAMetalDisplayLink", "invalidate", "invalidate", false, false, false, Void, 0, []),
        Getter("CAMetalDisplayLink", "delegate", "delegate", Object("CAMetalDisplayLinkDelegate")),
        Setter("CAMetalDisplayLink", "setDelegate", "setDelegate:", Object("CAMetalDisplayLinkDelegate")),
        Getter("CAMetalDisplayLink", "isPaused", "isPaused", Bool),
        Setter("CAMetalDisplayLink", "setPaused", "setPaused:", Bool),
        Getter("CAMetalDisplayLink", "preferredFrameLatency", "preferredFrameLatency", new Translation("float", Passing.Plain)),
        Setter("CAMetalDisplayLink", "setPreferredFrameLatency", "setPreferredFrameLatency:", new Translation("float", Passing.Plain)),
        Getter("CAMetalDisplayLink", "preferredFrameRateRange", "preferredFrameRateRange", new Translation("CAFrameRateRange", Passing.Plain)),
        Setter("CAMetalDisplayLink", "setPreferredFrameRateRange", "setPreferredFrameRateRange:", new Translation("CAFrameRateRange", Passing.Plain)),
        new("CAMetalDisplayLinkDelegate", "metalDisplayLink", "metalDisplayLink:needsUpdate:", false, false, false, Void, 0, [(Object("CAMetalDisplayLink"), "link"), (Object("CAMetalDisplayLinkUpdate"), "update")]),
        Getter("CAMetalDisplayLinkUpdate", "drawable", "drawable", Object("CAMetalDrawable")),
        Getter("CAMetalDisplayLinkUpdate", "targetPresentationTimestamp", "targetPresentationTimestamp", new Translation("double", Passing.Plain)),
        Getter("CAMetalDisplayLinkUpdate", "targetTimestamp", "targetTimestamp", new Translation("double", Passing.Plain)),
        Getter("CAMetalLayer", "developerHUDProperties", "developerHUDProperties", Object("NSDictionary")),
        Setter("CAMetalLayer", "setDeveloperHUDProperties", "setDeveloperHUDProperties:", Object("NSDictionary")),
        Getter("CAMetalLayer", "EDRMetadata", "EDRMetadata", Object("NSObject")),
        Setter("CAMetalLayer", "setEDRMetadata", "setEDRMetadata:", Object("NSObject")),
        Getter("CAMetalLayer", "preferredDevice", "preferredDevice", Object("MTLDevice")),
        Getter("CAMetalLayer", "presentsWithTransaction", "presentsWithTransaction", Bool),
        Setter("CAMetalLayer", "setPresentsWithTransaction", "setPresentsWithTransaction:", Bool),
        Getter("MTLCaptureScope", "mtl4CommandQueue", "mtl4CommandQueue", Object("MTL4CommandQueue")),
        Getter("MTLFXFrameInterpolatorDescriptor", "isDistortionTextureEnabled", "isDistortionTextureEnabled", Bool),
        Getter("MTLFXFrameInterpolatorDescriptor", "requiresPrevColorTexture", "requiresPrevColorTexture", Bool),
        Setter("MTLFXFrameInterpolatorDescriptor", "setRequiresPrevColorTexture", "setRequiresPrevColorTexture:", Bool),
        Getter("MTLFXTemporalScalerBase", "reactiveMaskTextureFormat", "reactiveMaskTextureFormat", new Translation("MTLPixelFormat", Passing.Plain)),
        Getter("MTLFXTemporalScalerDescriptor", "isJitteredMotionVectorsEnabled", "isJitteredMotionVectorsEnabled", Bool),
        Setter("MTLFXTemporalScalerDescriptor", "setJitteredMotionVectorsEnabled", "setJitteredMotionVectorsEnabled:", Bool),
    ];

    public static readonly MetalConstant[] AddedConstants =
    [
        new("MTL", "CaptureErrorDomain", "NSString", null),
        new("MTL", "CommandBufferErrorDomain", "NSString", null),
        new("MTL", "DeviceErrorDomain", "NSString", null),
        new("MTL", "DynamicLibraryDomain", "NSString", null),
        new("MTL", "LibraryErrorDomain", "NSString", null),
        new("MTL4", "CommandQueueErrorDomain", "NSString", null),
    ];

    /// <summary>
    /// What is in the SDK and stays out, with the reason.
    /// </summary>
    public static readonly Dictionary<string, string> LeftOut = new() { ["MTLCoordinate2D"] = "another name of `MTLSamplePosition`, which is the one that the methods have" };

    /// <summary>
    /// The enums with another underlying type.
    /// </summary>
    public static readonly Dictionary<string, string> Underlying = new() { ["MTLSamplerReductionMode"] = "ulong" };

    private static Translation Object(string type) => new(type, Passing.Handle);

    private static MetalMethod Getter(string owner, string name, string selector, Translation type) =>
        new(owner, name, selector, false, true, false, type, 8, []);

    private static MetalMethod Setter(string owner, string name, string selector, Translation type) =>
        new(owner, name, selector, false, false, false, Void, 0, [(type, "value")]);
}
