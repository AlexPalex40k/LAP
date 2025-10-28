using System.Globalization;
using System.Windows.Data;
using System.Windows;

namespace LAP.Contracts.Helpers
{
    /// <summary>
    /// Преобразует булево значение в Visibility.
    /// true → Visible, false → Collapsed.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b && b)
                return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility v && v == Visibility.Visible)
                return true;
            return false;
        }
    }
}
