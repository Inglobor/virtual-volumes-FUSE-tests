namespace WW.VV.Tests.Generated.Linux.VV.Tests.Integration.Default.LargeWrite
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class WriteVeryLargeFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Writes large file into the workspace")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Tests/Integration/Default/LargeWrite/WriteVeryLargeFile/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Tests.Integration.Default.LargeWrite.WriteVeryLargeFile, global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper);
			}
		}
	}
}
