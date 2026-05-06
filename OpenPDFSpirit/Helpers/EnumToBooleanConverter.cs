using System.Globalization;
using System.Windows.Data;
using Wpf.Ui.Appearance;

namespace OpenPDFSpirit.Helpers
{
    internal class EnumToBooleanConverter : IValueConverter
    {
        /// <summary>
        /// Конвертирует значение в булевое значение на основе переданного параметра.
        /// </summary>
        /// <param name="value">Значение для конвертации.</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Параметр для конвертации.</param>
        /// <param name="culture">Культура, используемая для конвертации.</param>
        /// <returns>Конвертированное значение.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если параметр не является именем перечисления.</exception>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is not String enumString)
            {
                throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName");
            }

            if (!Enum.IsDefined(typeof(ApplicationTheme), value))
            {
                throw new ArgumentException("ExceptionEnumToBooleanConverterValueMustBeAnEnum");
            }

            var enumValue = Enum.Parse(typeof(ApplicationTheme), enumString);

            return enumValue.Equals(value);
        }

        /// <summary>
        /// Конвертирует значение обратно в перечисление ApplicationTheme на основе переданного параметра.
        /// </summary>
        /// <param name="value">Значение для конвертации.</param>
        /// <param name="targetType">Тип целевого значения.</param>
        /// <param name="parameter">Параметр для конвертации.</param>
        /// <param name="culture">Культура, используемая для конвертации.</param>
        /// <returns>Конвертированное значение.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если параметр не является именем перечисления.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is not String enumString)
            {
                throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName");
            }

            return Enum.Parse(typeof(ApplicationTheme), enumString);
        }
    }
}
