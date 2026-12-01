namespace WW.VV.Tests.Generated.Linux.Phys.DotNet.Core.Tests.IO.ReadFile
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadFileContent: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Read file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/DotNet/Core/Tests/IO/ReadFile/ReadFileContent/Core_Tests_IO_ReadFile_ConstructNtfsWrapper")]
		public void Core_Tests_IO_ReadFile_ConstructNtfsWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.IO.ReadFile.ReadFileContent, () => new global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper(global::WW.VV.Core.Tests.IO.ReadFile.ConstructNtfsWrapper()));
			}
		}
	}
}
