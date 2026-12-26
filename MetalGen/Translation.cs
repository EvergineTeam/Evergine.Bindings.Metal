namespace MetalGen;

/// <summary>
/// How a parameter or a result crosses to Objective-C.
/// </summary>
public enum Passing
{
    /// <summary>As it is.</summary>
    Plain,

    /// <summary>A handle, which travels as the pointer it holds.</summary>
    Handle,

    /// <summary>A bool, which is a byte.</summary>
    Bool,

    /// <summary>A handle the method writes, such as an error.</summary>
    Out,

    /// <summary>A simd matrix, which .NET cannot pass by value.</summary>
    Matrix,
}

/// <summary>
/// A type of a method: the one the user of the binding sees and how it is passed. IsWritable is set
/// for the pointers to something that is not constant.
/// </summary>
public sealed record Translation(string Type, Passing Passing, bool IsWritable = false)
{
    /// <summary>
    /// The type in the signature of the native call.
    /// </summary>
    public string Native => this.Passing switch
    {
        Passing.Handle => "nint",
        Passing.Bool => "byte",
        Passing.Out => $"{this.Type}*",
        _ => this.Type,
    };
}
