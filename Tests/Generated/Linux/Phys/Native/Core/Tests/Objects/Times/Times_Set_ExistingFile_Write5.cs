namespace WW.VV.Tests.Generated.Linux.Phys.Native.Core.Tests.Objects.Times
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Times_Set_ExistingFile_Write5: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Visibility of updated write time on file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/Native/Core/Tests/Objects/Times/Times_Set_ExistingFile_Write5/Core_Tests_Objects_CoreTestBase_CreateWrapper_NTFS_File_Existing")]
		public void Core_Tests_Objects_CoreTestBase_CreateWrapper_NTFS_File_Existing()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.Times.Times_Set_ExistingFile_Write5, () => new global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper(global::WW.VV.Core.Tests.Objects.CoreTestBase.CreateWrapper_NTFS_File_Existing()));
			}
		}
	}
}
