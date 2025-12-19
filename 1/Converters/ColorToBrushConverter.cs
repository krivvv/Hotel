using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace _1.Converters
{
    public class ColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Color color)
            {
                return new SolidColorBrush(color);
            }

            // Если значение - строка с названием цвета
            if (value is string colorString)
            {
                try
                {
                    // Используем статический метод ColorConverter
                    var colorFromString = (Color)System.Windows.Media.ColorConverter.ConvertFromString(colorString);
                    return new SolidColorBrush(colorFromString);
                }
                catch
                {
                    // Игнорируем ошибки конвертации
                }
            }

            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}