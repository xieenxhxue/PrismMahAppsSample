using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Unity;

namespace PrismMahAppsSample.Infrastructure.Base
{
    public abstract class ViewModelBase : BindableBase
    {
        public ViewModelBase()
        {
            this.Container = ContainerLocator.Container.Resolve<IUnityContainer>();
            this.RegionManager = ContainerLocator.Container.Resolve<IRegionManager>();
            this.EventAggregator = ContainerLocator.Container.Resolve<IEventAggregator>();
        }

        #region Properties

        private IUnityContainer unityContainer;

        /// <summary>
        /// The unity container
        /// </summary>
        public IUnityContainer Container
        {
            get { return unityContainer; }
            private set { this.SetProperty<IUnityContainer>(ref this.unityContainer, value); }
        }

        private IRegionManager regionManager;

        /// <summary>
        /// The region manager
        /// </summary>
        public IRegionManager RegionManager
        {
            get { return regionManager; }
            private set { this.SetProperty<IRegionManager>(ref this.regionManager, value); }
        }

        private IEventAggregator eventAggregator;

        /// <summary>
        /// The EventAggregator
        /// </summary>
        public IEventAggregator EventAggregator
        {
            get { return eventAggregator; }
            private set { this.SetProperty<IEventAggregator>(ref this.eventAggregator, value); }
        }
        
        #endregion Properties
    }
}