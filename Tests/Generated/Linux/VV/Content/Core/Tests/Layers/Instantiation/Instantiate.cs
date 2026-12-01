namespace WW.VV.Tests.Generated.Linux.VV.Core.Tests.Layers.Instantiation
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Instantiate: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Instantiate a file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Core/Tests/Layers/Instantiation/Instantiate/Core_Tests_Layers_Instantiation_ConstructVVWrapper")]
		public void Core_Tests_Layers_Instantiation_ConstructVVWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::WW.VV.Core.Tests.Layers.Instantiation.Instantiate, global::WW.VV.Core.Tests.Layers.Instantiation.ConstructVVWrapper);
			}
		}
	}
}
