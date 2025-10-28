using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using LAP.Contracts.Enums;
using LAP.Resources;

namespace LAP.Contracts.Helpers
{
    public class DeviceTypeToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DeviceType deviceType)
            {
                var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestData.TestDirectory, $"{deviceType}.png");

                if (File.Exists(imagePath))
                {
                    return new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                }

                imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestData.TestDirectory, "DefaultMedicalDevice.png");

                if (File.Exists(imagePath))
                {
                    return new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                }
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

