using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace _1.Converters
{
    public class StyleKeyToStyleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string styleKey)
            {
                // Поиск стиля в ресурсах
                var style = Application.Current.TryFindResource(styleKey);
                if (style != null)
                {
                    return style;
                }
            }

            // Возвращаем стиль по умолчанию если не найден
            return Application.Current.TryFindResource("InfoReminderStyle") ?? DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}