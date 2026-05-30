using Xunit;
using PTree.Strategies;

namespace PTree.Tests.Strategies;

public class DotNetStrategyTests
{
    [Theory]
    [InlineData(".vs")]
    [InlineData("bin")]
    [InlineData("obj")]
    [InlineData("PTree.csproj.user")]        
    [InlineData("FolderProfile.pubxml.user")]
    public void IsMatch_ShouldReturnTrue_ForDotNetBuildArtifacts(string input)
    {
        var strategy = new DotNetStrategy();
        Assert.True(strategy.IsMatch(input));
    }

    [Fact]
    public void IsMatch_ShouldReturnFalse_ForSourceFiles()
    {
        var strategy = new DotNetStrategy();
        Assert.False(strategy.IsMatch("Program.cs"));
    }
}