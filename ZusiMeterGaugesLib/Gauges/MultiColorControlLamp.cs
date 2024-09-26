using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class MultiColorControlLamp : ControlLamp//, IGauge, IGaugeControl
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
            "Caption",
            typeof(string),
            typeof(MultiColorControlLamp),
            new PropertyMetadata(null));
        [Category("ControlLamp")]
        public string Caption
        {
            get { return (string)GetValue(CaptionProperty); }
            set { SetValue(CaptionProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ColorsProperty = DependencyProperty.Register(
            "Colors",
            typeof(List<ControlLampColor>),
            typeof(MultiColorControlLamp),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("ControlLamp")]
        public List<ControlLampColor> Colors
        {
            get { return (List<ControlLampColor>)GetValue(ColorsProperty); }
            set { SetValue(ColorsProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(uint),
            typeof(MultiColorControlLamp),
            new PropertyMetadata(0u, OnValueChanged));
        [Category("ControlLamp")]
        public uint Value
        {
            get { return (uint)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        //---------------------------------------------------------------------
        public new string GaugeName => $"Melder {Caption}";

        //---------------------------------------------------------------------
        static MultiColorControlLamp()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MultiColorControlLamp), new FrameworkPropertyMetadata(typeof(MultiColorControlLamp)));
        }

        //---------------------------------------------------------------------
        public MultiColorControlLamp()
        {
            Colors = new List<ControlLampColor>();
            Loaded += (s, e) => DidLoad();
        }

#pragma warning disable IDE0060
        //---------------------------------------------------------------------
        public static void OnSelectedMaximumChanged(uint value)
        { }
#pragma warning restore IDE0060

        //---------------------------------------------------------------------
        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as MultiColorControlLamp).OnValueChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnValueChanged(uint value)
        {
            if (Colors is not null && Colors.Count > 0)
            {
                On = value > 0;
                Color = Colors[(int)(value % (uint)Colors.Count)];
            }
            else
            {
                On = false;
            }
        }
    }
}
