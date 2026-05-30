using Xunit;
using PTree.Strategies;

namespace PTree.Tests.Strategies;

public class XcodeStrategyTests
{
    [Theory]
    [InlineData("project.xcodeproj")]
    [InlineData("xcuserdata")]
    public void IsMatch_ShouldReturnTrue_ForXcodeArtifacts(string input)
    {
        var strategy = new XcodeStrategy();
        Assert.True(strategy.IsMatch(input));
    }

    [Fact]
    public void IsMatch_ShouldReturnFalse_ForSwiftFiles()
    {
        var strategy = new XcodeStrategy();
        Assert.False(strategy.IsMatch("AppDelegate.swift"));
    }
}