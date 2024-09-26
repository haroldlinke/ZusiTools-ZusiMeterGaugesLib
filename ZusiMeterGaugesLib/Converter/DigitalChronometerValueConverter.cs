using System;
using System.Globalization;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    public class DigitalChronometerValueConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            int h = (int)(double)values[0];
            int m = (int)(double)values[1];
            int s = (int)(double)values[2];
            return string.Format("{0:D2}:{1:D2}:{2:D2}", h, m, s);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
