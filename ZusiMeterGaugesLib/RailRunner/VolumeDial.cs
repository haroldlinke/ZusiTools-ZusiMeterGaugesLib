using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.TheRailRunner
{
    [TemplatePart(Name = "PART_Button", Type = typeof(PushButton))]
    public class VolumeDial : Control
    {
        public const double SoundK = Math.E - 1.0;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsLitProperty = DependencyProperty.Register(
            "IsLit",
            typeof(bool),
            typeof(VolumeDial),
            new PropertyMetadata(false));
        public bool IsLit
        {
            get { return (bool)GetValue(IsLitProperty); }
            set { SetValue(IsLitProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsButtonEnabledProperty = DependencyProperty.Register(
            "IsButtonEnabled",
            typeof(bool),
            typeof(VolumeDial),
            new PropertyMetadata(false));
        public bool IsButtonEnabled
        {
            get { return (bool)GetValue(IsButtonEnabledProperty); }
            set { SetValue(IsButtonEnabledProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LightRingBrushProperty = DependencyProperty.Register(
            "LightRingBrush",
            typeof(Brush),
            typeof(VolumeDial),
            new PropertyMetadata(Brushes.DarkGray));
        public Brush LightRingBrush
        {
            get { return (Brush)GetValue(LightRingBrushProperty); }
            set { SetValue(LightRingBrushProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum",
            typeof(double),
            typeof(VolumeDial),
            new PropertyMetadata(1.0, OnMaximumChanged));
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            "Minimum",
            typeof(double),
            typeof(VolumeDial),
            new PropertyMetadata(0.0, OnMinimumChanged));
        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyPushed = DependencyProperty.RegisterReadOnly(
            "Pushed",
            typeof(bool),
            typeof(VolumeDial),
            new PropertyMetadata(false));
        public static readonly DependencyProperty PushedProperty = _keyPushed.DependencyProperty;
        public bool Pushed
        {
            get { return (bool)GetValue(PushedProperty); }
            private set { SetValue(_keyPushed, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
            "Step",
            typeof(double),
            typeof(VolumeDial),
            new PropertyMetadata(0.02));
        public double Step
        {
            get { return (double)GetValue(StepProperty); }
            set { SetValue(StepProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(double),
            typeof(VolumeDial),
            new PropertyMetadata(0.0, OnValueChanged, OnCoerceValue));
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyVolMarker = DependencyProperty.RegisterReadOnly(
            "VolMarker",
            typeof(double),
            typeof(VolumeDial),
            new PropertyMetadata(-225.0));
        public static readonly DependencyProperty VolMarkerProperty = _keyVolMarker.DependencyProperty;
        public double VolMarker
        {
            get { return (double)GetValue(VolMarkerProperty); }
            private set { SetValue(_keyVolMarker, value); }
        }

        public event PushedChangedEventHandler PushedChanged;
        public event EventHandler ValueChanged;
        // 8.0.8: nur bei Aenderung durch den Anwender (Mausrad), nicht beim Laden/Setzen per Programm
        public event EventHandler UserValueChanged;

        //---------------------------------------------------------------------
        static VolumeDial()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VolumeDial), new FrameworkPropertyMetadata(typeof(VolumeDial)));
        }

        //---------------------------------------------------------------------
        public VolumeDial()
        {
            MouseWheel += VolumeDial_MouseWheel;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                if (Template.FindName("PART_Button", this) is Ellipse e)
                {
                    e.MouseLeftButtonDown += Button_MouseLeftButtonDown;
                    e.MouseLeftButtonUp += Button_MouseLeftButtonUp;
                }
            }
        }

        //---------------------------------------------------------------------
        private void VolumeDial_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            double alt = Value;
            if (e.Delta < 0)
            {
                Value -= Step;
            }
            else if (e.Delta > 0)
            {
                Value += Step;
            }
            e.Handled = true;
            if (Value != alt) // 8.0.8
            {
                UserValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        //---------------------------------------------------------------------
        private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as VolumeDial).OnMaximumChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnMaximumChanged(double value)
        {
            if (Value > value)
                Value = value;
        }

        //---------------------------------------------------------------------
        private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as VolumeDial).OnMinimumChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnMinimumChanged(double value)
        {
            if (Value < value)
                Value = value;
        }

        //---------------------------------------------------------------------
        private static object OnCoerceValue(DependencyObject d, object baseValue)
        {
            return (d as VolumeDial).OnCoerceValue((double)baseValue);
        }

        //---------------------------------------------------------------------
        private object OnCoerceValue(double baseValue)
        {
            return Math.Max(Minimum, Math.Min(Maximum, baseValue));
        }

        //---------------------------------------------------------------------
        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as VolumeDial).UpdateValue((double)e.NewValue);
            (d as VolumeDial).OnValueChanged();
        }

        //---------------------------------------------------------------------
        private void OnValueChanged()
        {
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void OnPushedChanged(bool pushed)
        {
            PushedChanged?.Invoke(this, new PushedChangedEventArgs(pushed));
        }

        //---------------------------------------------------------------------
        private void Button_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Pushed = false;
            if (IsButtonEnabled)
            {
                OnPushedChanged(false);
            }
            e.Handled = true;
        }

        //---------------------------------------------------------------------
        private void Button_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Pushed = true;
            if (IsButtonEnabled)
            {
                OnPushedChanged(true);
            }
            e.Handled = true;
        }

        //---------------------------------------------------------------------
        private void UpdateValue(double value)
        {
            VolMarker = value * 270 - 225;

            double v = (Math.Exp(value) - 1.0) / SoundK;
            Color c1 = Color.FromArgb(255, (byte)(90 * v), 0, 0);
            Color c2 = Color.FromArgb(255, (byte)(20 + 235 * v), (byte)(20 * v), (byte)(20 * v));

            GradientStopCollection gsc = new()
            {
                new GradientStop(c1, 0),
                new GradientStop(c2, 0.51),
                new GradientStop(c1, 1)
            };
            LightRingBrush = new LinearGradientBrush(gsc, new Point(0.5, 1), new Point(0.5, 0));
        }
    }
}
