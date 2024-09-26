using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;

namespace ZusiMeterGaugesLib.Common
{
    public static class StandardNeedleColors
    {
        //---------------------------------------------------------------------
        public static ObservableCollection<ColorItem> Colors { get; } = new ObservableCollection<ColorItem>()
        {
            new ColorItem((Application.Current.FindResource(GaugeColors.Needle_RedBrushKey) as SolidColorBrush)?.Color, "rot"),
            new ColorItem((Application.Current.FindResource(GaugeColors.Needle_YellowBrushKey) as SolidColorBrush)?.Color, "gelb"),
            new ColorItem(System.Windows.Media.Colors.WhiteSmoke, "weiß"),
            new ColorItem(Color.FromArgb(255,128,128,128), "grau"),
            new ColorItem(System.Windows.Media.Colors.Black, "schwarz"),
            new ColorItem(System.Windows.Media.Colors.Green, "grün"),
            new ColorItem(System.Windows.Media.Colors.Blue, "blau"),
            new ColorItem(System.Windows.Media.Colors.Orange, "orange"),
            new ColorItem(System.Windows.Media.Colors.Brown, "braun"),
            new ColorItem(System.Windows.Media.Colors.Purple, "violett")
        };
    }
}
