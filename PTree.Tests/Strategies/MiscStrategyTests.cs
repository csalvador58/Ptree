using Xunit;
using PTree.Strategies;

namespace PTree.Tests.Strategies;

public class MiscStrategyTests
{
    [Theory]
    [InlineData(".git")]
    [InlineData(".DS_Store")]
    [InlineData("logs")]
    public void IsMatch_ShouldReturnTrue_ForMiscArtifacts(string input)
    {
        var strategy = new MiscStrategy();
        Assert.True(strategy.IsMatch(input));
    }

    [Fact]
    public void IsMatch_ShouldReturnFalse_ForStandardFolders()
    {
        var strategy = new MiscStrategy();
        Assert.False(strategy.IsMatch("Assets"));
    }
}