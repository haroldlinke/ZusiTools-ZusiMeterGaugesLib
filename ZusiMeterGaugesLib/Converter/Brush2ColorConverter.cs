using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(SolidColorBrush), typeof(Color))]
    public class Brush2ColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is SolidColorBrush b) ? b.Color : Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is Color c) ? new SolidColorBrush(c) : null;
        }
    }
}
