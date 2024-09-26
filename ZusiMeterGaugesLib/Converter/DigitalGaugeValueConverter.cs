using System;
using System.Globalization;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class DigitalGaugeValueConverter : IMultiValueConverter
    {
        //---------------------------------------------------------------------
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 3 || values[0] is not double val || double.IsNaN(val) || values[1] is not uint n || values[2] is not double scale)
            {
                return string.Empty;
            }
            else
            {
                double v = val / scale;
                if (n == 0)
                {
                    return ((int)Math.Round(v)).ToString();
                }
                else
                {
                    return v.ToString(string.Format("N{0}", n));
                }
            }
        }

        //---------------------------------------------------------------------
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
