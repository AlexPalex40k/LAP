using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using LAP.Contracts.Enums;
using LAP.Devices.Models;
using LAP.Resources;

namespace LAP.Devices.Views
{
    /// <summary>
    /// Interaction logic for DevicesView.xaml
    /// </summary>
    public partial class DevicesView : UserControl
    {
        //Код оставлен как пример использования паттерна MVC.
        public DevicesView()
        {
            InitializeComponent();
        }

        private void AddManuallyButton_Click(object sender, RoutedEventArgs e)
        {
            NetworkDeviceRadio.Visibility = Visibility.Visible;
            UsbDeviceRadio.Visibility = Visibility.Visible;
            FindDeviceButton.Visibility = Visibility.Collapsed;
            AddManuallyButton.Visibility = Visibility.Collapsed;
        }
        
        private void DeviceTypeRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (NetworkDeviceRadio.IsChecked == true)
            {
                NetworkFields.Visibility = Visibility.Visible;
                UsbFields.Visibility = Visibility.Collapsed;
            }
            else if (UsbDeviceRadio.IsChecked == true)
            {
                UsbFields.Visibility = Visibility.Visible;
                NetworkFields.Visibility = Visibility.Collapsed;
            }
        }

        private void AddNewDeviceButton_Click(object sender, RoutedEventArgs e)
        {
            NetworkDeviceRadio.Visibility = Visibility.Collapsed;
            UsbDeviceRadio.Visibility = Visibility.Collapsed;
            FoundDevicesListBox.Visibility = Visibility.Collapsed;
            FindDeviceButton.Visibility = Visibility.Visible;
            AddManuallyButton.Visibility = Visibility.Visible;

            Overlay.Visibility = Visibility.Visible;
            AddDevicePanel.Visibility = Visibility.Visible;

            DoubleAnimation slideInAnimation = new DoubleAnimation
            {
                From = -AddDevicePanel.ActualWidth,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            AddDevicePanel.BeginAnimation(Canvas.LeftProperty, slideInAnimation);
        }

        private void ClosePanel_Click(object sender, RoutedEventArgs e)
        {
            ClearFormFields();
            DoubleAnimation slideOutAnimation = new DoubleAnimation
            {
                From = 0,
                To = -AddDevicePanel.ActualWidth,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            slideOutAnimation.Completed += (s, _) =>
            {
                Overlay.Visibility = Visibility.Collapsed;
                AddDevicePanel.Visibility = Visibility.Collapsed;
            };

            AddDevicePanel.BeginAnimation(Canvas.LeftProperty, slideOutAnimation);
        }

        private void SaveDevice_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(NetworkDeviceName.Text) && string.IsNullOrWhiteSpace(UsbDeviceName.Text))
            {
                return;
            }

            SaveButton.IsEnabled = false;
            

            var device = new Device
            {
                ConnectionType = NetworkDeviceRadio.IsChecked == true ? ConnectionType.Network : ConnectionType.USB,
                Id = ViewHelper.GenerateNewId(TestData.DeviceDataFile),
                IsSelected = true
            };

            if (device.ConnectionType == ConnectionType.Network)
            {
                device.IpAddress = IpAddress.Text;
                device.Port = Port.Text;
                device.DeviceType = (DeviceType)NetworkDeviceTypeComboBox.SelectedItem;
                device.Name = NetworkDeviceName.Text;
            }
            else if (device.ConnectionType == ConnectionType.USB)
            {
                device.DeviceType = UsbDeviceTypeComboBox.SelectedItem == null 
                    ? DeviceType.Unknown 
                    : (DeviceType)UsbDeviceTypeComboBox.SelectedItem;

                device.Name = UsbDeviceName.Text;
                device.UsbPort = (UsbPort.SelectedItem as ComboBoxItem)?.Content.ToString();
                device.BaudRate = (BaudRate.SelectedItem as ComboBoxItem)?.Content.ToString();
                device.DataBits = (DataBits.SelectedItem as ComboBoxItem)?.Content.ToString();
                device.Parity = (Parity.SelectedItem as ComboBoxItem)?.Content.ToString();
                device.StopBits = (StopBits.SelectedItem as ComboBoxItem)?.Content.ToString();
                device.FlowControl = (FlowControl.SelectedItem as ComboBoxItem)?.Content.ToString();
            }
            
            ViewHelper.ShowSuccessMessage(SuccessMessagePanel, SuccessText);
            ClearFormFields();

            SaveButton.IsEnabled = true;
        }

        private void ClearFormFields()
        {
            NetworkDeviceName.Text = string.Empty;
            IpAddress.Text = string.Empty;
            Port.Text = string.Empty;
            UsbDeviceName.Text = string.Empty;
            UsbPort.SelectedIndex = -1;
            BaudRate.SelectedIndex = -1;
            DataBits.SelectedIndex = -1;
            Parity.SelectedIndex = -1;
            StopBits.SelectedIndex = -1;
            FlowControl.SelectedIndex = -1;
            NetworkDeviceTypeComboBox.SelectedIndex = -1;
            UsbDeviceTypeComboBox.SelectedIndex = -1;

            NetworkDeviceRadio.IsChecked = false;
            UsbDeviceRadio.IsChecked = false;

            NetworkFields.Visibility = Visibility.Collapsed;
            UsbFields.Visibility = Visibility.Collapsed;
        }
    }
}