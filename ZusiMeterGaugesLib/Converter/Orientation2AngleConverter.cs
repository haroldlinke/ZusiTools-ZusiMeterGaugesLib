using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(Orientation), typeof(double))]
    public class Orientation2AngleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (Orientation)value == Orientation.Horizontal ? 0.0 : -90.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (double)value == 0 ? Orientation.Horizontal : Orientation.Vertical;
        }
    }
}
