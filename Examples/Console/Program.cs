using MetalExamples;

if (args is ["--leak"])
{
    for (var i = 0; i < 100; i++)
    {
        Evergine.Bindings.Metal.MTLTextureDescriptor.New();
    }

    return 0;
}

return (args is ["--memory"] ? Memory.Check(Console.WriteLine) : Examples.Run(Console.WriteLine, args.FirstOrDefault())) ? 0 : 1;
