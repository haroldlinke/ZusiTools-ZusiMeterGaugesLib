using System;
using System.Windows;
using System.Windows.Controls;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class DigitalDisplay : Control
    {
        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyDisplay = DependencyProperty.RegisterReadOnly(
            "Display",
            typeof(string),
            typeof(DigitalDisplay),
            new PropertyMetadata("0"));
        public static readonly DependencyProperty DisplayProperty = _keyDisplay.DependencyProperty;
        public string Display
        {
            get { return (string)GetValue(DisplayProperty); }
            private set { SetValue(_keyDisplay, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
            "Mode",
            typeof(DigitalDisplayMode),
            typeof(DigitalDisplay),
            new PropertyMetadata(DigitalDisplayMode.Normal, OnDisplayChanged));
        public DigitalDisplayMode Mode
        {
            get { return (DigitalDisplayMode)GetValue(ModeProperty); }
            set { SetValue(ModeProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TextAlignmentProperty = DependencyProperty.Register(
            "TextAlignment",
            typeof(TextAlignment),
            typeof(DigitalDisplay),
            new FrameworkPropertyMetadata(TextAlignment.Right));
        public TextAlignment TextAlignment
        {
            get { return (TextAlignment)GetValue(TextAlignmentProperty); }
            set { SetValue(TextAlignmentProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyDecilePlace = DependencyProperty.RegisterReadOnly(
            "DecilePlace",
            typeof(string),
            typeof(DigitalDisplay),
            new FrameworkPropertyMetadata("0"));
        public static readonly DependencyProperty DecilePlaceProperty = _keyDecilePlace.DependencyProperty;
        public string DecilePlace
        {
            get { return (string)GetValue(DecilePlaceProperty); }
            private set { SetValue(_keyDecilePlace, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NumDecimalsProperty = DependencyProperty.Register(
            "NumDecimals",
            typeof(uint),
            typeof(DigitalDisplay),
            new FrameworkPropertyMetadata(0u, OnDisplayChanged));
        public uint NumDecimals
        {
            get { return (uint)GetValue(NumDecimalsProperty); }
            set { SetValue(NumDecimalsProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(double),
            typeof(DigitalDisplay),
            new FrameworkPropertyMetadata(0.0, OnDisplayChanged));
        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        //---------------------------------------------------------------------
        static DigitalDisplay()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DigitalDisplay), new FrameworkPropertyMetadata(typeof(DigitalDisplay)));
        }

        //---------------------------------------------------------------------
        private static void OnDisplayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as DigitalDisplay).UpdateDisplay();
        }

        //---------------------------------------------------------------------
        private void UpdateDisplay()
        {
            if (Mode == DigitalDisplayMode.Normal)
            {
                if (NumDecimals > 0)
                {
                    string fmt = string.Format("N{0}", NumDecimals);
                    Display = Value.ToString(fmt);
                }
                else
                {
                    Display = ((int)Math.Round(Value)).ToString();
                }
            }
            else
            {
                int v = (int)(Value * 0.001);
                Display = v.ToString("D5");

                v = (int)Math.Floor(Value * 0.01) % 10;
                DecilePlace = v.ToString();
            }
        }
    }
}
