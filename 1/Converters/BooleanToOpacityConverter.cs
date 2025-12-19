using System;
using System.Globalization;
using System.Windows.Data;

namespace _1.Converters
{
    public class BooleanToOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                // Если true - полная непрозрачность, если false - полупрозрачность
                return boolValue ? 1.0 : 0.6;
            }

            return 0.6;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}