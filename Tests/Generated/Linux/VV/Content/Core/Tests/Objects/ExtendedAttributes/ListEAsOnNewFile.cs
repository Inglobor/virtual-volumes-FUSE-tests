namespace WW.VV.Tests.Generated.Linux.VV.Core.Tests.Objects.ExtendedAttributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class ListEAsOnNewFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] List attributes on new file without attributes")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Core/Tests/Objects/ExtendedAttributes/ListEAsOnNewFile/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.ExtendedAttributes.ListEAsOnNewFile, global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper);
			}
		}
	}
}
