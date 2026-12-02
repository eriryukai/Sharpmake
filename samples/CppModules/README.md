# C++ modules

This sample uses Visual Studio 2026, the v145 toolset, and C++20.

| Project | What it demonstrates |
| --- | --- |
| `ModuleProvider` | `EnableCppModules` discovers `Seed.ixx` and `Offset.cppm`. `SourceFilesCompileAsCppModule` marks `Adjustment.cpp` as an interface. The ordinary `Seed.cpp` implements `Sample.Seed`. |
| `ModuleConsumer` | A static library imports all three public modules in `ModuleTotal.cpp`. `ForceProjectReferences` gives MSBuild a reference to the producer and `LinkLibraryDependencies.Disable` keeps the producer's `.lib` out of the consumer archive. |
| `ModuleDemo` | The executable links both static libraries and prints `Module total = 42`. |

The provider's `AllProjectBMIsArePublic` and `PublicModuleDirectories` settings expose interfaces under `ModuleProvider/Public` to projects that reference it.

From the Sharpmake repository root, build the generator and run the sample with the repository's sample runner.

```powershell
dotnet build Sharpmake.Application -c Release
./RunSample.ps1 -sampleName CppModules -configuration debug -framework net8.0
```

To inspect or build the generated solution directly, generate it with `RunSharpmake.ps1`. The solution and projects appear under `samples/CppModules/projects`.

```powershell
./RunSharpmake.ps1 -workingDirectory samples/CppModules -sharpmakeFile CppModules.sharpmake.cs -framework net8.0
```
