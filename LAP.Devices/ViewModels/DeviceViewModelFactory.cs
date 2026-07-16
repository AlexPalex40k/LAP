using System.Windows.Input;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Devices;
using LAP.Devices.Views;

namespace LAP.Devices.ViewModels
{
    public class DeviceViewModelFactory : IDeviceViewModelFactory
    {
        public UiBinding<IDeviceViewModel> Create(IDevice device, ICommand deleteDeviceCommand)
        {
            var settingsViewModel = new DeviceViewModel(device, deleteDeviceCommand);
            var settingsView = new DeviceView
            {
                DataContext = settingsViewModel
            };

            return new UiBinding<IDeviceViewModel>(settingsView, settingsViewModel);
        }
    }
}