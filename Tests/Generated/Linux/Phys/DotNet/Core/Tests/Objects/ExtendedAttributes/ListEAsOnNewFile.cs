namespace WW.VV.Tests.Generated.Linux.Phys.DotNet.Core.Tests.Objects.ExtendedAttributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ListEAsOnNewFile: WW.VV.Tests.Common.TestCaseBase
	{
	[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[NTFS] List attributes on new file without attributes")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/Phys/DotNet/Core/Tests/Objects/ExtendedAttributes/ListEAsOnNewFile/Wrappers_NTFS_Factory_CreateMinimalWrapper")]
		public void Wrappers_NTFS_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.ExtendedAttributes.ListEAsOnNewFile, () => new global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper(global::WW.VV.Wrappers.NTFS.Factory.CreateMinimalWrapper()));
			}
		}
	}
}
