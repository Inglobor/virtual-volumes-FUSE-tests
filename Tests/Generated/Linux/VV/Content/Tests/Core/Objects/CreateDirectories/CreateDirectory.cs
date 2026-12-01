namespace WW.VV.Tests.Generated.Linux.VV.Tests.Core.Objects.CreateDirectories
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateDirectory: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Creates directories")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Tests/Core/Objects/CreateDirectories/CreateDirectory/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Tests.Core.Objects.CreateDirectories.CreateDirectory, global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper);
			}
		}
	}
}
