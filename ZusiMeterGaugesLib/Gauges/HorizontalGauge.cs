using System;
using System.Windows;

namespace ZusiMeterGaugesLib.Gauges
{
    public class HorizontalGauge : LinearGaugeBase
    {
        //---------------------------------------------------------------------
        static HorizontalGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(HorizontalGauge), new FrameworkPropertyMetadata(typeof(HorizontalGauge)));
        }

        //---------------------------------------------------------------------
        protected override double CalcNeedlePos(double value)
        {
            double r = (value - Minimum) / (Maximum - Minimum);
            if (r < 0 || r > 1.0)
                Overflow = true;
            r = Math.Max(0.0, Math.Min(1.0, r));
            return _rect is not null ? (_rect.ActualWidth - 4.5) * r : 0;
        }
    }
}
