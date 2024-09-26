using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(IndicatorType), typeof(Visibility))]
    public class IndicatorToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((IndicatorType)value) switch
            {
                IndicatorType.Off => Visibility.Collapsed,
                _ => Visibility.Visible,
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
