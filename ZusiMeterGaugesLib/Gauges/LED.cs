using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class LED : Control
    {
        //---------------------------------------------------------------------
        public static DependencyProperty ColorProperty = DependencyProperty.Register(
            "Color",
            typeof(LEDColor),
            typeof(LED),
            new FrameworkPropertyMetadata(LEDColor.Red, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("LED")]
        public LEDColor Color
        {
            get { return (LEDColor)GetValue(ColorProperty); }
            set { SetValue(ColorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            "Status",
            typeof(bool),
            typeof(LED),
            new PropertyMetadata(false));
        [Category("LED")]
        public bool Status
        {
            get { return (bool)GetValue(StatusProperty); }
            set { SetValue(StatusProperty, value); }
        }

        //---------------------------------------------------------------------
        static LED()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LED), new FrameworkPropertyMetadata(typeof(LED)));
        }
    }
}
