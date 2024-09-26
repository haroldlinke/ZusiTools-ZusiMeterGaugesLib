using System;
using System.Globalization;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(bool), typeof(uint))]
    public class Bool2UIntConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? 1u : 0u;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (uint)value != 0u;
        }
    }
}
