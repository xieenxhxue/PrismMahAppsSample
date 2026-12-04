using MahApps.Metro.Controls;
using NLog;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Unity;
using PrismMahAppsSample.Infrastructure;
using PrismMahAppsSample.Infrastructure.Constants;
using PrismMahAppsSample.Infrastructure.Interfaces;
using PrismMahAppsSample.Infrastructure.Services;
using PrismMahAppsSample.Shell;
using PrismMahAppsSample.Shell.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using Unity;
using Unity.Injection;
using Unity.Lifetime;

namespace PrismMahAppsSample
{
    /// <summary>
    /// Interaktionslogik für "App.xaml"
    /// </summary>
    public partial class App
    {
        //使用容器创建主窗体
        //protected override Window CreateShell() =>
        //     base.Container.Resolve<Window>(WindowNames.MainWindowName);
        protected override Window CreateShell()
        {
            var shell = base.Container.Resolve<Window>(WindowNames.MainWindowName);
            return shell;
        }
        protected override IContainerExtension CreateContainerExtension()
        {

            //var services = new ServiceCollection();
            //services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog());
            //services.AddHttpClient();

            //var container = new UnityContainer();
            //container.BuildServiceProvider(services);

            //return new UnityContainerExtension(container);
         
            IContainerExtension containerExtension = base.CreateContainerExtension();
            //containerExtension.RegisterServices(services => {
            //    services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));
            //});
            return containerExtension;
        }
        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();

            //ViewModelLocationProvider.SetDefaultViewTypeToViewModelTypeResolver((viewType) =>
            //{
            //    var viewName = viewType.FullName.Replace(".ViewModels.", ".CustomNamespace.");
            //    var viewAssemblyName = viewType.GetTypeInfo().Assembly.FullName;
            //    var viewModelName = $"{viewName}ViewModel, {viewAssemblyName}";
            //    return Type.GetType(viewModelName);
            /*var viewName = viewType.FullName;
viewName = viewName.Replace(".Views.", ".ViewModels.");
var viewAssemblyName = viewType.GetTypeInfo().Assembly.FullName;
var suffix = viewName.EndsWith("View") ? "Model" : "ViewModel";
var viewModelName = String.Format(CultureInfo.InvariantCulture, "{0}{1}, {2}", viewName, suffix, viewAssemblyName);
return Type.GetType(viewModelName);*/
            //});
        }
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            //IServiceProvider
            //var container = NInjectServiceLocator(); // your ServiceLocatorImplBase impl.
            //ServiceLocator.SetLocatorProvider(() => container);

            //通过代码的方式添加模块
            moduleCatalog.AddModule<ModuleA.ModuleA>();
            moduleCatalog.AddModule<ModuleB.ModuleB>();
            //将MedicineModule模块设置为按需加载
            base.ConfigureModuleCatalog(moduleCatalog);
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {

            //var serilogLogger = Log.Logger = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.File(path: "AppLog\\Log.log", encoding: Encoding.UTF8).CreateLogger(); 
            //var appLogger = new SerilogLoggerProvider(serilogLogger).CreateLogger("App"); 
            var nloger = LogManager.GetLogger("");
            containerRegistry.RegisterInstance<NLog.ILogger>(nloger);

            //containerRegistry.RegisterInstance("zh-CN", "culture");

            // containerRegistry.GetContainer().AddExtension
            // Application commands
            containerRegistry.Register<IApplicationCommands, ApplicationCommandsProxy>();
            // Flyout service
            containerRegistry.RegisterSingleton<IFlyoutService, FlyoutService>();
            // Localizer service
            //containerRegistry.RegisterSingleton<ILocalizerService, LocalizerService>(new InjectionConstructor("zh-CN"));
            containerRegistry.RegisterSingleton<ILocalizerService, LocalizerService>(ServiceNames.LocalizerService);
            containerRegistry.RegisterSingleton<IMetroMessageDisplayService, MetroMessageDisplayService>();


            containerRegistry.RegisterSingleton<Window, MainWindow>(WindowNames.MainWindowName);
        }


        protected override IModuleCatalog CreateModuleCatalog()
        {
            ConfigurationModuleCatalog configurationModuleCatalog = new ConfigurationModuleCatalog();
            configurationModuleCatalog.Load();

            //通过Xaml配置文件读取模块加载信息

            return configurationModuleCatalog;
            //return directoryModuleCatalog;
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
