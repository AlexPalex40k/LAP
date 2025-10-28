using LAP.Contracts.Enums;

namespace LAP.Contracts.Modules.LAP.Devices;

public interface IDevice
{
    public bool IsSelected { get; set; }
    public int Id { get; set; }
    public string Name { get; set; }
    public ConnectionType ConnectionType { get; set; }

    public DeviceType DeviceType { get; set; }

    // NetworkDevice
    public string IpAddress { get; set; }
    public string Port { get; set; }

    // UsbDevice
    public string UsbPort { get; set; }
    public string BaudRate { get; set; }
    public string DataBits { get; set; }
    public string Parity { get; set; }
    public string StopBits { get; set; }
    public string FlowControl { get; set; }
}