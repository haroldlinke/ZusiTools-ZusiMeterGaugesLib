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
    [ValueConversion(typeof(StatusSifaHupe), typeof(uint))]
    public class StatusSifaHupe2Uint : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (uint)(StatusSifaHupe)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (StatusSifaHupe)(uint)value;
        }
    }
}
