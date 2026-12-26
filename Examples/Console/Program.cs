using MetalExamples;

return (args is ["--memory"] ? Memory.Check(Console.WriteLine) : Examples.Run(Console.WriteLine, args.FirstOrDefault())) ? 0 : 1;
