using System;
using System.Windows;

namespace ZusiMeterGaugesLib.Gauges
{
    public class VerticalGauge : LinearGaugeBase
    {
        //---------------------------------------------------------------------
        static VerticalGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VerticalGauge), new FrameworkPropertyMetadata(typeof(VerticalGauge)));
        }

        //---------------------------------------------------------------------
        protected override double CalcNeedlePos(double value)
        {
            double r = (value - Minimum) / (Maximum - Minimum);
            if (r < 0 || r > 1.0)
                Overflow = true;
            r = 1.0 - Math.Max(0.0, Math.Min(1.0, r));
            return _rect is not null ? (_rect.ActualHeight - 4.5) * r : 0;
        }
    }
}
