namespace WW.VV.Tests.Generated.Linux.FUSE.Native.Core.Tests.IO.WriteFile3
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class WriteFileContent2: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Writes with interleaving long undefined segments on new file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/Native/Core/Tests/IO/WriteFile3/WriteFileContent2/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.WriteFile3.WriteFileContent2, () => global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
