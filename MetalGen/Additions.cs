namespace MetalGen;

/// <summary>
/// What Metal has and metal-cpp does not. The generation stops when Apple adds something from here,
/// so that it can be deleted.
/// </summary>
internal static class Additions
{
    private static readonly Translation Bool = new("bool", Passing.Bool);
    private static readonly Translation Void = new("void", Passing.Plain);

    public static readonly MetalMethod[] Methods =
    [
        Getter("MTLCaptureScope", "mtl4CommandQueue", "mtl4CommandQueue", new Translation("MTL4CommandQueue", Passing.Handle)),
        Getter("MTLFXFrameInterpolatorDescriptor", "requiresPrevColorTexture", "requiresPrevColorTexture", Bool),
        Setter("MTLFXFrameInterpolatorDescriptor", "setRequiresPrevColorTexture", "setRequiresPrevColorTexture:", Bool),
        Getter("MTLFXTemporalScalerDescriptor", "isJitteredMotionVectorsEnabled", "isJitteredMotionVectorsEnabled", Bool),
        Setter("MTLFXTemporalScalerDescriptor", "setJitteredMotionVectorsEnabled", "setJitteredMotionVectorsEnabled:", Bool),
    ];

    private static MetalMethod Getter(string owner, string name, string selector, Translation type) =>
        new(owner, name, selector, false, true, false, type, 8, []);

    private static MetalMethod Setter(string owner, string name, string selector, Translation type) =>
        new(owner, name, selector, false, false, false, Void, 0, [(type, "value")]);
}
