using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.Gauges
{
    public class SlideSwitch : Control
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelPlacementProperty = DependencyProperty.Register(
            "LabelPlacement",
            typeof(LabelPlacement),
            typeof(SlideSwitch),
            new FrameworkPropertyMetadata(LabelPlacement.Top, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Switch")]
        public LabelPlacement LabelPlacement
        {
            get { return (LabelPlacement)GetValue(LabelPlacementProperty); }
            set { SetValue(LabelPlacementProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelsProperty = DependencyProperty.Register(
            "Labels",
            typeof(ObservableCollection<string>),
            typeof(SlideSwitch),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Switch")]
        public ObservableCollection<string> Labels
        {
            get { return (ObservableCollection<string>)GetValue(LabelsProperty); }
            set { SetValue(LabelsProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NotchPosProperty = DependencyProperty.Register(
            "NotchPos",
            typeof(double),
            typeof(SlideSwitch),
            new PropertyMetadata(0.0));
        [Browsable(false)]
        public double NotchPos
        {
            get { return (double)GetValue(NotchPosProperty); }
            set { SetValue(NotchPosProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NotchesProperty = DependencyProperty.Register(
            "Notches",
            typeof(ObservableCollection<double>),
            typeof(SlideSwitch),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Switch")]
        public ObservableCollection<double> Notches
        {
            get { return (ObservableCollection<double>)GetValue(NotchesProperty); }
            set { SetValue(NotchesProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedNotchProperty = DependencyProperty.Register(
            "SelectedNotch",
            typeof(uint),
            typeof(SlideSwitch),
            new FrameworkPropertyMetadata(0u, FrameworkPropertyMetadataOptions.AffectsRender, OnSelectedNotchChanged));
        [Category("Switch")]
        public uint SelectedNotch
        {
            get { return (uint)GetValue(SelectedNotchProperty); }
            set { SetValue(SelectedNotchProperty, value); }
        }

        public event SelectedNotchEventHandler SelectedNotchChanged;

        //---------------------------------------------------------------------
        static SlideSwitch()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SlideSwitch), new FrameworkPropertyMetadata(typeof(SlideSwitch)));
        }

        //---------------------------------------------------------------------
        public SlideSwitch()
        {
            ObservableCollection<double> notches = new();
            notches.CollectionChanged += Notches_CollectionChanged;
            SetValue(NotchesProperty, notches);

            ObservableCollection<string> labels = new();
            labels.CollectionChanged += Labels_CollectionChanged;
            SetValue(LabelsProperty, labels);

            MouseLeftButtonDown += SlideSwitch_MouseLeftButtonDown;
            MouseRightButtonDown += SlideSwitch_MouseRightButtonDown;

            SizeChanged += (s, e) => RecalcNotches();
        }

        //---------------------------------------------------------------------
        private void Labels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RecalcNotches();
        }

        //---------------------------------------------------------------------
        private void Notches_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnSelectedNotchChanged(SelectedNotch);
        }

        //---------------------------------------------------------------------
        protected override void OnRender(DrawingContext dc)
        {
            if (Labels is null || Labels.Count == 0)
                return;

            //Pen pen = new Pen(Foreground, 2);
            Typeface typeface = new(FontFamily, FontStyle, FontWeight, FontStretch);

            double dx = (ActualWidth - 22) / Math.Max(1, (Labels.Count - 1));
            double y = LabelPlacement == LabelPlacement.Top ? 0 : ActualHeight * 0.5;

            double x = 12;
            for (int i = 0; i < Labels.Count; i++)
            {
                FormattedText ftxt = new(Labels[i], CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, FontSize, Foreground, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                dc.DrawText(ftxt, new Point(Math.Round(x - ftxt.Width * 0.5), y));
                x += dx;
            }
        }

        //---------------------------------------------------------------------
        private static void OnSelectedNotchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as SlideSwitch).OnSelectedNotchChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnSelectedNotchChanged(uint value)
        {
            double np = 0;

            if (Notches.Count > 0)
            {
                np = Notches[(int)value % Notches.Count];
            }
            NotchPos = np;
            SelectedNotchChanged?.Invoke(this, new SelectedNotchEventArgs((int)value));
        }

        //---------------------------------------------------------------------
        private void SlideSwitch_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            RightButtonDown();
            AppHelper.BringZusiToFront();
            e.Handled = true;
        }

        //---------------------------------------------------------------------
        protected virtual void RightButtonDown()
        {
            if (Notches.Count > 0)
            {
                int sn = (int)SelectedNotch + 1;
                if (sn < Notches.Count)
                {
                    SelectedNotch = (uint)sn;
                }
            }
        }

        //---------------------------------------------------------------------
        private void SlideSwitch_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            LeftButtonDown();
            AppHelper.BringZusiToFront();
            e.Handled = true;
        }

        //---------------------------------------------------------------------
        protected virtual void LeftButtonDown()
        {
            if (Notches.Count > 0)
            {
                int sn = (int)SelectedNotch - 1;
                if (sn >= 0)
                {
                    SelectedNotch = (uint)sn;
                }
            }
        }

        //---------------------------------------------------------------------
        private void RecalcNotches()
        {
            Notches.Clear();

            double w = ActualWidth - 2;
            if (w > 0 && Labels.Count > 0)
            {
                int n = Labels.Count;
                for (int i = 0; i < (n - 1); i++)
                {
                    Notches.Add(i * w / n);
                }
                Notches.Add(w - 20);
            }

            OnSelectedNotchChanged(SelectedNotch);
        }
    }
}
