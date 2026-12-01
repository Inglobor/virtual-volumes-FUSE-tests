namespace WW.VV.Tests.Generated.Linux.Phys.Native.Core.Tests.Objects.CreateAlways
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class VolumeTest_StaticLayer_Dispositions_File_ExistingImpl_1: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "NTFS VolumeTest_StaticLayer_Dispositions_File_ExistingImpl_1")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Core/Tests/Objects/CreateAlways/VolumeTest_StaticLayer_Dispositions_File_ExistingImpl_1/Core_Tests_Objects_Delete_CreateWrapper_NTFS_File_ExistingReadOnly")]
		public void Core_Tests_Objects_Delete_CreateWrapper_NTFS_File_ExistingReadOnly()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.CreateAlways.VolumeTest_StaticLayer_Dispositions_File_ExistingImpl_1, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Core.Tests.Objects.Delete.CreateWrapper_NTFS_File_ExistingReadOnly()));
			}
		}
	}
}
