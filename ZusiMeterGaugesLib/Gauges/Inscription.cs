using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Gauges
{
    public class Inscription : TextBlock
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty AutoAdjustProperty = DependencyProperty.Register(
            "AutoAdjust",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(true, OnAutoAdjustChanged));
        [Category("Allgemein")]
        public bool AutoAdjust
        {
            get => (bool)GetValue(AutoAdjustProperty);
            set => SetValue(AutoAdjustProperty, value);
        }

        static Inscription()
        {
            TextProperty.AddOwner(typeof(Inscription), new FrameworkPropertyMetadata(OnTextChanged));
        }

        //---------------------------------------------------------------------
        public Inscription()
        {
            //Loaded += Inscription_Loaded;
        }

        //---------------------------------------------------------------------
        private void Inscription_Loaded(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(Text))
            {
                Typeface tf = new Typeface(FontFamily, FontStyle, FontWeights.Normal, FontStretch);
                FormattedText ftxt = new FormattedText(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, tf, FontSize, Foreground, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                if (ftxt.Width > ActualWidth || ftxt.Height > ActualHeight)
                {
                    LineHeight = FontSize;
                    LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                }
            }
        }

        //---------------------------------------------------------------------
        private static void OnAutoAdjustChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Inscription).OnAutoAdjustChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnAutoAdjustChanged(bool value)
        {
            Adjust(Text, value);
        }

        //---------------------------------------------------------------------
        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Inscription).OnTextChanged((string)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnTextChanged(string value)
        {
            Adjust(value, AutoAdjust);
        }

        //---------------------------------------------------------------------
        private void Adjust(string text, bool enabled)
        {
            if (enabled && !string.IsNullOrEmpty(text))
            {
                Typeface tf = new Typeface(FontFamily, FontStyle, FontWeights.Normal, FontStretch);
                FormattedText ftxt = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, tf, FontSize, Foreground, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                if (ftxt.Width > ActualWidth || ftxt.Height > ActualHeight)
                {
                    LineHeight = FontSize;
                    LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                }
            }
            else
            {
                LineHeight = double.NaN;
                LineStackingStrategy = LineStackingStrategy.MaxHeight;
            }
        }
    }
}
