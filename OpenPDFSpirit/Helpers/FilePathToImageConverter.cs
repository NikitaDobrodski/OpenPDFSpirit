using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace OpenPDFSpirit.Helpers
{
    /// <summary>
    /// Конвертирует путь к файлу в BitmapImage.
    /// </summary>
    public class FilePathToImageConverter : IValueConverter
    {
        /// <summary>
        /// Конвертирует путь к файлу в BitmapImage.
        /// </summary>
        /// <param name="value">Путь к файлу.</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Параметр для конвертации.</param>
        /// <param name="culture">Культура, используемая для конвертации.</param>
        /// <returns>Конвертированное значение.</returns>
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string path || string.IsNullOrEmpty(path) || !File.Exists(path))
                return null;

            try
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(path);
                image.EndInit();
                image.Freeze();
                return image;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Конвертирует BitmapImage обратно в путь к файлу.
        /// </summary>
        /// <param name="value">Значение для конвертации.</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Параметр для конвертации.</param>
        /// <param name="culture">Культура, используемая для конвертации.</param>
        /// <returns>Конвертированное значение.</returns>
        /// <exception cref="NotImplementedException">Выбрасывается, так как метод не реализован.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
