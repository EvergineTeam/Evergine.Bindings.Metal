namespace MetalGen;

internal static class Program
{
    private const string BindingProject = "Evergine.Bindings.Metal";

    /// <summary>
    /// Generates the binding next to its project, which is looked up from the executable because
    /// the CI script runs the generator from a deeper folder than a local `dotnet run`.
    /// Files left over from an earlier generation are deleted.
    /// </summary>
    private static int Main()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, BindingProject, $"{BindingProject}.csproj")))
        {
            root = root.Parent;
        }

        if (root == null)
        {
            Console.Error.WriteLine($"Could not find the {BindingProject} project above {AppContext.BaseDirectory}.");
            return 1;
        }

        IReadOnlyDictionary<string, string> files;
        string inventory;
        try
        {
            var headers = new MetalHeaders(Path.Combine(AppContext.BaseDirectory, "Headers"));
            files = CsCodeGenerator.Generate(headers);
            inventory = Inventory.Generate(headers);
        }
        catch (GenerationException e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }

        var output = Path.Combine(root.FullName, BindingProject, "Generated");
        Directory.CreateDirectory(output);
        foreach (var file in Directory.GetFiles(output, "*", SearchOption.AllDirectories))
        {
            File.Delete(file);
        }

        foreach (var (name, content) in files)
        {
            var path = Path.Combine(output, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, content);
        }

        var coverage = Path.Combine(root.FullName, "Coverage");
        File.WriteAllText(Path.Combine(coverage, "evergine.json"), inventory);
        File.WriteAllText(Path.Combine(coverage, "COVERAGE.md"), CoverageReport.Generate(coverage));
        Console.WriteLine($"{files.Count} files written to {output}");
        return 0;
    }
}
