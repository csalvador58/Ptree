using PTree;
using PTree.Core;
using PTree.Strategies;

var allowedCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
string targetDir = Directory.GetCurrentDirectory();

for (int i = 0; i < args.Length; i++)
{
    if (args[i].Equals("--allow", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
    {
        allowedCategories.Add(args[i + 1]);
        i++;
    }
    else if (!args[i].StartsWith("-"))
    {
        targetDir = args[i];
    }
}

var registry = new List<IFilterStrategy> {
    new DotNetStrategy(),
    new NodeStrategy(),
    new PythonStrategy(),
    new XcodeStrategy(),
    new MiscStrategy()
};

var activeStrategies = registry.Where(s => !allowedCategories.Contains(s.Name)).ToList();

Console.WriteLine(Path.GetFileName(targetDir) ?? targetDir);

var engine = new TreeEngine(activeStrategies);
engine.Print(targetDir);