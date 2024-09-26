using Sovoma.WPF.MathEx;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.Gauges
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class SelectedNotchEventArgs : EventArgs
    {
        public int SelectedNotch { get; private set; }

        public SelectedNotchEventArgs(int sel)
        {
            SelectedNotch = sel;
        }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public delegate void SelectedNotchEventHandler(object sender, SelectedNotchEventArgs e);

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class Notch
    {
        public bool IsLit { get; set; }
        public bool IsLocked { get; set; }
        public string Label { get; set; }
        public double Position { get; set; }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class Knob : Control
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private int _direction;
        private double _knobCenterX;
        private double _knobCenterY;

        public event SelectedNotchEventHandler SelectedNotchChanged;

        #region brushes
        //---------------------------------------------------------------------
        public static readonly DependencyProperty HandleBrushProperty = DependencyProperty.Register(
            "HandleBrush",
            typeof(Brush),
            typeof(Knob),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        public Brush HandleBrush
        {
            get { return (Brush)GetValue(HandleBrushProperty); }
            set { SetValue(HandleBrushProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelBrushProperty = DependencyProperty.Register(
            "LabelBrush",
            typeof(Brush),
            typeof(Knob),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        [Obsolete("Use Foreground instead")]
        public Brush LabelBrush
        {
            get { return (Brush)GetValue(LabelBrushProperty); }
            set { SetValue(LabelBrushProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LitBrushProperty = DependencyProperty.Register(
            "LitBrush",
            typeof(Brush),
            typeof(Knob),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        public Brush LitBrush
        {
            get { return (Brush)GetValue(LitBrushProperty); }
            set { SetValue(LitBrushProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LockedLabelBrushProperty = DependencyProperty.Register(
            "LockedLabelBrush",
            typeof(Brush),
            typeof(Knob),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        public Brush LockedLabelBrush
        {
            get { return (Brush)GetValue(LockedLabelBrushProperty); }
            set { SetValue(LockedLabelBrushProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedLabelBrushProperty = DependencyProperty.Register(
            "SelectedLabelBrush",
            typeof(Brush),
            typeof(Knob),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        public Brush SelectedLabelBrush
        {
            get { return (Brush)GetValue(SelectedLabelBrushProperty); }
            set { SetValue(SelectedLabelBrushProperty, value); }
        }

        #endregion

        //---------------------------------------------------------------------
        public static readonly DependencyProperty AutoGenerateNotchesProperty = DependencyProperty.Register(
            "AutoGenerateNotches",
            typeof(bool),
            typeof(Knob),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender, OnGenerateNotchesFromLabelsChanged));
        [Category("Knob")]
        public bool AutoGenerateNotches
        {
            get { return (bool)GetValue(AutoGenerateNotchesProperty); }
            set { SetValue(AutoGenerateNotchesProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty CanRoundAboutProperty = DependencyProperty.Register(
            "CanRoundAbout",
            typeof(bool),
            typeof(Knob),
            new PropertyMetadata(true));
        [Category("Knob")]
        public bool CanRoundAbout
        {
            get { return (bool)GetValue(CanRoundAboutProperty); }
            set { SetValue(CanRoundAboutProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FirstNotchProperty = DependencyProperty.Register(
            "FirstNotch",
            typeof(double),
            typeof(Knob),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnFirstNotchChanged));
        [Category("Knob")]
        public double FirstNotch
        {
            get { return (double)GetValue(FirstNotchProperty); }
            set { SetValue(FirstNotchProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsInteractiveProperty = DependencyProperty.Register(
            "IsInteractive",
            typeof(bool),
            typeof(Knob),
            new PropertyMetadata(true));
        [Category("Knob")]
        public bool IsInteractive
        {
            get { return (bool)GetValue(IsInteractiveProperty); }
            set { SetValue(IsInteractiveProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _knobLeftKey = DependencyProperty.RegisterReadOnly(
            "KnobLeft",
            typeof(double),
            typeof(Knob),
            new FrameworkPropertyMetadata(0.0));
        public static readonly DependencyProperty KnobLeftProperty = _knobLeftKey.DependencyProperty;
        public double KnobLeft
        {
            get { return (double)GetValue(KnobLeftProperty); }
            private set { SetValue(_knobLeftKey, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty KnobSizeProperty = DependencyProperty.Register(
            "KnobSize",
            typeof(double),
            typeof(Knob),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsMeasure, OnKnobSizeChanged));
        [Category("Knob")]
        public double KnobSize
        {
            get { return (double)GetValue(KnobSizeProperty); }
            set { SetValue(KnobSizeProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _knobTopKey = DependencyProperty.RegisterReadOnly(
            "KnobTop",
            typeof(double),
            typeof(Knob),
            new FrameworkPropertyMetadata(0.0));
        public static readonly DependencyProperty KnobTopProperty = _knobTopKey.DependencyProperty;
        public double KnobTop
        {
            get { return (double)GetValue(KnobTopProperty); }
            private set { SetValue(_knobTopKey, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LitProperty = DependencyProperty.Register(
            "Lit",
            typeof(bool),
            typeof(Knob),
            new PropertyMetadata(false));
        [Category("Knob")]
        public bool Lit
        {
            get { return (bool)GetValue(LitProperty); }
            set { SetValue(LitProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NotchPosProperty = DependencyProperty.Register(
            "NotchPos",
            typeof(double),
            typeof(Knob),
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
            typeof(ObservableCollection<Notch>),
            typeof(Knob),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Knob")]
        public ObservableCollection<Notch> Notches
        {
            get { return (ObservableCollection<Notch>)GetValue(NotchesProperty); }
            set { SetValue(NotchesProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedNotchProperty = DependencyProperty.Register(
            "SelectedNotch",
            typeof(uint),
            typeof(Knob),
            new FrameworkPropertyMetadata(0u, FrameworkPropertyMetadataOptions.AffectsRender, OnSelectedNotchChanged, OnCoerceSelectedNotch));
        [Category("Knob")]
        public uint SelectedNotch
        {
            get { return (uint)GetValue(SelectedNotchProperty); }
            set { SetValue(SelectedNotchProperty, value); }
        }

        //---------------------------------------------------------------------
        static Knob()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Knob), new FrameworkPropertyMetadata(typeof(Knob)));
        }

        //---------------------------------------------------------------------
        public Knob()
        {
            ObservableCollection<Notch> notches = new();
            SetValue(NotchesProperty, notches);

            MouseLeftButtonDown += Knob_MouseLeftButtonDown;
            MouseRightButtonDown += Knob_MouseRightButtonDown;

            this.Loaded += Knob_Loaded;
        }

        //---------------------------------------------------------------------
        private void Knob_Loaded(object sender, RoutedEventArgs e)
        {
            // * != null nötig für den Designer
            if (Notches is not null)
            {
                Notches.CollectionChanged += Notches_CollectionChanged;
            }
            UpdateNotches();
        }

        //---------------------------------------------------------------------
        private static void OnKnobSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Knob)?.OnKnobSizeChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnKnobSizeChanged(double value)
        {
            if (value > 0)
            {
                if (Width < value) Width = value;
                if (Height < value) Height = value;
            }
        }

        //---------------------------------------------------------------------
        private void Notches_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            UpdateNotches();
        }

        //---------------------------------------------------------------------
        private void UpdateNotches()
        {
            if (Notches is not null && Notches.Count > 0)
            {
                if (AutoGenerateNotches)
                {
                    int n = Notches.Count;
                    for (int i = 0; i < n; i++)
                    {
                        double v = (i * 360.0 / n) + FirstNotch;
                        if (v > 180)
                        {
                            v -= 360;
                        }
                        Notches[i].Position = v;
                    }
                }

                InvalidateMeasure();
            }

            OnSelectedNotchChanged(SelectedNotch);
        }

        //---------------------------------------------------------------------
        protected override Size MeasureOverride(Size constraint)
        {
            Size minZ = new(Math.Min(KnobSize, constraint.Width), Math.Min(KnobSize, constraint.Height)); ;
            double ks_2 = KnobSize * 0.5;

            if (Notches is null || Notches.Count == 0)
            {
                _knobCenterX = _knobCenterY = ks_2;
                return minZ;
            }

            double left = double.MaxValue;
            double right = double.MinValue;
            double top = double.MaxValue;
            double bottom = double.MinValue;

            Typeface typeface = new(FontFamily, FontStyle, FontWeight, FontStretch);

            double mx = ks_2;
            double my = ks_2;
            double wt = ks_2 + 6;

            for (int i = 0; i < Notches.Count; i++)
            {
                Notch n = Notches[i];
                double a = n.Position;
                double r = Math2D.Radians(a - 90);
                double cos = Math.Cos(r);
                double sin = Math.Sin(r);

                double x = mx + cos * wt;
                double y = my + sin * wt;
                if (!string.IsNullOrEmpty(n.Label))
                {
                    FormattedText ftxt = new(n.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, FontSize, Brushes.Black, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    if ((Math.Abs(a) % 180) == 0)
                    {
                        x -= ftxt.Width * 0.5;
                    }
                    else if (a < 0)
                    {
                        x -= ftxt.Width;
                    }
                    y += ftxt.Height * (sin - 1) * 0.4;

                    double xr = x + ftxt.Width;
                    double yb = y + ftxt.Height;
                    if (x < left) left = x;
                    if (xr > right) right = xr;
                    if (y < top) top = y;
                    if (yb > bottom) bottom = yb;
                }
            }

            left = Math.Min(left, 0);
            top = Math.Min(top, 0);
            _knobCenterX = mx - left;
            _knobCenterY = my - top;

            KnobLeft = _knobCenterX - ks_2;
            KnobTop = _knobCenterY - ks_2;

            double w = Math.Max(minZ.Width, Math.Max(right - left, _knobCenterX + ks_2));
            double h = Math.Max(minZ.Height, Math.Max(bottom - top, _knobCenterY + ks_2));

            return new Size(w, h);
        }

        //---------------------------------------------------------------------
        protected override void OnRender(DrawingContext dc)
        {
            if (Notches is null || Notches.Count == 0)
                return;

            Typeface typeface = new(FontFamily, FontStyle, FontWeight, FontStretch);

            double wt = KnobSize * 0.5 + 6;

            for (int i = 0; i < Notches.Count; i++)
            {
                Notch n = Notches[i];
                if (string.IsNullOrEmpty(n.Label))
                {
                    continue;
                }

                double a = n.Position;
                double r = Math2D.Radians(a - 90);
                double cos = Math.Cos(r);
                double sin = Math.Sin(r);

                Brush txtclr = null;
                if (IsEnabled)
                {
                    if (n.IsLocked)
                    {
                        txtclr = LockedLabelBrush;
                    }
                    else if ((uint)i == SelectedNotch)
                    {
                        txtclr = SelectedLabelBrush;
                    }
                }
                if (txtclr is null)
                {
                    txtclr = Foreground;
                }

                double x = _knobCenterX + cos * wt;
                double y = _knobCenterY + sin * wt;
                if (!string.IsNullOrEmpty(n.Label))
                {
                    FormattedText ftxt = new(n.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, FontSize, txtclr, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    if ((Math.Abs(a) % 180) == 0)
                    {
                        x -= ftxt.Width * 0.5;
                    }
                    else if (a < 0)
                    {
                        x -= ftxt.Width;
                    }
                    y += ftxt.Height * (sin - 1) * 0.4;
                    dc.DrawText(ftxt, new Point(x, y));
                }
            }
        }

        //---------------------------------------------------------------------
        private static void OnFirstNotchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Knob)?.OnFirstNotchChanged();
        }

        //---------------------------------------------------------------------
        private void OnFirstNotchChanged()
        {
            UpdateNotches();
        }

        //---------------------------------------------------------------------
        private static void OnGenerateNotchesFromLabelsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Knob)?.OnGenerateNotchesFromLabelsChanged();
        }

        //---------------------------------------------------------------------
        private void OnGenerateNotchesFromLabelsChanged()
        {
            UpdateNotches();
        }

        //---------------------------------------------------------------------
        private static object OnCoerceSelectedNotch(DependencyObject d, object baseValue)
        {
            return (d is Knob k) ? k.OnCoerceSelectedNotch((uint)baseValue) : 0;
        }

        //---------------------------------------------------------------------
        private uint OnCoerceSelectedNotch(uint baseValue)
        {
            return Notches is null || Notches.Count == 0 ? 0 : (uint)((int)baseValue % Notches.Count);
        }

        //---------------------------------------------------------------------
        private static void OnSelectedNotchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Knob).OnSelectedNotchChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnSelectedNotchChanged(uint value)
        {
            double np = 0;

            if (Notches is not null && Notches.Count > 0)
            {
                int nix = (int)value % Notches.Count;
                double oldNp = NotchPos;
                np = Notches[nix].Position;
                if (_direction != 0)
                {
                    if (_direction > 0)
                    {
                        while (np < oldNp) np += 360;
                    }
                    else
                    {
                        while (np > oldNp) np -= 360;
                    }
                    _direction = 0;
                }

                Lit = Notches[nix].IsLit;
            }
            else
            {
                Lit = false;
            }

            NotchPos = np;

            SelectedNotchChanged?.Invoke(this, new SelectedNotchEventArgs((int)value));
        }

        //---------------------------------------------------------------------
        private void Knob_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            RightButtonDown();
            AppHelper.BringZusiToFront();
        }

        //---------------------------------------------------------------------
        protected virtual void RightButtonDown()
        {
            if (IsInteractive)
            {
                TurnKnobRight(SelectedNotch);
            }
        }

        //---------------------------------------------------------------------
        private void Knob_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            LeftButtonDown();
            AppHelper.BringZusiToFront();
        }

        //---------------------------------------------------------------------
        protected virtual void LeftButtonDown()
        {
            if (IsInteractive)
            {
                TurnKnobLeft(SelectedNotch);
            }
        }

        //---------------------------------------------------------------------
        private void TurnKnobRight(uint origin)
        {
            if (Notches.Count > 0)
            {
                int sn = (int)SelectedNotch;
                do
                {
                    sn++;
                    if (sn == origin)
                        return;

                    if (sn >= Notches.Count)
                    {
                        if (!CanRoundAbout)
                            return;
                        sn = 0;
                    }
                } while (Notches[sn].IsLocked);

                _direction = 1;
                SelectedNotch = (uint)sn;
            }
        }

        //---------------------------------------------------------------------
        private void TurnKnobLeft(uint origin)
        {
            if (Notches.Count > 0)
            {
                int sn = (int)SelectedNotch;
                do
                {
                    sn--;
                    if (sn == origin)
                        return;

                    if (sn < 0)
                    {
                        if (!CanRoundAbout)
                            return;
                        sn = Notches.Count - 1;
                    }
                } while (Notches[sn].IsLocked);

                _direction = -1;
                SelectedNotch = (uint)sn;
            }
        }
    }
}
