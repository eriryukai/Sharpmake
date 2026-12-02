// Copyright (c) Ubisoft. All Rights Reserved.
// Licensed under the Apache 2.0 License. See LICENSE.md in the project root for license information.

using System.IO;
using System.Linq;
using System.Xml.Linq;
using NUnit.Framework;

namespace Sharpmake.UnitTests
{
    public class CppModuleGenerationTests : GeneratedOutputTestBase
    {
        public CppModuleGenerationTests()
            : base(typeof(CppModuleProjects.ModulesEnabledProject).Namespace)
        {
        }

        [TestCase("ModulesEnabledProject", true)]
        [TestCase("ModulesDisabledProject", false)]
        public void Vcxproj_ModuleSupportIsOptIn(string projectName, bool enabled)
        {
            var project = XDocument.Parse(GeneratedFile(projectName + ".vcxproj")).Root;
            XNamespace ns = project.Name.Namespace;
            var compileDefaults = project.Elements(ns + "ItemDefinitionGroup")
                .Elements(ns + "ClCompile").ToList();
            var moduleSources = project.Elements(ns + "ItemGroup").Elements(ns + "ClCompile")
                .Where(item => ((string)item.Attribute("Include"))?.EndsWith("Interface.ixx", System.StringComparison.OrdinalIgnoreCase) == true);

            Assert.That(compileDefaults, Has.Count.EqualTo(2));
            foreach (var defaults in compileDefaults)
            {
                Assert.That((string)defaults.Element(ns + "ScanSourceForModuleDependencies"),
                    Is.EqualTo(enabled ? "true" : null));
            }

            Assert.That(moduleSources.Count(), Is.EqualTo(enabled ? 1 : 0));
        }
    }

    namespace CppModuleProjects
    {
        public abstract class ModuleTestProject : Project
        {
            protected ModuleTestProject()
            {
                SourceRootPath = Path.Combine(Directory.GetCurrentDirectory(), GetType().Name);
                Util.AddNewFakeFile(Util.PathMakeStandard(Path.Combine(GetType().Name, "Interface.ixx")), 0);
                AddTargets(new Target(Platform.win64, DevEnv.vs2026, Optimization.Debug | Optimization.Release));
            }

            [Configure]
            public void ConfigureAll(Configuration conf, Target target)
            {
                conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.CPP20);
            }
        }

        [Generate]
        public class ModulesEnabledProject : ModuleTestProject
        {
            public ModulesEnabledProject()
            {
                EnableCppModules = true;
            }
        }

        [Generate]
        public class ModulesDisabledProject : ModuleTestProject
        {
        }
    }
}
