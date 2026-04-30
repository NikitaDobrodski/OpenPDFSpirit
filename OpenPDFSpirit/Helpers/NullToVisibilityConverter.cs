using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace OpenPDFSpirit.Helpers
{
    public class NullToVisibilityConverter : IValueConverter
    {
        // Invert=false: null → Collapsed, non-null → Visible  (для показа обложки)
        // Invert=true:  null → Visible,   non-null → Collapsed (для иконки-заглушки)
        public bool Invert { get; set; } = false;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isEmpty = value is null || (value is string s && string.IsNullOrEmpty(s));
            bool visible = Invert ? isEmpty : !isEmpty;
            return visible ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
