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
    [ValueConversion(typeof(object), typeof(IndicatorType))]
    public class NumToIndicatorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null)
            {
                throw new NotSupportedException("NumToIndicatorConverter: Nullable is not supported.");
            }

            if (value is int i)
            {
                return (IndicatorType)i;
            }
            else if (value is uint u)
            {
                return (IndicatorType)u;
            }
            else
            {
                throw new NotSupportedException(string.Format("NumToIndicatorConverter: {0} is not supported (yet).", value.GetType()));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
