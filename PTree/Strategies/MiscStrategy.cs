using System;

namespace PTree.Strategies;

public class MiscStrategy : IFilterStrategy
{
    public string Name => "misc";
    private readonly HashSet<string> _exact = new(StringComparer.OrdinalIgnoreCase) {
        ".git", ".DS_Store", "logs", "build", "temp"
    };

    public bool IsMatch(string name) => _exact.Contains(name);
}
