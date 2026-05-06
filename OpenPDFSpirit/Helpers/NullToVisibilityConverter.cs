using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace OpenPDFSpirit.Helpers
{
    /// <summary>
    /// Конвертирует значение в видимость.
    /// </summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; } = false; // Свойство для инверсии логики видимости

        /// <summary>
        /// Конвертирует значение в видимость.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isEmpty = value is null || (value is string s && string.IsNullOrEmpty(s));
            bool visible = Invert ? isEmpty : !isEmpty;
            return visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Конвертирует видимость обратно в значение.
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
