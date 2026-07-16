using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Devices;

namespace LAP.Devices.Models
{
    public class Device : IDataItem, IDevice
    {
        /// <summary>
        /// Флаг выбора устройства в списке.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Уникальный идентификатор устройства.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название устройства, отображаемое пользователю.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Тип подключения устройства.
        /// </summary>
        public ConnectionType ConnectionType { get; set; }

        /// <summary>
        /// Категория устройства по справочнику.
        /// </summary>
        public DeviceType DeviceType { get; set; }

        /// <summary>
        /// IP-адрес сетевого устройства.
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Сетевой порт, используемый устройством.
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// Имя USB-порта, через который подключено устройство.
        /// </summary>
        public string UsbPort { get; set; }

        /// <summary>
        /// Настройка скорости передачи данных для USB.
        /// </summary>
        public string BaudRate { get; set; }

        /// <summary>
        /// Настройка количества бит данных для USB-подключения.
        /// </summary>
        public string DataBits { get; set; }

        /// <summary>
        /// Настройка четности для USB-подключения.
        /// </summary>
        public string Parity { get; set; }

        /// <summary>
        /// Настройка стоп-битов для USB-подключения.
        /// </summary>
        public string StopBits { get; set; }

        /// <summary>
        /// Настройка управления потоком данных для USB.
        /// </summary>
        public string FlowControl { get; set; }

        /// <summary>
        /// Имя, показываемое в элементах интерфейса.
        /// </summary>
        public string DisplayName => Name;
    }
}
