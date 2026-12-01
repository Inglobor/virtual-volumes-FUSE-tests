using System.Reflection;
using System.Text;

using WW.VV.Tests.Common;

using Microsoft.Extensions.Logging;

namespace WW.VV.Tests.Generator.FUSE;

public class Generator: WW.VV.Tests.Generator.Generator
{
    public Generator(ILogger logger):
        base(logger)
    {
    }

    //const string GeneratedContentRootArg = "ContentRoot";
    //const string ConfigArg = "Config";

    //const string ignoredPrefix = "WW.VV.";

    //private GeneratorConfiguration? m_GeneratorConfig;
    //private string m_ContentRoot;

    protected override bool TryGenerateTestForVirtualContent(ConfigEntry config, TestCaseMetadata testCase, StringBuilder testFileBody, string sourceMethodLabel, Tests.Generator.TestSetupContext setupContext, string testCaseLogicalPath)
    {
        bool generatedAnything = false;

        switch (config.VolumeIo)
        {
            case "FUSE":
                generatedAnything |= TryGenerateFuseTest(config, testCase, testFileBody, sourceMethodLabel, setupContext, testCaseLogicalPath);

                break;

            default:
                generatedAnything = base.TryGenerateTestForVirtualContent(config, testCase, testFileBody, sourceMethodLabel, setupContext, testCaseLogicalPath);
                break;
        }

        return generatedAnything;
    }

        private bool TryGenerateFuseTest(ConfigEntry config, TestCaseMetadata testCase, StringBuilder testFileBody, string sourceMethodLabel, TestSetupContext setupContext, string logicalPath)
    {
        if (config.OS != TargetOS.Linux)
        {
            // TODO Move this check to upper code, should not happen in this loop
            LogError("Unsupported generation setup - FUSE on non-lINUX");

            return false;
        }

        Assert.AreEqual(config.OS, TargetOS.Linux);

        if (testCase.IsCompatible(setupContext.Setup, Array.Empty<string>()) == false)
        {
            return false;
        }

        (string fullSetupPath, string genSetupPath) = GetSetupPath(setupContext.Setup);
        string testLabel;

        if (setupContext.Setup.Platform == WW.VV.Tests.Common.VolumeIoAdapter.Unknown)
        {
            testLabel = (setupContext.Setup.PlatformTag == null) ? $"{sourceMethodLabel}" : $"{setupContext.Setup.PlatformTag} {sourceMethodLabel}";
        }
        else
        {
            testLabel = $"[{setupContext.Setup.Platform}] {sourceMethodLabel}";
        }

        string customizationTagArg = ((testCase.Customization == null) ? string.Empty : $", new global::{testCase.Namespace}.{testCase.Customization.Type.Name}()");

        // What I want here is:
        // - VV volume at the bottom
        // - FUSE wrapper on top of it
        // - DotNet wrapper on top of "regular file system root path"

        // FUSE is Linux-only atm.
        testFileBody.AppendLine($"\t\t[System.Runtime.Versioning.SupportedOSPlatform(\"linux\")]");

        testFileBody.AppendLine($"\t\t[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = \"{testLabel}\")]");
        testFileBody.AppendLine($"\t\t[WW.VV.Tests.Common.Attributes.Generated(LogicalPath=\"{logicalPath}\")]");
        testFileBody.AppendLine($"\t\tpublic void {genSetupPath.Replace('.', '_')}()");
        testFileBody.AppendLine("\t\t{");
        testFileBody.AppendLine("\t\t\tusing (new global::WW.VV.Tests.Common.TestMonitoringScope())");
        testFileBody.AppendLine("\t\t\t{");

        testFileBody.AppendLine($"\t\t\t\tvar wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::{fullSetupPath}(), GetTestSpecificPath());");

        // TODO check this in upper levels
        // Assert.IsTrue(config.OsIo == OsIoAdapter.None || config.OsIo == OsIoAdapter.DotNet);

        if (config.OsIo == OsIoAdapter.DotNet)
        {
            testFileBody.AppendLine($"\t\t\t\tRunTestNoCheck(global::{testCase.FullPath}, () => global::WW.VV.Wrappers.NTFS.{nameof(Wrappers.NTFS.DotNetFileSystemWrapper)}.Construct(wrapper){customizationTagArg});");
        }
        else
        {
            testFileBody.AppendLine($"\t\t\t\tRunTestNoCheck(global::{testCase.FullPath}, () => global::WW.VV.Wrappers.POSIX.{nameof(Wrappers.POSIX.PosixFileSystemWrapper)}.Construct(wrapper){customizationTagArg});");
        }

        testFileBody.AppendLine("\t\t\t}");
        testFileBody.AppendLine("\t\t}");

        Console.WriteLine($"\tAdding '{genSetupPath.Replace('.', '_')}'...");

        return true;
    }
}