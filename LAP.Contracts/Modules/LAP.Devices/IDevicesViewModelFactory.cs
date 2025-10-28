using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Devices
{
    public interface IDevicesViewModelFactory
    {
        public UiBinding<IModuleViewModel> Create();
    }
}
