namespace MetalGen;

/// <summary>
/// An enum. Flags are the ones metal-cpp declares with _MTL_OPTIONS.
/// </summary>
public sealed record MetalEnum(string Namespace, string Name, string Underlying, bool IsFlags, (string Name, long Value)[] Members);

public sealed record MetalStruct(string Name, long Size, MetalField[] Fields);

/// <summary>
/// A field of a struct. The count is zero unless it is an array.
/// </summary>
public sealed record MetalField(string Name, string Type, long Count);

/// <summary>
/// A constant. It has no value in the headers when it is a symbol of the framework.
/// </summary>
public sealed record MetalConstant(string Namespace, string Name, string Type, long? Value);

/// <summary>
/// A C function of a framework.
/// </summary>
public sealed record MetalFunction(string Namespace, string Name, Translation Result, (Translation Type, string Name)[] Parameters);

/// <summary>
/// A class or a protocol. Class is the name to look up, when something in it needs the class.
/// </summary>
public sealed record MetalClass(string Name, string Base, bool IsCopyable, string Class, MetalMethod[] Methods);

/// <summary>
/// A method and the message it sends. IsSafe is set when metal-cpp asks first whether the object
/// responds to the selector, and Owner is the class that declares it.
/// </summary>
public sealed record MetalMethod(
    string Owner,
    string Name,
    string Selector,
    bool IsStatic,
    bool IsConst,
    bool IsSafe,
    Translation Result,
    long ResultSize,
    (Translation Type, string Name)[] Parameters)
{
    /// <summary>
    /// metal-cpp marks as const what in Objective-C is a property.
    /// </summary>
    public bool IsGetter => this.IsConst && !this.IsStatic && this.Parameters.Length == 0 && this.Result.Type != "void";
}
