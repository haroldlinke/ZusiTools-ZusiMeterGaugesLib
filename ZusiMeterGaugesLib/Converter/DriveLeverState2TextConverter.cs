using System;
using System.Globalization;
using System.Windows.Data;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    public class DriveLeverState2TextConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            {
                return ((DriveLeverState)values[0]) switch
                {
                    DriveLeverState.Brake => "Bremsen",
                    DriveLeverState.Drive => "Fahren",
                    DriveLeverState.EmergencyBrake => "Schnellbremsung",
                    DriveLeverState.SettingMaximum => "höchste Schaltstufe",
                    DriveLeverState.SettingNeutral => "Schaltstufe neutral",
                    _ => null,
                };
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
