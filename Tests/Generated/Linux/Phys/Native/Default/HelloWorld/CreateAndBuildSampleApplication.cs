namespace WW.VV.Tests.Generated.Linux.Phys.Native.Default.HelloWorld
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateAndBuildSampleApplication: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Create, build, and run dotnet 'HelloWorld' application")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Default/HelloWorld/CreateAndBuildSampleApplication/Wrappers_NTFS_Factory_CreateMinimalWrapper")]
		public void Wrappers_NTFS_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::Default.HelloWorld.CreateAndBuildSampleApplication, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Wrappers.NTFS.Factory.CreateMinimalWrapper()));
			}
		}
	}
}
