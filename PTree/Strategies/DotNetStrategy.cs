using System;
using System.Collections.Generic;

namespace PTree.Strategies;

public class DotNetStrategy : IFilterStrategy
{
    public string Name => "dotnet";

    private readonly HashSet<string> _exact = new(StringComparer.OrdinalIgnoreCase) {
        "bin", "obj", ".vs"
    };

    public bool IsMatch(string name)
    {
        // Check for the exact folder matches first
        if (_exact.Contains(name)) return true;

        // Catch local machine user setting files
        if (name.EndsWith(".user", StringComparison.OrdinalIgnoreCase)) return true;

        return false;
    }
}