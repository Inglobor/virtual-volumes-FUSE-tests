namespace WW.VV.Tests.Generated.Linux.Phys.Native.Tests.Integration.Default.LargeRead
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadLargeFile: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Reads large file from the workspace")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Tests/Integration/Default/LargeRead/ReadLargeFile/Wrappers_NTFS_Factory_CreateMinimalWrapper")]
		public void Wrappers_NTFS_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Tests.Integration.Default.LargeRead.ReadLargeFile, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Wrappers.NTFS.Factory.CreateMinimalWrapper()), new global::WW.VV.Tests.Integration.Default.LargeRead.Setup());
			}
		}
	}
}
