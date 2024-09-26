using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.Gauges
{
    public class IndicatorSwitch : Control
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty HandlePosProperty = DependencyProperty.Register(
            "HandlePos",
            typeof(double),
            typeof(IndicatorSwitch),
            new PropertyMetadata(0.0));
        [Category("IndicatorSwitch")]
        public double HandlePos
        {
            get { return (double)GetValue(HandlePosProperty); }
            set { SetValue(HandlePosProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IndicatorProperty = DependencyProperty.Register(
            "Indicator",
            typeof(IndicatorType),
            typeof(IndicatorSwitch),
            new PropertyMetadata(IndicatorType.Off, OnIndicatorChanged));
        [Category("IndicatorSwitch")]
        public IndicatorType Indicator
        {
            get { return (IndicatorType)GetValue(IndicatorProperty); }
            set { SetValue(IndicatorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            "Orientation",
            typeof(Orientation),
            typeof(IndicatorSwitch),
            new PropertyMetadata(Orientation.Horizontal));
        [Category("Darstellung")]
        public Orientation Orientation
        {
            get { return (Orientation)GetValue(OrientationProperty); }
            set { SetValue(OrientationProperty, value); }
        }

        //---------------------------------------------------------------------
        static IndicatorSwitch()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IndicatorSwitch), new FrameworkPropertyMetadata(typeof(IndicatorSwitch)));

            EventManager.RegisterClassHandler(typeof(IndicatorSwitch), MouseLeftButtonDownEvent, new MouseButtonEventHandler(MouseLeftButtonDownEventHandler), true);
            EventManager.RegisterClassHandler(typeof(IndicatorSwitch), MouseRightButtonDownEvent, new MouseButtonEventHandler(MouseRightButtonDownEventHandler), true);
        }

        //---------------------------------------------------------------------
        private static void OnIndicatorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as IndicatorSwitch).OnIndicatorChanged((IndicatorType)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnIndicatorChanged(IndicatorType value)
        {
            HandlePos = (int)value * 19.0;
        }

        //---------------------------------------------------------------------
        private static void MouseLeftButtonDownEventHandler(object sender, MouseButtonEventArgs e)
        {
            (sender as IndicatorSwitch).LeftClick();
            AppHelper.BringZusiToFront();
            e.Handled = true;
        }

        //---------------------------------------------------------------------
        private static void MouseRightButtonDownEventHandler(object sender, MouseButtonEventArgs e)
        {
            (sender as IndicatorSwitch).RightClick();
            AppHelper.BringZusiToFront();
            e.Handled = true;
        }

        //---------------------------------------------------------------------
        private void LeftClick()
        {
            if (Indicator > IndicatorType.Off)
            {
                Indicator--;
            }
        }

        //---------------------------------------------------------------------
        private void RightClick()
        {
            if (Indicator < IndicatorType.AFBTargetSpeed)
            {
                Indicator++;
            }
        }
    }
}
