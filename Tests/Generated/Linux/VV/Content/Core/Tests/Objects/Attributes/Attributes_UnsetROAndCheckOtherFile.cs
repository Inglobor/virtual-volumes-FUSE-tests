namespace WW.VV.Tests.Generated.Linux.VV.Core.Tests.Objects.Attributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Attributes_UnsetROAndCheckOtherFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Unset RO attribute on existing RO file and ensure neighbour file object still exists")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Core/Tests/Objects/Attributes/Attributes_UnsetROAndCheckOtherFile/Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__2")]
		public void Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__2()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_UnsetROAndCheckOtherFile, global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC_RO__2);
			}
		}
	}
}
