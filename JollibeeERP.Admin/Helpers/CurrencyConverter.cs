using System;
using System.Globalization;
using System.Windows.Data;

namespace JollibeeERP.Helpers
{
    public class CurrencyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal decimalValue)
            {
                return $"₱{decimalValue:N2}";
            }
            return "₱0.00";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string stringValue)
            {
                stringValue = stringValue.Replace("₱", "").Replace(",", "");
                if (decimal.TryParse(stringValue, out decimal result))
                {
                    return result;
                }
            }
            return 0m;
        }
    }
}
