namespace LAP.Contracts.Modules.LAP.Devices
{
    public interface IDeviceViewModel
    {
        public IDevice Device { get; }

        public string DeviceName { get; }
    }
}