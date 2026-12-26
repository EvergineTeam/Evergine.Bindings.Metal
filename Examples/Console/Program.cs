using MetalExamples;

return (args is ["--growth"] ? Growth.Run(Console.WriteLine) : args is ["--memory"] ? Memory.Check(Console.WriteLine) : Examples.Run(Console.WriteLine, args.FirstOrDefault())) ? 0 : 1;
