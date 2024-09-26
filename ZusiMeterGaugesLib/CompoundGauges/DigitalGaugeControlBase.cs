using System.Windows;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    public class DigitalGaugeControlBase : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty GaugeStyleProperty = DependencyProperty.Register(
            "GaugeStyle",
            typeof(Style),
            typeof(DigitalGaugeControlBase),
            new PropertyMetadata(null));
        public Style GaugeStyle
        {
            get { return (Style)GetValue(GaugeStyleProperty); }
            set { SetValue(GaugeStyleProperty, value); }
        }

        //---------------------------------------------------------------------
        public DigitalGaugeControlBase()
        { }

        //---------------------------------------------------------------------
        private void PB_Steuerwagen_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed)
            {
                IsSteuerwagen = !IsSteuerwagen;
                AppHelper.BringZusiToFront();
            }
        }

        //---------------------------------------------------------------------
        private void PB_Variants_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed)
            {
                uint n = CountVariants;
                if (n > 0)
                    SelectedVariant = (SelectedVariant + 1) % n;
                AppHelper.BringZusiToFront();
            }
        }
    }
}
