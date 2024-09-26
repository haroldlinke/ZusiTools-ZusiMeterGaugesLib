using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.SwitchPoint
{
    public class SwitchPointIconSelector : DataTemplateSelector
    {
        public DataTemplate Automatic { get; set; }
        public DataTemplate Manual { get; set; }
        public DataTemplate Unknown { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DataTemplate result = null;

            if (item is Weiche w)
            {
                result = w.UmlaufModus switch
                {
                    WeichenUmlaufModus.Automatic => Automatic,
                    WeichenUmlaufModus.Manual => Manual,
                    _ => Unknown
                };
            }

            return result ?? base.SelectTemplate(item, container);
        }
    }

    public class SwitchPointSymbolSelector : DataTemplateSelector
    {
        public DataTemplate ArcLeftTrunk { get; set; }
        public DataTemplate ArcRightTrunk { get; set; }
        public DataTemplate LeftTrunk { get; set; }
        public DataTemplate RightTrunk { get; set; }
        public DataTemplate Straight { get; set; }
        public DataTemplate Heart { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DataTemplate result = null;

            if (item is Weiche w)
            {
                result = w.Lage switch
                {
                    WeichenLage.GrundstellungSpitz => Straight,
                    WeichenLage.Spitz => GetTrunkTemplate(w.Bauart),
                    _ => Heart
                };
            }

            return result ?? base.SelectTemplate(item, container);
        }

        private DataTemplate GetTrunkTemplate(WeichenBauart bauart)
        {
            return bauart switch
            {
                WeichenBauart.EOWDKWLinks or WeichenBauart.EOWLinks or WeichenBauart.HandDKWLinks or WeichenBauart.HandweicheLinks => LeftTrunk,
                WeichenBauart.EOWDKWRechts or WeichenBauart.EOWRechts or WeichenBauart.HandDKWRechts or WeichenBauart.HandweicheRechts => RightTrunk,
                _ => null,
            };
        }
    }
}
