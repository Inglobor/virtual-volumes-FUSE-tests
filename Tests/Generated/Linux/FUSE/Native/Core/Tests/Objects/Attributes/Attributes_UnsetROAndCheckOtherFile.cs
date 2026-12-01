namespace WW.VV.Tests.Generated.Linux.FUSE.Native.Core.Tests.Objects.Attributes
{
	[Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
	public class Attributes_UnsetROAndCheckOtherFile: WW.VV.Tests.Common.TestCaseBase
	{
		[System.Runtime.Versioning.SupportedOSPlatform("linux")]
		[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod(DisplayName = "VV Unset RO attribute on existing RO file and ensure neighbour file object still exists")]
		[WW.VV.Tests.Common.Attributes.Generated(LogicalPath="/Linux/FUSE/Native/Core/Tests/Objects/Attributes/Attributes_UnsetROAndCheckOtherFile/Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__2")]
		public void Layers_LocalMirror_Tests_Setups_LM_L__ABC_RO__2()
		{
			using (new global::WW.VV.Tests.Common.TestMonitoringScope())
			{
				var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC_RO__2(), GetTestSpecificPath());
				RunTestNoCheck(global::WW.VV.Core.Tests.Objects.Attributes.Attributes_UnsetROAndCheckOtherFile, () => global::WW.VV.Wrappers.POSIX.PosixFileSystemWrapper.Construct(wrapper));
			}
		}
	}
}
