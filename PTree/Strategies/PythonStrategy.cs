using System;

namespace PTree.Strategies;

public class PythonStrategy : IFilterStrategy
{
    public string Name => "python";
    private readonly HashSet<string> _exact = new(StringComparer.OrdinalIgnoreCase) { "__pycache__", ".venv" };

    public bool IsMatch(string name)
    {
        if (_exact.Contains(name)) return true;
        if (name.EndsWith(".pyc", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith(".pytest", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("python3", StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }
}
