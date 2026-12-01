using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Serilog;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using WW.VV.Api.Factories;
using WW.VV.Api.InProc;
using WW.VV.Common.Cache2;
using WW.VV.Content.Perforce.ContentServer;
using WW.VV.Core;
using WW.VV.Core.Helpers;
using WW.VV.Tests.Common;
using WW.VV.Wrappers.VV;

namespace WW.VV.Tests.Playgound
{
    public static partial class EntryPoint
    {
        const string ProdP4Server = "server:1666";

        private static void TestFUSEBasics2()
        {
            ILoggerFactory loggerFactory = CreateDefaultLoggerFactory();

            using ILowLevelContentServer contentServer = CreateContentServer(loggerFactory);
            using IDirectoryCache directoryCache = new DirectoryCache(GetTmxyCsPath(), loggerFactory.CreateLogger("DirectoryCache"));
            using IDisposable volume = CreateVolume(loggerFactory, contentServer, directoryCache);

            Console.WriteLine("Press a key (2)!");
            Console.ReadLine();

            Console.WriteLine("Disposing adapter..");
        }

        private static IDisposable CreateVolume(ILoggerFactory loggerFactory, ILowLevelContentServer contentServer, IDirectoryCache directoryCache)
        {
            string effectiveStoreRoot = @"c:\tmxz\p4ic";
            var p4ImageCache = UnbufferedDiskContentCache2.Deserialize(effectiveStoreRoot) ?? UnbufferedDiskContentCache2.CreateNew(effectiveStoreRoot);

            var builder = InProcVolumeBuilder.CreateBuilder();

            builder
                .WithMountPath(GetTmxyMountPath())
                .WithEmptyLocalLayer()
                // .WithP4Credentials(ProdP4Server, "user", "")
                // .WithPerforceShelveLayerFromStream("ue-shelve", null, "workspace", 102, GetTmxyShelveStorePath())
                // .WithPerforceMirrorLayerFromStream("ue-main", null, "workspace", 100)
                .WithLogger(loggerFactory.CreateLogger("Logger"))
                // .WithServerInformationSource(ProdP4Server, "user")
                // .UseStreamAtChangeListContentSource(ProdP4Server, "user", "workspace", 100);
                ;

            builder
                .UseP4ImageCache(p4ImageCache)
                .UseRequireCachedContent(false)
                .UseAllowDeserialize(true)
                .UseContentRoot(GetTmxyCsPath())
                .WithDbgKeepFrameMeta();

            return builder
            .UseContentServer(contentServer)
            .UseDirectoryCache(directoryCache)
            .WithLocalStore(WW.VV.Core.Stores.Factory.GetOnDemandStore(GetTmxyStorePath(), null, false))
            .WithCacheBlockCount(128 * 1024)

            // .UseStreamSizesAtChangeListContentSource(ProdP4Server, "user", "workspace", 100)

            // .WithFuseAdapter()
            .Build();
        }

        private static ILowLevelContentServer CreateContentServer(ILoggerFactory factory)
        {
            string effectiveStoreRoot = @"c:\tmxz\p4ic";
            var p4ImageCache = UnbufferedDiskContentCache2.Deserialize(effectiveStoreRoot) ?? UnbufferedDiskContentCache2.CreateNew(effectiveStoreRoot);

            return new ContentServerBuilder()
                .UseContentRoot(GetTmxyCsPath())
                .UseRequireCachedContent(false)
                .UseAllowNodeQueries(true)
                .UseAllowDeserialize(true)
                // .UseStreamAtChangeListContentSource(ProdP4Server, "user", "workspace", 100)
                // .UseStreamSizesAtChangeListContentSource(ProdP4Server, "user", "workspace", 100)
                .UseP4ImageCache(p4ImageCache)
                .UseLogger(factory.CreateLogger("CS"))
                .Build();
        }

        private static void TestFuseX()
        {
            RunTestCase_Fuse();
            // RunTestCase_VV();

            //ILoggerFactory loggerFactory = CreateDefaultLoggerFactory();
            //Microsoft.Extensions.Logging.ILogger logger = loggerFactory.CreateLogger("Logger");

            //var builder = WW.VV.Api.InProc.InProcVolumeBuilder.CreateBuilder()
            //   .WithEmptyLocalLayer()
            //   // .WithStaticLayer("cfg1", null, new VV.Layers.Static.DirConfigurationBuilder()
            //   .WithStaticLayer("cfg1", "/a/b", new VV.Layers.Static.DirConfigurationBuilder()
            //        .WithSelf("", 1)
            //        .WithIncrementalFile("c", 2, 10)
            //        .WithDir(new VV.Layers.Static.DirConfigurationBuilder()
            //            .WithSelf("places", 3)
            //            .WithIncrementalFile("Ost Guruth", 4, 5)
            //            .WithIncrementalFile("Osgiliath", 5, 50)
            //            .Construct())
            //        .Construct())
            //   .WithLogger(logger)
            //   .WithStorageRoot("/opt/tmxz/storage-1")
            //   .WithMountPath("/opt/tmxz/mnt-1") as IInProcVolumeBuilder;

            //builder.WithFuseAdapter();

            //using Adapters.Common.IVirtualVolume volume = builder.BuildVolume();

            //Console.WriteLine("Press a key");
            //Console.Read();
        }

        private static void RunTestCase_Fuse()
        {
            ILoggerFactory loggerFactory = CreateDefaultLoggerFactory();
            Microsoft.Extensions.Logging.ILogger logger = loggerFactory.CreateLogger("Logger");

            //            var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.CreateWrapper_VV_Static_ABC_2(), "suffix", logger: logger);
            // WW.VV.Core.Tests.Objects.Attributes.Attributes_Get_Dir(global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));

            var wrapper = () => global::WW.VV.Wrappers.Fuse_VV.Fuse_VVFileSystemWrapper.Create(global::WW.VV.Layers.LocalMirror.Tests.Setups.LM_L__ABC_RO__2(), "suffix", logger: logger);
            WW.VV.Core.Tests.Objects.Attributes.Attributes_UnsetROAndCheckOtherFile(global::WW.VV.Wrappers.NTFS.DotNetFileSystemWrapper.Construct(wrapper));
        }

        private static void RunTestCase_VV()
        {
            ILoggerFactory loggerFactory = CreateDefaultLoggerFactory();
            Microsoft.Extensions.Logging.ILogger logger = loggerFactory.CreateLogger("Logger");

            var wrapper = WW.VV.Core.Tests.Objects.Attributes.CreateWrapper_VV_WriteAndStaticLayer_ABC();

            WW.VV.Core.Tests.Objects.OpenExisting.OpenExisting_File1(wrapper);
        }
    }
}
