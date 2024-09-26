using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using ZusiKlassenLib.Vehicle;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(DoorSystem), typeof(bool))]
    public class IsDoorSystemTAVConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is DoorSystem ds && ds == DoorSystem.TAV;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
