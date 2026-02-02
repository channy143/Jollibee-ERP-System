using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace JollibeeERP.Helpers
{
    public class StatusToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var status = value as string;
            if (string.IsNullOrWhiteSpace(status))
            {
                return Visibility.Collapsed;
            }

            return string.Equals(status, "pending", StringComparison.OrdinalIgnoreCase)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
