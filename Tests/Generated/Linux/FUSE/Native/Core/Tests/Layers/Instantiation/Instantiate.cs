namespace WW.VV.Tests.Generated.Linux.FUSE.Native.Core.Tests.Layers.Instantiation
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Instantiate: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "[VV] Instantiate a file")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/Native/Core/Tests/Layers/Instantiation/Instantiate/Core_Tests_Layers_Instantiation_ConstructVVWrapper")]
		public void Core_Tests_Layers_Instantiation_ConstructVVWrapper()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Core.Tests.Layers.Instantiation.ConstructVVWrapper(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Layers.Instantiation.Instantiate, () => global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
