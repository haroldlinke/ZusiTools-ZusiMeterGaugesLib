using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(StatusSeitenwahlschalter), typeof(uint))]
    public class StatusSeitenwahlschalter2Uint : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((StatusSeitenwahlschalter)value) switch
            {
                StatusSeitenwahlschalter.Left => 3u,
                StatusSeitenwahlschalter.Right => 1u,
                StatusSeitenwahlschalter.Both => 2u,
                _ => 0u,//case StatusSeitenwahlschalter.Closed:
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((uint)value) switch
            {
                1 => StatusSeitenwahlschalter.Right,
                2 => StatusSeitenwahlschalter.Both,
                3 => StatusSeitenwahlschalter.Left,
                _ => StatusSeitenwahlschalter.Closed,
            };
        }
    }
}
