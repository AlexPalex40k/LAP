using LAP.Contracts.Interfaces;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Devices;
using LAP.Devices.Views;

namespace LAP.Devices.ViewModels
{
    public class DevicesViewModelFactory: IDevicesViewModelFactory
    {
        private readonly IDeviceViewModelFactory _deviceViewModelFactory;

        public DevicesViewModelFactory(IDeviceViewModelFactory deviceViewModelFactory)
        {
            _deviceViewModelFactory = deviceViewModelFactory;
        }

        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new DevicesViewModel(_deviceViewModelFactory);
            var view = new DevicesView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
