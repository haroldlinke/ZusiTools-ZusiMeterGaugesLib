using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(float), typeof(int))]
    public class RunningDataDistanceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is float d)
            {
                if (d < 0)
                {
                    return 0;
                }
                else if (d > 4000)
                {
                    int i = (int)(d - 4000);
                    return (i + 99) / 200 * 200 + 4000;
                }
                else
                {
                    return (int)Math.Round(d, 0);
                }
            }

            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    [ValueConversion(typeof(float), typeof(int))]
    public class RunningDataSpeedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is float d ? (int)Math.Round(Math.Max(d * 3.6, 0), 0) : 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
