using CommonServiceLocator;
using Prism.Ioc;
using Prism.Logging;
using Prism.Modularity;
using Prism.Regions;
using Prism.Unity;
using PrismMahAppsSample.Infrastructure;
using PrismMahAppsSample.Infrastructure.Constants;
using PrismMahAppsSample.Infrastructure.Interfaces;
using PrismMahAppsSample.Infrastructure.Services;
using PrismMahAppsSample.Shell.Logging;
using PrismMahAppsSample.Shell.ViewModels;
using PrismMahAppsSample.Shell.Views;
using System;
using System.Windows;
using Unity;
using Unity.Lifetime;

namespace PrismMahAppsSample
{
    /// <summary>
    /// 应用程序入口类
    /// 继承 PrismApplication 实现 Prism 框架的初始化
    /// </summary>
    public partial class App : PrismApplication
    {
        public App()
        {
            //this.Exit += App_Exit;
        }

        //private void App_Exit(object sender, ExitEventArgs e)
        //{
        //    MessageBox.Show("App_Exit"); Environment.Exit(0);
        //}

        //protected override void OnStartup(StartupEventArgs e)
        //{
        //    base.OnStartup(e);
        //    Bootstrapper bootstrapper = new Bootstrapper();
        //    bootstrapper.Run();
        //}
        //使用容器创建主窗体
        protected override Window CreateShell()
        {
            return base.Container.Resolve<MainWindow>();
        }
        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
        }
        /// <summary>
        /// Initialize shell (MainWindow)
        /// </summary>
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.Register<MainWindow>();
            containerRegistry.Register<MainWindowViewModel>();
            containerRegistry.Register<RightTitlebarCommands>();
            containerRegistry.Register<HomeTiles>();
            containerRegistry.Register<ShellSettingsFlyout>();

            //ServiceLocator.Current.
            // Register views
            var regionManager = Container.Resolve<IRegionManager>();
            //containerRegistry.RegisterForNavigation<IndexView, IndexViewModel>();
            //if (regionManager != null)
            //{
            //    // Add right windows commands
            //    regionManager.RegisterViewWithRegion(RegionNames.RightWindowCommandsRegion, typeof(RightTitlebarCommands));
            //    // Add flyouts
            //    regionManager.RegisterViewWithRegion(RegionNames.FlyoutRegion, typeof(ShellSettingsFlyout));
            //    // Add tiles to MainRegion
            //    regionManager.RegisterViewWithRegion(RegionNames.MainRegion, typeof(HomeTiles));
            //}

            //regionManager.RegisterViewWithRegion("ContentRegion", typeof(ViewA));

            // Register services
            this.RegisterServices(containerRegistry);

        }

        /// <summary>
        /// Configure the container
        /// </summary>
        protected override void ConfigureServiceLocator()
        {
            base.ConfigureServiceLocator();
        }

        /// <summary>
        /// Configure the module catalog
        /// </summary>
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            //通过代码的方式添加模块
            // Register ModuleA
            moduleCatalog.AddModule(typeof(ModuleA.ModuleA));
            // Register ModuleB
            moduleCatalog.AddModule(typeof(ModuleB.ModuleB));
            base.ConfigureModuleCatalog(moduleCatalog);
        }

        /// <summary>
        /// Register services
        /// </summary>
        private void RegisterServices(IContainerRegistry containerRegistry)
        {
            // Application commands
            containerRegistry.Register<IApplicationCommands, ApplicationCommandsProxy>();
            // Flyout service
            containerRegistry.RegisterInstance<IFlyoutService>(base.Container.Resolve<FlyoutService>());
            // Localizer service
            // Localizer-Service
            containerRegistry.RegisterInstance<ILocalizerService>(new LocalizerService("en-US"), ServiceNames.LocalizerService);
            // MessageDisplayService
            containerRegistry.RegisterInstance<IMetroMessageDisplayService>(Container.Resolve<MetroMessageDisplayService>(), ServiceNames.MetroMessageDisplayService);
        }
        protected override IModuleCatalog CreateModuleCatalog()
        {
            ConfigurationModuleCatalog configurationModuleCatalog = new ConfigurationModuleCatalog();
            configurationModuleCatalog.Load();

            //通过Xaml配置文件读取模块加载信息

            return configurationModuleCatalog;
        }

        /// <summary>
        /// 注册适配器（区域容器:Region）
        /// </summary>
        /// <param name="regionAdapterMappings"></param>
        protected override void ConfigureRegionAdapterMappings(RegionAdapterMappings regionAdapterMappings)
        {
            base.ConfigureRegionAdapterMappings(regionAdapterMappings);
        }
    }
}
