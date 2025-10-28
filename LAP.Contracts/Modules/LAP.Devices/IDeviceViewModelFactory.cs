using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Devices
{
    public interface IDeviceViewModelFactory
    {
        public UiBinding<IDeviceViewModel> Create(IDevice device, ICommand deleteDeviceCommand);
    }
}