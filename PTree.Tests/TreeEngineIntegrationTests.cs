using System;
using System.IO;
using System.Collections.Generic;
using Xunit;
using PTree.Core;
using PTree.Strategies;

namespace PTree.Tests;

public class TreeEngineIntegrationTests : IDisposable
{
    private readonly string _tempRoot;

    public TreeEngineIntegrationTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"ptree_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempRoot);

        // 1. Setup .NET artifacts
        Directory.CreateDirectory(Path.Combine(_tempRoot, ".vs"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "bin"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "obj"));

        // 2. Setup Node artifacts
        Directory.CreateDirectory(Path.Combine(_tempRoot, "node_modules"));
        File.WriteAllText(Path.Combine(_tempRoot, "node_modules", "package.json"), "{}");

        // 3. Setup Python artifacts
        Directory.CreateDirectory(Path.Combine(_tempRoot, "__pycache__"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, ".venv"));
        File.WriteAllText(Path.Combine(_tempRoot, "__pycache__", "main.pyc"), "");

        // 4. Setup Xcode artifacts
        Directory.CreateDirectory(Path.Combine(_tempRoot, "project.xcodeproj"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "xcuserdata"));

        // 5. Setup visible baseline files
        Directory.CreateDirectory(Path.Combine(_tempRoot, "src"));
        File.WriteAllText(Path.Combine(_tempRoot, "README.md"), "Hello");
        File.WriteAllText(Path.Combine(_tempRoot, "src", "index.js"), "console.log();");
    }

    [Fact]
    public void Engine_ShouldHideAllIgnoredFolders_ByDefault()
    {
        // Arrange - All strategies active
        var activeStrategies = new List<IFilterStrategy>
        {
            new DotNetStrategy(),
            new NodeStrategy(),
            new PythonStrategy(),
            new XcodeStrategy(),
            new MiscStrategy()
        };
        var engine = new TreeEngine(activeStrategies);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        // Act
        engine.Print(_tempRoot);
        string output = sw.ToString();

        // Assert - Visible things should be there
        Assert.Contains("src", output);
        Assert.Contains("README.md", output);

        // Assert - .NET noise must be absent
        Assert.DoesNotContain(".vs", output);
        Assert.DoesNotContain("bin", output);
        Assert.DoesNotContain("obj", output);

        // Assert - Other hidden things must be absent
        Assert.DoesNotContain("node_modules", output);
        Assert.DoesNotContain("__pycache__", output);
    }

    [Fact]
    public void Engine_ShouldShowNodeFolders_WhenNodeStrategyIsOmitted()
    {
        var activeStrategies = new List<IFilterStrategy>
        {
            new DotNetStrategy(),
            new PythonStrategy(),
            new XcodeStrategy(),
            new MiscStrategy()
        };
        var engine = new TreeEngine(activeStrategies);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        // Act
        engine.Print(_tempRoot);
        string output = sw.ToString();

        // Assert - node_modules should now be visible
        Assert.Contains("node_modules", output);

        // Assert - .NET noise must still remain hidden
        Assert.DoesNotContain(".vs", output);
        Assert.DoesNotContain("bin", output);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }
}