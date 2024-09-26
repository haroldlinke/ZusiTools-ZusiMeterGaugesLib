using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Gauges
{
    public class DriveLeverDial : Control
    {
        private readonly Pen _pen = new Pen(Brushes.Black, 1.0);

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FillProperty = DependencyProperty.Register(
            "Fill",
            typeof(Brush),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));
        public Brush Fill
        {
            get { return (Brush)GetValue(FillProperty); }
            set { SetValue(FillProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasFastBrakeProperty = DependencyProperty.Register(
            "HasFastBrake",
            typeof(bool),
            typeof(DriveLeverDial),
            new PropertyMetadata(true));
        public bool HasFastBrake
        {
            get { return (bool)GetValue(HasFastBrakeProperty); }
            set { SetValue(HasFastBrakeProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum",
            typeof(double),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(22.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeedlePosProperty = DependencyProperty.Register(
            "NeedlePos",
            typeof(double),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public double NeedlePos
        {
            get { return (double)GetValue(NeedlePosProperty); }
            set { SetValue(NeedlePosProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeutralProperty = DependencyProperty.Register(
            "Neutral",
            typeof(double),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(8.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public double Neutral
        {
            get { return (double)GetValue(NeutralProperty); }
            set { SetValue(NeutralProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
            "Stroke",
            typeof(Brush),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender, OnStrokeChanged));
        public Brush Stroke
        {
            get { return (Brush)GetValue(StrokeProperty); }
            set { SetValue(StrokeProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
            "StrokeThickness",
            typeof(double),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender, OnStrokeThicknessChanged));
        public double StrokeThickness
        {
            get { return (double)GetValue(StrokeThicknessProperty); }
            set { SetValue(StrokeThicknessProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(double),
            typeof(DriveLeverDial),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        //---------------------------------------------------------------------
        static DriveLeverDial()
        {
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(DriveLeverDial), new PropertyMetadata(typeof(DriveLeverDial)));
        }

        //---------------------------------------------------------------------
        protected override void OnRender(DrawingContext dc)
        {
#if false
            Rect rct = new Rect(0, 0, ActualWidth, ActualHeight);
            dc.DrawRectangle(Brushes.AliceBlue, null, rct);
#endif

            PointCollection points = new PointCollection();

#if false
            // Outline
            StreamGeometry g1 = new StreamGeometry();
            double y = Math.Round(ActualHeight * 0.5) + 1;
            using (StreamGeometryContext sgc = g1.Open())
            {
                sgc.BeginFigure(new Point(4.5, y), false, false);

                points.Add(new Point(4.5, ActualHeight - 0.5));
                points.Add(new Point(ActualWidth - 4.5, ActualHeight - 0.5));
                points.Add(new Point(ActualWidth - 4.5, y));

                sgc.PolyLineTo(points, true, true);
                dc.DrawGeometry(null, _pen, g1);
            }
#else
            double y = Math.Round(ActualHeight * 0.5) + 1;
#endif

            double n = Neutral;
            double v = Value;

            // Drive/brake marker
            StreamGeometry g2 = new StreamGeometry();
            points.Clear();
            using (StreamGeometryContext sgc = g2.Open())
            {
                if (v < n)
                {
                    sgc.BeginFigure(new Point(4.5, y), true, true);
                    points.Add(new Point(ActualWidth - 4.5, ActualHeight - 0.5));
                    points.Add(new Point(4.5, ActualHeight - 0.5));
                }
                else
                {
                    sgc.BeginFigure(new Point(4.5, ActualHeight - 0.5), true, true);
                    points.Add(new Point(ActualWidth - 4.5, y));
                    points.Add(new Point(ActualWidth - 4.5, ActualHeight - 0.5));
                }
                sgc.PolyLineTo(points, true, true);
                dc.DrawGeometry(Fill, _pen, g2);
            }

#if false
            // Levelticks
            double dx = 0;
            int t = 0;
            bool drawS = false;
            if (v < n)
            {
                t = (int)(n - 1);
                dx = (ActualWidth - 9) / t;
                drawS = HasFastBrake;
            }
            else if (v > n)
            {
                t = (int)(Maximum - n - 1);
                dx = (ActualWidth - 9) / t;
            }
            if (dx > 0)
            {
                y += 3;
                Point p0 = new Point(0, ActualHeight - 0.5);
                Point p1 = new Point(0, y);
                for (int i = 1; i < t; i++)
                {
                    p0.X = p1.X = dx * i + 4.5;
                    dc.DrawLine(_pen, p0, p1);
                }
                if (drawS)
                {
                    Typeface typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
                    FormattedText txt = new FormattedText("S", CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, 14, Stroke);
                    dc.DrawText(txt, new Point(0.5, -3.5));
                }
            }
#endif

            // Indicator
            StreamGeometry g3 = new StreamGeometry();
            points.Clear();
            y = Math.Round(ActualHeight * 0.5) - 1;
            using (StreamGeometryContext sgc = g3.Open())
            {
                sgc.BeginFigure(new Point(NeedlePos - 4.5, 0.5), true, true);

                points.Add(new Point(NeedlePos + 4.5, 0.5));
                points.Add(new Point(NeedlePos, y));

                sgc.PolyLineTo(points, true, true);
                dc.DrawGeometry(Fill, _pen, g3);
            }
        }

        private static void OnStrokeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as DriveLeverDial).OnStrokeChanged((Brush)e.NewValue);
        }

        private void OnStrokeChanged(Brush value)
        {
            UpdatePen(value, StrokeThickness);
        }

        private static void OnStrokeThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as DriveLeverDial).OnStrokeThicknessChanged((double)e.NewValue);
        }

        private void OnStrokeThicknessChanged(double value)
        {
            UpdatePen(Stroke, value);
        }

        private void UpdatePen(Brush brush, double thickness)
        {
            _pen.Brush = brush;
            _pen.Thickness = thickness;
        }
    }
}
