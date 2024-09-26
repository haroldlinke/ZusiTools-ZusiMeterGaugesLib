using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(WatchDisplayType), typeof(Visibility))]
    public class WatchDisplay2VisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            WatchDisplayType wdt = (WatchDisplayType)value;
            return wdt == WatchDisplayType.Date ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
