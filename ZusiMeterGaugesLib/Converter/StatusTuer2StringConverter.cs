using System;
using System.Globalization;
using System.Windows.Data;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(StatusTuer), typeof(string))]
    public class StatusTuer2StringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Tueren.StatusTuer2String((StatusTuer)value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
