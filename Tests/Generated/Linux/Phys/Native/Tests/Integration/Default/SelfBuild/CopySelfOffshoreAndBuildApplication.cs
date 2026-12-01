namespace WW.VV.Tests.Generated.Linux.Phys.Native.Tests.Integration.Default.SelfBuild
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CopySelfOffshoreAndBuildApplication: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Copy VV code to temp space and build it without errors")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Tests/Integration/Default/SelfBuild/CopySelfOffshoreAndBuildApplication/Wrappers_NTFS_Factory_CreateMinimalWrapper")]
		public void Wrappers_NTFS_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Tests.Integration.Default.SelfBuild.CopySelfOffshoreAndBuildApplication, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Wrappers.NTFS.Factory.CreateMinimalWrapper()));
			}
		}
	}
}
