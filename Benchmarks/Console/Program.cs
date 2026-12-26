using MetalBench;

string label = args.Length > 0 ? args[0] : "console";
int passes = args.Length > 1 ? int.Parse(args[1]) : 5;
Runner.Run(label, passes, Console.WriteLine);
