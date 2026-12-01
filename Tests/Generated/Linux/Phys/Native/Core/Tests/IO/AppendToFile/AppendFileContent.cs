namespace WW.VV.Tests.Generated.Linux.Phys.Native.Core.Tests.IO.AppendToFile
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class AppendFileContent: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Append file content")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Core/Tests/IO/AppendToFile/AppendFileContent/Core_Tests_IO_AppendToFile_ConstructWinApiAdapter")]
		public void Core_Tests_IO_AppendToFile_ConstructWinApiAdapter()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.IO.AppendToFile.AppendFileContent, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Core.Tests.IO.AppendToFile.ConstructWinApiAdapter()));
			}
		}
	}
}
