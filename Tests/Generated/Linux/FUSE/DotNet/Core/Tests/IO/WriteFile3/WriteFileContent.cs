namespace WW.VV.Tests.Generated.Linux.FUSE.DotNet.Core.Tests.IO.WriteFile3
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class WriteFileContent: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Writes with interleaving short undefined segments on new file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/DotNet/Core/Tests/IO/WriteFile3/WriteFileContent/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.IO.WriteFile3.WriteFileContent, () => global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
