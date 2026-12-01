namespace WW.VV.Tests.Generated.Linux.FUSE.DotNet.Core.Tests.IO.ReadFile_4
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Read test content (TestContent1)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/DotNet/Core/Tests/IO/ReadFile_4/ReadFile/Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS1")]
		public void Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS1()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.LM_L__ABC_RO_TC1_CS1(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.ReadFile_4.ReadFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Read test content (TestContent1)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/DotNet/Core/Tests/IO/ReadFile_4/ReadFile/Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS3")]
		public void Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS3()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.LM_L__ABC_RO_TC1_CS3(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.ReadFile_4.ReadFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Read test content (TestContent1)")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/DotNet/Core/Tests/IO/ReadFile_4/ReadFile/Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS4")]
		public void Layers_PerforceMirror_Tests_Setups_LM_L__ABC_RO_TC1_CS4()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Layers.PerforceMirror.Tests.Setups.LM_L__ABC_RO_TC1_CS4(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.ReadFile_4.ReadFile, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
