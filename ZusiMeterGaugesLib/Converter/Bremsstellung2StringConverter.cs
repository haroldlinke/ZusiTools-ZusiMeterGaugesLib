using System;
using System.Globalization;
using System.Windows.Data;
using ZusiKlassenLib.Vehicle;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(Bremsstellung), typeof(string))]
    public class Bremsstellung2StringConverter : IValueConverter
    { 
        private static readonly string[] _strings =
        {
            "---",
            "G",
            "P",
            "P+Mg",
            "R",
            "R+Mg"
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Bremsstellung b ? _strings[(int)b] : _strings[0];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s)
            {
                for (int i = 0; i < _strings.Length; i++)
                {
                    if (string.Compare(_strings[i], s, false) == 0)
                    {
                        return (Bremsstellung)i;
                    }
                }
            }

            return Bremsstellung.Unknown;
        }
    }
}
