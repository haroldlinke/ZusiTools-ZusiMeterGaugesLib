using Sovoma;
using System;
using System.Globalization;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(double), typeof(double))]
    public class CornerRadiusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is double))
            {
                return 0.0;
            }

            double m = parameter is double d ? d : 0;
            if (parameter is string p)
            {
                if (!string.IsNullOrEmpty(p))
                {
                    double.TryParse(p, NumberStyles.Float, Cultures.EnUS, out m);
                }
            }

            return (double)value * m;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
