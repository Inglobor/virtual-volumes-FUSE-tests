using Microsoft.Extensions.Logging;

using System.Runtime.Versioning;

using WW.VV.Wrappers.NTFS;

namespace WW.VV.Wrappers.Fuse_VV
{
    [SupportedOSPlatform("linux")]
    public class FuseVolumeFileSystemWrapper : WindowsFileSystemWrapperBase
    {
        private WW.VV.Adapters.Common.IVirtualVolume m_Volume;

        public override string ID => "WindowsVolume";

        /// <summary>
        /// Creates a Fuse wrapper on top of VV one.
        /// </summary>
        public static FuseVolumeFileSystemWrapper Create(WW.VV.Adapters.Common.IVirtualVolume volume, ILogger logger)
        {
            return new FuseVolumeFileSystemWrapper(volume, logger);
        }

        public static string TempPathRoot = Path.GetTempPath();

        public FuseVolumeFileSystemWrapper(WW.VV.Adapters.Common.IVirtualVolume volume, ILogger? logger, object? tag = null) :
            base(volume.MountPath, tag, logger: logger, deleteContents: false)
        {
            m_Volume = volume;
            m_Volume.Failure += OnVolumeFailure;

            Logger.LogInformation("Fuse-VV volume: initialized.");
        }

        private void OnVolumeFailure(string message)
        {
            Logger.LogWarning("Inner volume failed: {message}", message);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.LogInformation("Fuse-VV volume: disposing...");

                m_Volume.Failure -= OnVolumeFailure;
                m_Volume?.Dispose();
                m_Volume = null;

                Logger.LogInformation("Fuse-VV volume: adapter disposed.");
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// <see cref="WindowsFileSystemWrapperBase.Restart"/>
        /// </summary>
        /// <remarks>
        /// Implemented by shutting down the Fuse-VV volume completely, serializing internal VV volume, deserializing it again, and creating new Fuse-VV volume around it.
        /// </remarks>
        public override void Restart()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            m_Volume.Failure -= OnVolumeFailure;
            m_Volume.Dispose();
            m_Volume = null;
        }
    }
}