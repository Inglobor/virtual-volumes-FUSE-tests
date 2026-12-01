namespace WW.VV.Tests.Generated.Linux.FUSE.Native.Default.HelloWorld
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateAndBuildSampleApplication2: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Create, build, restart filesystem, and run dotnet 'HelloWorld' application")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/Native/Default/HelloWorld/CreateAndBuildSampleApplication2/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::Default.HelloWorld.CreateAndBuildSampleApplication2, () => global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
