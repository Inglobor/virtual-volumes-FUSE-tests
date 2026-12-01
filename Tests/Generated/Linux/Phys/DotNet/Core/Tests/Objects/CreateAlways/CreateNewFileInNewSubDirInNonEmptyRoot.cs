namespace WW.VV.Tests.Generated.Linux.Phys.DotNet.Core.Tests.Objects.CreateAlways
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateNewFileInNewSubDirInNonEmptyRoot: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] CreateNewFileInNewSubDirInNonEmptyRoot")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/DotNet/Core/Tests/Objects/CreateAlways/CreateNewFileInNewSubDirInNonEmptyRoot/Core_Tests_Objects_CoreTestBase_CreateWrapper_NTFS_File_Existing")]
		public void Core_Tests_Objects_CoreTestBase_CreateWrapper_NTFS_File_Existing()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.CreateAlways.CreateNewFileInNewSubDirInNonEmptyRoot, () => new global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper(global::WW.VV.Core.Tests.Objects.CoreTestBase.CreateWrapper_NTFS_File_Existing()));
			}
		}
	}
}
