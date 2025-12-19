using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace _1.Converters
{
    public class BooleanToBorderBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue && boolValue)
            {
                // Синий цвет если true
                return new SolidColorBrush(Color.FromRgb(52, 152, 219));
            }

            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}