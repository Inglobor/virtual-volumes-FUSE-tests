namespace WW.VV.Tests.Generated.Linux.Phys.DotNet.Tests.Integration.Default.ParallelFiles
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateFilesInParallel: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] Create large number of files in directory structure in parallel")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/DotNet/Tests/Integration/Default/ParallelFiles/CreateFilesInParallel/Wrappers_NTFS_Factory_CreateMinimalWrapper")]
		public void Wrappers_NTFS_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Tests.Integration.Default.ParallelFiles.CreateFilesInParallel, () => new global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper(global::WW.VV.Wrappers.NTFS.Factory.CreateMinimalWrapper()));
			}
		}
	}
}
