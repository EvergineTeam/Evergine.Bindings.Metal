namespace Evergine.Bindings.Metal;

public readonly partial struct NSError
{
    public override string ToString() => LocalizedDescription.ToString();
}
