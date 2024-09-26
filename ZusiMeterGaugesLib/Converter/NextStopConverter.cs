using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(double), typeof(string))]
    public class NextStopValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is double d && !double.IsPositiveInfinity(d) ? Math.Round(d).ToString() : string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
