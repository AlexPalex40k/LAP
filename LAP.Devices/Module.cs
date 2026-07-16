using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Devices;
using LAP.Devices.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Devices
{
    public class Module : IModuleStartup
    {
        /// <summary>
        /// Add Ui implementation to DI.
        /// </summary>
        /// <param name="serviceCollection">Services.</param>
        /// <returns></returns>
        public void AddImplementations( IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IDevicesViewModelFactory, DevicesViewModelFactory>();
            serviceCollection.AddSingleton<IDeviceViewModelFactory, DeviceViewModelFactory>();
        }
    }
}
