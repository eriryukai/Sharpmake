// Copyright (c) Ubisoft. All Rights Reserved.
// Licensed under the Apache 2.0 License. See LICENSE.md in the project root for license information.

using Sharpmake;

namespace CppModulesSample
{
    public abstract class CppModulesProject : Project
    {
        protected CppModulesProject(string name)
        {
            Name = name;
            SourceRootPath = @"[project.SharpmakeCsPath]\codebase\[project.Name]";
            EnableCppModules = true;
            AddTargets(new Target(Platform.win64, DevEnv.vs2026, Optimization.Debug | Optimization.Release));
        }

        [Configure]
        public void ConfigureProject(Configuration conf, Target target)
        {
            conf.ProjectPath = @"[project.SharpmakeCsPath]\projects";
            conf.IntermediatePath = @"[conf.ProjectPath]\obj\[project.Name]\[conf.Name]";
            conf.TargetPath = @"[conf.ProjectPath]\output\[conf.Name]";
            conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
            conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.CPP20);
        }
    }

    [Generate]
    public class ModuleProvider : CppModulesProject
    {
        public ModuleProvider() : base("ModuleProvider")
        {
            // Publish the compiled interfaces for sources in Public to referencing projects.
            CustomProperties.Add("AllProjectBMIsArePublic", "false");
            CustomProperties.Add("PublicModuleDirectories", @"$(ProjectDir)..\codebase\ModuleProvider\Public");
        }

        [Configure]
        public void ConfigureProvider(Configuration conf, Target target)
        {
            conf.Output = Configuration.OutputType.Lib;
            // The .ixx and .cppm interfaces are discovered automatically.
            conf.SourceFilesCompileAsCppModule.Add(@"Public\Adjustment.cpp");
        }
    }

    [Generate]
    public class ModuleConsumer : CppModulesProject
    {
        public ModuleConsumer() : base("ModuleConsumer") { }

        [Configure]
        public void ConfigureConsumer(Configuration conf, Target target)
        {
            conf.Output = Configuration.OutputType.Lib;
            conf.IncludePaths.Add("[project.SourceRootPath]");
            conf.AddPublicDependency<ModuleProvider>(target);

            // Build the provider and expose its module interfaces to this library.
            conf.ForceProjectReferences = true;
            // The executable links the provider through the public dependency above.
            conf.Options.Add(Options.Vc.Linker.LinkLibraryDependencies.Disable);
        }
    }

    [Generate]
    public class ModuleDemo : CppModulesProject
    {
        public ModuleDemo() : base("ModuleDemo") { }

        [Configure]
        public void ConfigureDemo(Configuration conf, Target target)
        {
            conf.Output = Configuration.OutputType.Exe;
            conf.AddPrivateDependency<ModuleConsumer>(target);
        }
    }

    [Generate]
    public class CppModulesSolution : Solution
    {
        public CppModulesSolution()
        {
            Name = "CppModules";
            AddTargets(new Target(Platform.win64, DevEnv.vs2026, Optimization.Debug | Optimization.Release));
        }

        [Configure]
        public void ConfigureSolution(Configuration conf, Target target)
        {
            conf.SolutionPath = @"[solution.SharpmakeCsPath]\projects";
            conf.AddProject<ModuleDemo>(target);
        }
    }

    public static class Main
    {
        [Sharpmake.Main]
        public static void SharpmakeMain(Arguments arguments)
        {
            KitsRootPaths.SetUseKitsRootForDevEnv(DevEnv.vs2026, KitsRootEnum.KitsRoot10, Options.Vc.General.WindowsTargetPlatformVersion.v10_0_26100_0);
            arguments.Generate<CppModulesSolution>();
        }
    }
}
