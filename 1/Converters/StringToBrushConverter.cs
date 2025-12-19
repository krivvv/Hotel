using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace _1.Converters
{
    public class StringToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string colorString)
            {
                try
                {
                    // Используем статический метод для преобразования строки в цвет
                    var color = (Color)System.Windows.Media.ColorConverter.ConvertFromString(colorString);
                    return new SolidColorBrush(color);
                }
                catch
                {
                    // Если не удалось, возвращаем черный цвет по умолчанию
                    return Brushes.Black;
                }
            }

            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}