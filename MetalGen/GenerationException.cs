namespace MetalGen;

/// <summary>
/// Something in the headers the generator does not know how to translate. It always stops the
/// generation: a binding with a silent gap is worse than none.
/// </summary>
public sealed class GenerationException(string message) : Exception(message);
