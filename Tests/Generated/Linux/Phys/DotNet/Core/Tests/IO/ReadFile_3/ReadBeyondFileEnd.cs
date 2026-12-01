namespace WW.VV.Tests.Generated.Linux.Phys.DotNet.Core.Tests.IO.ReadFile_3
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadBeyondFileEnd: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Read beyond end")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/DotNet/Core/Tests/IO/ReadFile_3/ReadBeyondFileEnd/Core_Tests_IO_ReadFile_3_ConstructNtfsWrapper")]
		public void Core_Tests_IO_ReadFile_3_ConstructNtfsWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.IO.ReadFile_3.ReadBeyondFileEnd, () => new global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper(global::WW.VV.Core.Tests.IO.ReadFile_3.ConstructNtfsWrapper()));
			}
		}
	}
}
