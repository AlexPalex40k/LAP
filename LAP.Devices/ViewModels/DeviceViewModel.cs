using LAP.Contracts;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Devices;
using System.Windows.Input;
using LAP.Devices.Models;

namespace LAP.Devices.ViewModels
{
    public class DeviceViewModel : BaseViewModel, IDeviceViewModel
    {
        public IDevice Device { get; set; }

        public DeviceViewModel(IDevice device, ICommand deleteDeviceCommand)
        {
            Device = device;
            DeleteDeviceCommand = deleteDeviceCommand;
        }

        public string DeviceName { get; set; }
        public string ConnectionType { get; set; }

        public ICommand DeleteDeviceCommand { get; }
    }
}