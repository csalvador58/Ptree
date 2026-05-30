using System;

namespace PTree.Strategies;

public class XcodeStrategy : IFilterStrategy
{
    public string Name => "xcode";

    public bool IsMatch(string name)
    {
        if (name.Equals("xcuserdata", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.EndsWith(".xcodeproj", StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }
}
