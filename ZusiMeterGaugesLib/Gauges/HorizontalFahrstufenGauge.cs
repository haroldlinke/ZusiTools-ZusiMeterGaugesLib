using System.Windows;

namespace ZusiMeterGaugesLib.Gauges
{
    public class HorizontalFahrstufenGauge : HorizontalGauge
    {
        //---------------------------------------------------------------------
        static HorizontalFahrstufenGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(HorizontalFahrstufenGauge), new FrameworkPropertyMetadata(typeof(HorizontalFahrstufenGauge)));
        }
    }
}
