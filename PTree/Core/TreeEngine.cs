using System;

namespace PTree.Core;

public class TreeEngine
{
    private readonly List<IFilterStrategy> _strategies;
    private const int MaxDepth = 10;

    public TreeEngine(List<IFilterStrategy> activeStrategies)
    {
        _strategies = activeStrategies;
    }

    public void Print(string dirPath, string indent = "", int currentDepth = 1)
    {
        if (currentDepth > MaxDepth) return;

        try
        {
            var directory = new DirectoryInfo(dirPath);
            var entries = directory.GetFileSystemInfos()
                                   .Where(entry => !_strategies.Any(s => s.IsMatch(entry.Name)))
                                   .OrderBy(e => e.Name)
                                   .ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                bool isLast = (i == entries.Count - 1);
                string marker = isLast ? "└── " : "├── ";

                Console.WriteLine($"{indent}{marker}{entry.Name}");

                if (entry is DirectoryInfo)
                {
                    string nextIndent = indent + (isLast ? "    " : "│   ");
                    Print(entry.FullName, nextIndent, currentDepth + 1);
                }
            }
        }
        catch (UnauthorizedAccessException) { }
    }
}
