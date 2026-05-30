using Xunit;
using PTree.Strategies;

namespace PTree.Tests.Strategies;

public class NodeStrategyTests
{
    [Fact]
    public void IsMatch_ShouldReturnTrue_ForIgnoredNodeFolders()
    {
        // Arrange - Set up the strategy we want to test
        var strategy = new NodeStrategy();

        // Act - Pass it a folder it is supposed to block
        bool result = strategy.IsMatch("node_modules");

        // Assert - Verify it actually blocked it
        Assert.True(result);
    }

    [Fact]
    public void IsMatch_ShouldReturnFalse_ForAllowedFolders()
    {
        // Arrange
        var strategy = new NodeStrategy();

        // Act - Pass it a folder it should let through
        bool result = strategy.IsMatch("src");

        // Assert
        Assert.False(result);
    }
}