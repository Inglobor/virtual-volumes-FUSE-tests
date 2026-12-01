using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Core;
using WW.VV.Tests.Common;
using WW.VV.Tests.Integration.Default;

namespace VV.Tests.Integration.DevRunner
{
    [TestClass]
    public static class EntryPoint
    {
        [TestMethod]
        public static async Task Main(string[] _)
        {
            TestCaseBase.EnableLogging();

            RunPlatformTests();
        }

        private static void RunPlatformTests()
        {
            if (OperatingSystem.IsLinux())
            {
                RunLinuxPlatformTests();
            }
        }

        [SupportedOSPlatform("linux")]
        private static void RunLinuxPlatformTests()
        {
            new WW.VV.Tests.Generated.Linux.FUSE.DotNet.Core.Tests.Objects.CreateAlways.VolumeTest_StaticLayer_Dispositions_File_ExistingImpl_1().Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS4();
        }
    }
}
