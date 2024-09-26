using System;
using System.Globalization;
using System.Windows.Data;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(MeasuringUnit), typeof(string))]
    public class MeasuringUnit2String : IValueConverter
    {
        private static readonly string[] _texts =
        {
            "",
            "© 2021 Holger Maaß",
            "bar",
            "m/s",
            "km/h",
            "mph",
            "V",
            "kV",
            "A",
            "A x 100",
            "kA",
            "1/min",
            "1/min x 100",
            "1/min x 1000",
            "N",
            "N x 100",
            "kN",
            "kN x 10",
            "m/s^2",
            "rad/s^2",
            "Nm",
            "%",
            "m",
            "km",
            "g",
            "kg",
            "t"
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int i = (int)(MeasuringUnit)value;
            return i >= 0 && i < _texts.Length ? _texts[i] : i.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string s = value as string;
            if (!string.IsNullOrEmpty(s))
            {
                for (int i = 0; i < _texts.Length; i++)
                {
                    if (_texts[i] == s)
                        return (MeasuringUnit)i;
                }
            }
            return MeasuringUnit.None;
        }
    }
}
