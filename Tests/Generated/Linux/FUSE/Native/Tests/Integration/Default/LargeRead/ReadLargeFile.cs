namespace WW.VV.Tests.Generated.Linux.FUSE.Native.Tests.Integration.Default.LargeRead
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadLargeFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Reads large file from the workspace")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/Native/Tests/Integration/Default/LargeRead/ReadLargeFile/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Tests.Integration.Default.LargeRead.ReadLargeFile, () => global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper.Construct(wrapper), new global::WW.VV.Tests.Integration.Default.LargeRead.Setup());
			}
		}
	}
}
