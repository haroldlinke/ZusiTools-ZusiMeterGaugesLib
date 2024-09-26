using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ZusiMeterGaugesLib.Common;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(ControlLampColor), typeof(Brush))]
    public class ControlLampColor2BrushConverter : IValueConverter
    {
        private static readonly Brush[] _brushes =
        {
            Application.Current.TryFindResource(GaugeColors.ControlLamp_RedBrushKey) as Brush,               
            Application.Current.TryFindResource(GaugeColors.ControlLamp_YellowBrushKey) as Brush,
            Application.Current.TryFindResource(GaugeColors.ControlLamp_GreenBrushKey) as Brush,
            Application.Current.TryFindResource(GaugeColors.ControlLamp_BlueBrushKey) as Brush,
            Application.Current.TryFindResource(GaugeColors.ControlLamp_WhiteBrushKey) as Brush
        };
        private static readonly Brush _brushOff = Application.Current.TryFindResource(GaugeColors.ControlLamp_BkgndOffBrushKey) as Brush;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ControlLampColor clc && (int)clc >= 0 && (int)clc < _brushes.Length)
            {
                return _brushes[(int)clc];
            }

            return _brushOff;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
