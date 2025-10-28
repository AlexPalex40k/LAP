using System.Globalization;
using System.Windows.Data;
using System.Windows;

namespace LAP.Contracts.Helpers
{
    /// <summary>
    /// Преобразует булево значение в Visibility с инвертированным результатом.
    /// true → Collapsed, false → Visible.
    /// </summary>
    public class BoolToVisibilityConverterInverted : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b && b)
                return Visibility.Collapsed;
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility v && v == Visibility.Visible)
                return false;
            return true;
        }
    }
}
