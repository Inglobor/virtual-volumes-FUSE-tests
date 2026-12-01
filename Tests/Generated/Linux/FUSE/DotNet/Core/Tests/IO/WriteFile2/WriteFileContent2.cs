namespace WW.VV.Tests.Generated.Linux.FUSE.DotNet.Core.Tests.IO.WriteFile2
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class WriteFileContent2: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Writes with interleaving undefined segments on existing file, using 'OpenAlways' disposition")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/DotNet/Core/Tests/IO/WriteFile2/WriteFileContent2/Core_Tests_IO_WriteFile2_ConstructVVWrapper")]
		public void Core_Tests_IO_WriteFile2_ConstructVVWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Core.Tests.IO.WriteFile2.ConstructVVWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.WriteFile2.WriteFileContent2, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
