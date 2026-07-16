using LAP.Contracts;
using LAP.Contracts.Enums;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Devices;
using LAP.Resources;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using LAP.Devices.Models;

namespace LAP.Devices.ViewModels
{
    public class DevicesViewModel : BaseViewModel, IDevicesViewModel
    {
        private readonly IDeviceViewModelFactory _deviceViewModelFactory;

        public DevicesViewModel(IDeviceViewModelFactory deviceViewModelFactory)
        {
            _deviceViewModelFactory = deviceViewModelFactory;
            DictionaryModuleHeader = "DevicesTab";
            ModuleIcon = "🖨️";

            AddNewDeviceCommand = new RelayCommand(_ => OnAddNewDevice());
            FindDeviceCommand = new RelayCommand(_ => OnFindDevice());
            AddManuallyCommand = new RelayCommand(_ => OnAddManually());
            //Отлючено для доработки. В xaml.cs реализовано "симпатичнее" для пилотной версии.
            //SaveDeviceCommand = new RelayCommand(_ => OnSaveDevice(), _ => CanSaveDevice());
            DeleteDeviceCommand = new RelayCommand(OnDeleteDevice);

            LoadDevices();
        }
        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }


        public ObservableCollection<UiBinding<IDeviceViewModel>> Devices { get; } = new();

        private ObservableCollection<Device> _foundDevices = new();
        public ObservableCollection<Device> FoundDevices
        {
            get => _foundDevices;
            set => SetProperty(ref _foundDevices, value);
        }

        private Device _selectedFoundDevice;
        public Device SelectedFoundDevice
        {
            get => _selectedFoundDevice;
            set
            {
                if (SetProperty(ref _selectedFoundDevice, value) && value != null)
                {
                    AddFoundDeviceToList(value);
                }
            }
        }

        // Показать ли оверлей и панель "Add Device"
        private bool _isAddDevicePanelVisible;
        public bool IsAddDevicePanelVisible
        {
            get => _isAddDevicePanelVisible;
            set => SetProperty(ref _isAddDevicePanelVisible, value);
        }

        // Флаги “Ручное добавление” / “Поиск”
        private bool _isManualMode;
        public bool IsManualMode
        {
            get => _isManualMode;
            set => SetProperty(ref _isManualMode, value);
        }

        private bool _isSearching;
        public bool IsSearching
        {
            get => _isSearching;
            set => SetProperty(ref _isSearching, value);
        }

        // Поля для заполнения при ручном добавлении (сетевая часть)
        private string _networkDeviceName;
        public string NetworkDeviceName
        {
            get => _networkDeviceName;
            set => _networkDeviceName = value;
        }

        public string IpAddress { get; set; }
        public string Port { get; set; }
        public DeviceType? SelectedNetworkDeviceType { get; set; }

        // Поля для заполнения при ручном добавлении (USB часть)
        private string _usbDeviceName;
        public string UsbDeviceName
        {
            get => _usbDeviceName;
            set => _usbDeviceName = value;
        }
        public DeviceType? SelectedUsbDeviceType { get; set; }
        public string UsbPort { get; set; }
        public string BaudRate { get; set; }
        public string DataBits { get; set; }
        public string Parity { get; set; }
        public string StopBits { get; set; }
        public string FlowControl { get; set; }

        // Какой тип радио-кнопки нажали
        private bool _isNetworkSelected;
        public bool IsNetworkSelected
        {
            get => _isNetworkSelected;
            set => SetProperty(ref _isNetworkSelected, value);
        }

        private bool _isUsbSelected;

        public bool IsUsbSelected
        {
            get => _isUsbSelected;
            set => SetProperty(ref _isUsbSelected, value);
        }

        // Комбо-бокс для типов (сетевая / usb)
        public IEnumerable<DeviceType> AllDeviceTypes => Enum.GetValues(typeof(DeviceType)).Cast<DeviceType>();

        public ICommand AddNewDeviceCommand { get; }
        public ICommand DeleteDeviceCommand { get; }
        public ICommand FindDeviceCommand { get; }
        public ICommand AddManuallyCommand { get; }
        public ICommand SaveDeviceCommand { get; }

        private void OnDeleteDevice(object deviceVm)
        {
            if (deviceVm is not UiBinding<IDeviceViewModel> device)
            {
                return;
            }

            Devices.Remove(device);
        }

        /// <summary>
        /// считываем JSON
        /// </summary>
        private void LoadDevices()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestData.TestDirectory, TestData.DeviceDataFile);
            if (!File.Exists(path))
            {
                return;
            }

            var json = File.ReadAllText(path);
            var devices = JsonSerializer.Deserialize<List<Device>>(json) ?? new List<Device>();
            foreach (var device in devices)
            {
                var deviceVm = _deviceViewModelFactory.Create(device, DeleteDeviceCommand);
                Devices.Add(deviceVm);
            }
        }


        private void OnAddNewDevice()
        {
            IsAddDevicePanelVisible = true;
            IsManualMode = false;
            IsNetworkSelected = false;
            IsUsbSelected = false;
            ClearFormFields();
        }

        private void OnClosePanel()
        {
            IsAddDevicePanelVisible = false;
            ClearFormFields();
        }

        private void OnAddManually()
        {
            IsManualMode = true;
        }

        /// <summary>
        /// Запустить поиск (асинхронно) – показать “Progress”
        /// </summary>
        private async void OnFindDevice()
        {
            IsSearching = true;
            IsManualMode = false;
            FoundDevices.Clear();

            // Эмуляция поиска. По завершении показываем список найденных
            await Task.Delay(2000);
            FoundDevices.Add(new Device
            {
                Name = "Hematology Analyzer",
                ConnectionType = ConnectionType.Network,
                DeviceType = DeviceType.HematologyAnalyzer
            });
            FoundDevices.Add(new Device
            {
                Name = "Sample Processor",
                ConnectionType = ConnectionType.Network
            });
            FoundDevices.Add(new Device
            {
                Name = "Digital Microscope",
                ConnectionType = ConnectionType.USB
            });

            //Устройства добавляются сразу, но можно заменить на ручное добавление нужного после поиска
            Devices.Add(_deviceViewModelFactory.Create(
                new Device
                {
                    Name = "Магнитная мешалка",
                    ConnectionType = ConnectionType.Network,
                    DeviceType = DeviceType.MagneticStirrer
                }, DeleteDeviceCommand));
            Devices.Add(_deviceViewModelFactory.Create(
                new Device
                {
                    Name = "Блок с колбами Эрленмейера",
                    ConnectionType = ConnectionType.USB,
                    DeviceType = DeviceType.ErlenmeyerFlaskBlock
                }, DeleteDeviceCommand));

            IsSearching = false;
        }

        private void AddFoundDeviceToList(IDevice selectedDevice)
        {
            if (selectedDevice == null)
            {
                return;
            }


            selectedDevice.Id = ViewHelper.GenerateNewId(TestData.DeviceDataFile);
            selectedDevice.IsSelected = true;

            var deviceVm = _deviceViewModelFactory.Create(selectedDevice, DeleteDeviceCommand);

            Devices.Add(deviceVm);

            MessageBox.Show("Устройство добавлено");

            SelectedFoundDevice = null;
        }

        //Отлючено для доработки. В xaml.cs реализовано "симпатичнее" для пилотной версии.
        //private bool CanSaveDevice()
        //{
        //    if (IsNetworkSelected)
        //    {
        //        return !string.IsNullOrWhiteSpace(NetworkDeviceName);
        //    }
        //    else if (IsUsbSelected)
        //    {
        //        return !string.IsNullOrWhiteSpace(UsbDeviceName);
        //    }

        //    return false;
        //}

        //private void OnSaveDevice()
        //{
        //    var device = new Device
        //    {
        //        Id = ViewHelper.GenerateNewId(TestData.DeviceDataFile),
        //        IsSelected = true,
        //        ConnectionType = IsNetworkSelected ? ConnectionType.Network : ConnectionType.USB
        //    };

        //    if (device.ConnectionType == ConnectionType.Network)
        //    {
        //        device.Name = NetworkDeviceName;
        //        device.IpAddress = IpAddress;
        //        device.Port = Port;
        //        device.DeviceType = SelectedNetworkDeviceType ?? DeviceType.Unknown;
        //    }
        //    else
        //    {
        //        device.Name = UsbDeviceName;
        //        device.DeviceType = SelectedUsbDeviceType ?? DeviceType.Unknown;
        //        device.UsbPort = UsbPort;
        //        device.BaudRate = BaudRate;
        //        device.DataBits = DataBits;
        //        device.Parity = Parity;
        //        device.StopBits = StopBits;
        //        device.FlowControl = FlowControl;
        //    }

        //    var deviceVm = _deviceViewModelFactory.Create(device, DeleteDeviceCommand);
        //    Devices.Add(deviceVm);

        //    MessageBox.Show("Устройство успешно добавлено вручную!");

        //    ClearFormFields();
        //    IsAddDevicePanelVisible = false;
        //}

        private void ClearFormFields()
        {
            NetworkDeviceName = string.Empty;
            IpAddress = string.Empty;
            Port = string.Empty;
            SelectedNetworkDeviceType = null;

            UsbDeviceName = string.Empty;
            SelectedUsbDeviceType = null;
            UsbPort = null;
            BaudRate = null;
            DataBits = null;
            Parity = null;
            StopBits = null;
            FlowControl = null;

            // Сброс radio
            IsNetworkSelected = false;
            IsUsbSelected = false;

            // Чтобы CommandManager провалидировал CanExecute
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
