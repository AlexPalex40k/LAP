using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;

namespace LAP.Laboratory.Models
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
        /// Название устройства для отображения.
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
        /// Сетевой порт, используемый устройством.
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// Имя USB-порта для подключения.
        /// </summary>
        public string UsbPort { get; set; }

        /// <summary>
        /// Скорость передачи данных для USB.
        /// </summary>
        public string BaudRate { get; set; }

        /// <summary>
        /// Количество бит данных для USB-подключения.
        /// </summary>
        public string DataBits { get; set; }

        /// <summary>
        /// Параметр четности для USB-подключения.
        /// </summary>
        public string Parity { get; set; }

        /// <summary>
        /// Количество стоп-битов для USB-подключения.
        /// </summary>
        public string StopBits { get; set; }

        /// <summary>
        /// Схема управления потоком для USB-подключения.
        /// </summary>
        public string FlowControl { get; set; }

        /// <summary>
        /// Имя для отображения в списках.
        /// </summary>
        public string DisplayName => Name;
    }
}
