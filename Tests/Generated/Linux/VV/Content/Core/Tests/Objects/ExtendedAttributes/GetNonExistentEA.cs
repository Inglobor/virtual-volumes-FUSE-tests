namespace WW.VV.Tests.Generated.Linux.VV.Core.Tests.Objects.ExtendedAttributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class GetNonExistentEA: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Get attribute on new file without attributes")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Core/Tests/Objects/ExtendedAttributes/GetNonExistentEA/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.ExtendedAttributes.GetNonExistentEA, global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper);
			}
		}
	}
}
