namespace WW.VV.Tests.Generated.Linux.Phys.Native.Core.Tests.IO.WriteFile2
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class WriteFileContent2: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Writes with interleaving undefined segments on existing file, using 'OpenAlways' disposition")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Core/Tests/IO/WriteFile2/WriteFileContent2/Core_Tests_IO_WriteFile2_ConstructNtfsWrapper")]
		public void Core_Tests_IO_WriteFile2_ConstructNtfsWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.IO.WriteFile2.WriteFileContent2, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Core.Tests.IO.WriteFile2.ConstructNtfsWrapper()));
			}
		}
	}
}
