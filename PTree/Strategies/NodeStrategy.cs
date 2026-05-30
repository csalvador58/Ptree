using System;

namespace PTree.Strategies;

public class NodeStrategy : IFilterStrategy
{
    public string Name => "node";
    private readonly HashSet<string> _exact = new(StringComparer.OrdinalIgnoreCase) {
        "node_modules", "dist", ".next", ".nuxt", ".output"
    };

    public bool IsMatch(string name) => _exact.Contains(name);
}
