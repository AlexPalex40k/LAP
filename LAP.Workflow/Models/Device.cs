using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;

namespace LAP.Workflow.Models
{
    public class Device : IDataItem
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
        /// Категория устройства.
        /// </summary>
        public DeviceType DeviceType { get; set; }

        /// <summary>
        /// IP-адрес сетевого устройства.
        /// </summary>
        public string IPAddress { get; set; }

        /// <summary>
        /// Сетевой порт устройства.
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// Имя USB-порта, к которому подключено устройство.
        /// </summary>
        public string UsbPort { get; set; }

        /// <summary>
        /// Скорость передачи данных для USB-подключения.
        /// </summary>
        public string BaudRate { get; set; }

        /// <summary>
        /// Количество бит данных при USB-подключении.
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
        /// Схема управления потоком данных для USB.
        /// </summary>
        public string FlowControl { get; set; }

        /// <summary>
        /// Отображаемое имя устройства.
        /// </summary>
        public string DisplayName => Name;
    }
}
