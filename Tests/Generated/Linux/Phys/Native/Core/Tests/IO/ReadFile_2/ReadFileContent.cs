namespace WW.VV.Tests.Generated.Linux.Phys.Native.Core.Tests.IO.ReadFile_2
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadFileContent: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Read")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Core/Tests/IO/ReadFile_2/ReadFileContent/Core_Tests_IO_ReadFile_2_ConstructNtfsWrapper")]
		public void Core_Tests_IO_ReadFile_2_ConstructNtfsWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.IO.ReadFile_2.ReadFileContent, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Core.Tests.IO.ReadFile_2.ConstructNtfsWrapper()));
			}
		}
	}
}
