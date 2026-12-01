using WW.VV.Wrappers.Common;
using WW.VV.Core;
using Microsoft.Extensions.Logging;
using System.Runtime.Versioning;
using WW.VV.Adapters.FUSE;
using WW.VV.Common.Paths;
using WW.VV.Wrappers.VV;

namespace WW.VV.Wrappers.Fuse_VV
{
    [SupportedOSPlatform("linux")]
    public class Fuse_VVFileSystemWrapper : Tmp_ContentLayer, IDisposable
    {
        private Adapter m_Adapter;

        public virtual string ID => "FUSE";

        protected readonly string m_TestSpaceRoot;

        public string Root => m_TestSpaceRoot;

        public object? Tag { get; private set; }

        public ILogger Logger { get; init; }

        /// <summary>
        /// Creates a FUSE wrapper on top of VV adapter.
        /// </summary>
        public static Fuse_VVFileSystemWrapper Create(VvApiContentAdapter baseWrapper, string suffix, object? tag = null, ILogger? logger = null)
        {
            (Adapters.Common.IAdapterVolume Volume, IObjectNameProvider ObjectNameProvider, Cache? Cache, List<IDisposable> Disposables) contents = baseWrapper.Decompose();

            var wrapper = new Fuse_VVFileSystemWrapper(suffix, contents.Volume, contents.ObjectNameProvider, logger, tag ?? baseWrapper.Tag, contents.Disposables, storagePath: baseWrapper.StoragePath, cache: contents.Cache);

            return wrapper;
        }

        public static string TempPathRoot = Path.GetTempPath();

        private List<IDisposable>? m_Disposables;

        private string? m_RestartStoragePath;
        private Cache? m_RestartCache;

        public Fuse_VVFileSystemWrapper(string testSpaceRootSuffix, Adapters.Common.IAdapterVolume volume, IObjectNameProvider objectNameProvider, ILogger? logger, object? tag = null, List<IDisposable>? disposables = null, string? storagePath = null, Cache? cache = null)
        {
            Logger = logger ?? NullLogger.Instance;
            m_TestSpaceRoot = $"{TempPathRoot}VV_Debug{Path.DirectorySeparatorChar}FUSE{testSpaceRootSuffix}";

            m_RestartCache = cache;
            m_RestartStoragePath = storagePath;

            if (true)
            {
                DeleteTestRoot();
            }

            Tag = tag;

            Logger.LogInformation("FUSE volume: initializing...");

            System.Diagnostics.Debug.Assert(testSpaceRootSuffix != null);

            m_Adapter = Adapter.ConstructAdapter(m_TestSpaceRoot, volume, objectNameProvider, Logger, null);
            m_Adapter.AdapterFailure += OnAdapterFailure;

            Logger.LogInformation("FUSE volume: adapter initializing...");

            m_Adapter.WaitForInit();

            Logger.LogInformation("FUSE volume: initialized.");

            m_Disposables = disposables;
        }

        protected void DeleteTestRoot()
        {
//#warning TODO: I may need to attempt unmount first instead of this - or time the IO done here, as it seems it can stall when FUSE volume has no handler in UM.
//            {
//                using Process umount = System.Diagnostics.Process.Start("umount", m_TestSpaceRoot);

//                umount.WaitForExit();
//                Logger.LogTrace("Attempted umount on {Path}: {Result}", m_TestSpaceRoot, umount.ExitCode);
//            }

            if (Directory.Exists(m_TestSpaceRoot))
            {
                DirectoryInfo info = new(m_TestSpaceRoot);

                if (info.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    info.Delete();
                }
                else
                {
                    try
                    {
                        foreach (var file in Directory.EnumerateFiles(m_TestSpaceRoot, String.Empty, SearchOption.AllDirectories))
                        {
                            File.SetAttributes(file, FileAttributes.Normal);
                        }
                    }
                    catch (DirectoryNotFoundException)
                    {
                    }

                    Directory.Delete(m_TestSpaceRoot, true);
                }
            }
        }


        protected bool m_DisposedValue;

        ~Fuse_VVFileSystemWrapper()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.LogInformation("FUSE volume: disposing...");

                m_Adapter.AdapterFailure -= OnAdapterFailure;
                m_Adapter?.Dispose();
                m_Adapter = null;

                Logger.LogInformation("FUSE volume: adapter disposed.");

                if (m_Disposables != null)
                {
                    foreach (var disposable in m_Disposables)
                    {
                        disposable.Dispose();
                    }
                }
            }
        }

        /// <summary>
        /// <see cref="WindowsFileSystemWrapperBase.Restart"/>
        /// </summary>
        /// <remarks>
        /// Implemented by shutting down the FUSE volume completely, serializing internal VV volume, deserializing it again, and creating new FUSE volume around it.
        /// </remarks>
        public virtual void Restart()
        {
            //Thread.Sleep(10000);

            var settings = GetRestartSettings();

            ILogger? logger = m_Adapter.Logger;

            Stop();
            StartFromSettings(settings, logger);
        }

        public void Stop()
        {
            m_Adapter.AdapterFailure -= OnAdapterFailure;
            m_Adapter.Dispose();
            m_Adapter = null;
        }


        public event IFileSystemWrapper.WrapperFailureDelegate WrapperFailure;

        protected void OnAdapterFailure(string message)
        {
            WrapperFailure?.Invoke($"Inner component failed: '{message}'");
        }

        public void StartFromSettings(RestartSettings settings, ILogger logger)
        {
            Cache? newCache = (settings.useCache ? new(new WW.VV.Common.Configuration.Cache() { BlockCount = settings.cacheSize }, logger) : null);
            var objectNameProvider = new CachedObjectNameProvider();

            WW.VV.Core.Stores.OnDemandStore newStore = new(settings.storePath, fromScratch: false);

            using var factory = new Layers.Factory.LayerFactory();

            factory.RegisterFactory(new WW.VV.Layers.Perforce.Workspace.Factory());

            var volume = new Volume(settings.volumeConfig, objectNameProvider, newCache, newStore, logger);
            
            volume.Initialize(settings.volumeConfig, factory);

            m_Adapter = Adapter.ConstructAdapter(m_TestSpaceRoot, volume, objectNameProvider, logger, null);
            m_Adapter.AdapterFailure += OnAdapterFailure;
            m_Adapter.WaitForInit();
        }

        public RestartSettings GetRestartSettings()
        {
            return new RestartSettings()
            {
                useCache = m_RestartCache != null,
                cacheSize = m_RestartCache?.MaximumCacheSize ?? 4 * 1024,
                storePath = m_RestartStoragePath ?? "",
                volumeConfig = m_Adapter.GetVolumeConfiguration()
            };
        }
    }

    // TODO: Just a hack
    public class RestartSettings
    {
        public bool useCache { get; set; }
        public uint cacheSize { get; set; }
        public string storePath { get; set; }
        public WW.VV.Common.Configuration.Volume volumeConfig { get; set; }
    }
}