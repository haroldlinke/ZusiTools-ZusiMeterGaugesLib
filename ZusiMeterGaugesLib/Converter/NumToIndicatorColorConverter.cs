using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(object), typeof(Brush))]
    public class NumToIndicatorColorConverter : IValueConverter
    {
        private static readonly Brush[] _brushes = new Brush[]
        {
            null,
            Brushes.OrangeRed,
            Brushes.MediumSeaGreen
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null)
            {
                throw new NotSupportedException("NumToIndicatorColorConverter: Nullable is not supported.");
            }

            if (value is int i)
            {
                return _brushes[i];
            }
            else if (value is uint u)
            {
                return _brushes[(int)u];
            }
            else
            {
                throw new NotSupportedException(string.Format("NumToIndicatorColorConverter: {0} is not supported (yet).", value.GetType()));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
