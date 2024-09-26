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
    [ValueConversion(typeof(StatusNotbremssystem), typeof(uint))]
    public class StatusNotbremssystem2Uint : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((StatusNotbremssystem)value) switch
            {
                StatusNotbremssystem.NBUEaus or StatusNotbremssystem.NotbremseWirkt_NBUEaus => 0u,
                StatusNotbremssystem.NBUEdaueraktiviert => 2u,
                _ => 1u,
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
