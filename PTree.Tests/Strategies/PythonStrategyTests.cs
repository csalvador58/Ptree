using Xunit;
using PTree.Strategies;

namespace PTree.Tests.Strategies;

public class PythonStrategyTests
{
    [Theory]
    [InlineData("__pycache__")]
    [InlineData(".venv")]
    [InlineData("script.pyc")]
    [InlineData(".pytest_cache")]
    public void IsMatch_ShouldReturnTrue_ForPythonArtifacts(string input)
    {
        var strategy = new PythonStrategy();
        Assert.True(strategy.IsMatch(input));
    }

    [Fact]
    public void IsMatch_ShouldReturnFalse_ForNormalPythonFiles()
    {
        var strategy = new PythonStrategy();
        Assert.False(strategy.IsMatch("main.py"));
    }
}