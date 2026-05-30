# PTree

A simple customizable command-line utility for Windows that generates tree visualizations of your projects.

The filtering is built around the strategy architecture, extend by adding new strategies.

## Built-in Filters

PTree includes filters for the most common project types:

- `dotnet` - Filters out `bin/`, `obj/`, `.vs/`, and `*.user` files.
- `node` - Filters out `node_modules/`.
- `python` - Filters out `__pycache__/`, `.venv/`, `*.pyc`, and `.pytest_cache/`.
- `xcode` - Filters out `*.xcodeproj/` and `xcuserdata/`.
- `misc` - Filters out `.git/`, `.DS_Store`, and system log folders.

## Setup

```bash
# Clone the repository

cd ptree
```

Build and publish:

**Via Visual Studio:**
1. Right-click the `ptree` project and select **Publish...**
2. Select **Folder** as the target.
3. Configure the profile settings:
   - **Configuration:** Release | Any CPU
   - **Deployment Mode:** Framework-dependent
   - **Target Runtime:** `win-x64`
   - **File publish options:** Check **Produce single file**
4. Click **Save**, then **Publish**.

Once published, copy the executable to your personal bin folder:

```powershell
Copy-Item .\ptree\bin\Release\net10.0\win-x64\publish\ptree.exe -Destination C:\Users\<YourUsername>\bin\
```

As long as `C:\Users\<YourUsername>\bin` is in your `PATH`, PTree will be available from any terminal.

## Running

Print a clean tree of your current directory:

```powershell
ptree
```

To expose files normally hidden by a specific filter (e.g. Node):

```powershell
ptree --allow node
```

## Project Structure

```
Solution 'ptree'
│
├───ptree (Main Console Application)
│   │   IFilterStrategy.cs
│   │   Program.cs
│   │   ptree.csproj
│   │
│   ├───Core
│   │       TreeEngine.cs
│   │
│   └───Strategies
│           DotNetStrategy.cs
│           MiscStrategy.cs
│           NodeStrategy.cs
│           PythonStrategy.cs
│           XcodeStrategy.cs
│
└───ptree.Tests (xUnit Test Project)
    │   ptree.Tests.csproj
    │   TreeEngineIntegrationTests.cs
    │
    └───Strategies
            DotNetStrategyTests.cs
            MiscStrategyTests.cs
            NodeStrategyTests.cs
            PythonStrategyTests.cs
            XcodeStrategyTests.cs
```
