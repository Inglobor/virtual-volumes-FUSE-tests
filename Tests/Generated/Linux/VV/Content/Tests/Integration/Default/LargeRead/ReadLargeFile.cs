namespace WW.VV.Tests.Generated.Linux.VV.Tests.Integration.Default.LargeRead
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ReadLargeFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Reads large file from the workspace")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Tests/Integration/Default/LargeRead/ReadLargeFile/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Tests.Integration.Default.LargeRead.ReadLargeFile, global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper, new global::WW.VV.Tests.Integration.Default.LargeRead.Setup());
			}
		}
	}
}
