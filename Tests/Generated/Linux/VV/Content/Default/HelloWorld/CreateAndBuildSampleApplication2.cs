namespace WW.VV.Tests.Generated.Linux.VV.Default.HelloWorld
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class CreateAndBuildSampleApplication2: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Create, build, restart filesystem, and run dotnet 'HelloWorld' application")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/VV/Content/Default/HelloWorld/CreateAndBuildSampleApplication2/Wrappers_VV_Factory_CreateMinimalWrapper")]
		public void Wrappers_VV_Factory_CreateMinimalWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				RunTest(global::Default.HelloWorld.CreateAndBuildSampleApplication2, global::WW.VV.Wrappers.VV.Factory.CreateMinimalWrapper);
			}
		}
	}
}
