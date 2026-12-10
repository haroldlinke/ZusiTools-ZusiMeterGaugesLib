using Sovoma.WPF;
using Sovoma.WPF.MathEx;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class RoundDial : Dial
    {
        private class Renderer
        {
            private readonly RoundDial _dial;
            private Pen _pen;
            //private Pen _redPen;
            private Pen _smallPen;
            private readonly Typeface _typeface;
            private double _start;
            private double _end;
            private double _x;
            private double _y;
            private double _w;
            private double _h;
            private double _we;
            private double _he;
            private double _w3;
            private double _h3;

            public Renderer(RoundDial dial)
            {
                _dial = dial;
                _typeface = new Typeface(_dial.FontFamily, _dial.FontStyle, _dial.FontWeight, _dial.FontStretch);
            }

            public void Render(DrawingContext dc)
            {
                double a;
                double da;
                double e;
                double r;

                _pen = new Pen(_dial.Foreground, _dial.StrokeThickness) { EndLineCap = PenLineCap.Square, StartLineCap = PenLineCap.Square };
                _smallPen = new Pen(_dial.SmallTickBrush ?? _dial.Foreground, _dial.SmallTickThickness) { EndLineCap = PenLineCap.Square, StartLineCap = PenLineCap.Square };

#if false
                _redPen = new Pen(Brushes.OrangeRed, _dial.StrokeThickness) { EndLineCap = PenLineCap.Square, StartLineCap = PenLineCap.Square };
                dc.DrawLine(_redPen, new Point(0, _dial.ActualHeight * 0.5), new Point(_dial.ActualWidth, _dial.ActualHeight * 0.5));
                dc.DrawLine(_redPen, new Point(_dial.ActualWidth * 0.5, 0), new Point(_dial.ActualWidth * 0.5, _dial.ActualHeight));
#endif

                _start = Math2D.Radians(_dial.StartAngle - 90);
                _end = Math2D.Radians(_dial.EndAngle - 90);

                if (_dial.DrawDialRange)
                {
                    Rect rect = new(new Size(_dial.ActualWidth, _dial.ActualHeight));
                    dc.DrawArcR(Brushes.Transparent, _pen, rect, _start, _end - _start);
                }

                _x = _w = _dial.ActualWidth * 0.5;
                _y = _h = _dial.ActualHeight * 0.5;

                if (_dial.LabelPosition == LabelPosition.Outside)
                {
                    _w3 = _w + 18;
                    _h3 = _h + 18;
                }
                else
                {
                    _w3 = _w - _dial.LabelOffset; // 8.0.4: bisher fest 31
                    _h3 = _h - _dial.LabelOffset;
                }

                // small ticks
                if (_dial.SmallTickFrequency != 0)
                {
                    if (_dial.LabelPosition == LabelPosition.Outside)
                    {
                        _we = _w + _dial.SmallTickLength;
                        _he = _h + _dial.SmallTickLength;
                    }
                    else
                    {
                        _we = _w - _dial.SmallTickLength;
                        _he = _h - _dial.SmallTickLength;
                    }

                    r = _dial.SmallTickFrequency / (_dial.Maximum - _dial.Minimum);
                    da = Math2D.Radians((_dial.EndAngle - _dial.StartAngle) * r);
                    e = _end + da * 0.1;
                    for (a = _start; a < e; a += da)
                    {
                        DrawTick(dc, a, _smallPen);
                    }
                }

                // large ticks & tick label
                double tf = _dial.TickFrequency / _dial.Scale;
                double v = _dial.Minimum / _dial.Scale;
                int ntick = 0;
                if (_dial.LabelPosition == LabelPosition.Outside)
                {
                    _we = _w + _dial.TickLength;
                    _he = _h + _dial.TickLength;
                }
                else
                {
                    _we = _w - _dial.TickLength;
                    _he = _h - _dial.TickLength;
                }

                r = _dial.TickFrequency / (_dial.Maximum - _dial.Minimum);
                da = Math2D.Radians((_dial.EndAngle - _dial.StartAngle) * r);
                e = _end + da * 0.1;
                for (a = _start; a < e; a += da)
                {
                    DrawTick(dc, a, /*v == 0 ? _redPen : */_pen);
                    if (ntick > 0 || !_dial.SuppressFirstTickLabel)
                    {
                        if (_dial.LabelingFrequency > 0 && (ntick % _dial.LabelingFrequency) == 0)
                        {
                            if (v == 0 || tf >= 1)
                            {
                                DrawTickLabel(dc, (int)v, a);
                            }
                            else
                            {
                                DrawTickLabel(dc, v, a);
                            }
                        }
                    }
                    v += tf;
                    ntick++;
                }

                if (_dial.AdditionalLabels is not null)
                {
                    foreach (AdditionalLabel al in _dial.AdditionalLabels)
                    {
                        if (al.Value >= _dial.Minimum && al.Value <= _dial.Maximum)
                        {
                            r = al.Value / (_dial.Maximum - _dial.Minimum);
                            a = _start + Math2D.Radians((_dial.EndAngle - _dial.StartAngle) * r);
                            DrawTickLabel(dc, al.Label, a);
                        }
                    }
                }
            }

            private void DrawTick(DrawingContext dc, double angle, Pen pen)
            {
                double cos = Math.Cos(angle);
                double sin = Math.Sin(angle);

                double xs = _x + cos * _w;
                double ys = _y + sin * _h;
                double xe = _x + cos * _we;
                double ye = _y + sin * _he;
                dc.DrawLine(pen, new Point(xs, ys), new Point(xe, ye));
            }

            private void DrawTickLabel(DrawingContext dc, double value, double angle)
            {
                DrawTickLabel(dc, value.ToString("N1"), angle);
            }

            private void DrawTickLabel(DrawingContext dc, int value, double angle)
            {
                DrawTickLabel(dc, value.ToString(), angle);
            }

            private void DrawTickLabel(DrawingContext dc, string label, double angle)
            {
                double cos = Math.Cos(angle);
                double sin = Math.Sin(angle);

                FormattedText ftxt = new(label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, _typeface, _dial.FontSize, _dial.Foreground, VisualTreeHelper.GetDpi(_dial).PixelsPerDip);
                double xt = _x + cos * _w3;
                double yt = _y + sin * _h3;
                // 30.04.2020: Skalenbeschriftung leicht zu tief, deshalb ftxt.Extent-Faktor auf 0.8 erhöht
                dc.DrawText(ftxt, new Point(xt - ftxt.Width * 0.5, yt - ftxt.Extent * 0.8));
            }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DrawDialRangeProperty = DependencyProperty.Register(
            "DrawDialRange",
            typeof(bool),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public bool DrawDialRange
        {
            get { return (bool)GetValue(DrawDialRangeProperty); }
            set { SetValue(DrawDialRangeProperty, value); }
        }

        //---------------------------------------------------------------------
        // 8.0.4: Abstand der Skalenbeschriftung vom Rand bei innenliegender Beschriftung (bisher fest 31)
        public static readonly DependencyProperty LabelOffsetProperty = DependencyProperty.Register(
            "LabelOffset",
            typeof(double),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(31.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public double LabelOffset
        {
            get { return (double)GetValue(LabelOffsetProperty); }
            set { SetValue(LabelOffsetProperty, value); }
        }

        //---------------------------------------------------------------------
        // 8.0.4: eigene Farbe fuer die kleinen Skalenstriche (null = Vordergrundfarbe)
        public static readonly DependencyProperty SmallTickBrushProperty = DependencyProperty.Register(
            "SmallTickBrush",
            typeof(Brush),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public Brush SmallTickBrush
        {
            get { return (Brush)GetValue(SmallTickBrushProperty); }
            set { SetValue(SmallTickBrushProperty, value); }
        }

        //---------------------------------------------------------------------
        // 8.0.4: Strichstaerke der kleinen Skalenstriche (bisher fest 1)
        public static readonly DependencyProperty SmallTickThicknessProperty = DependencyProperty.Register(
            "SmallTickThickness",
            typeof(double),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public double SmallTickThickness
        {
            get { return (double)GetValue(SmallTickThicknessProperty); }
            set { SetValue(SmallTickThicknessProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty EndAngleProperty = DependencyProperty.Register(
            "EndAngle",
            typeof(double),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(135.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public double EndAngle
        {
            get { return (double)GetValue(EndAngleProperty); }
            set { SetValue(EndAngleProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelPositionProperty = DependencyProperty.Register(
            "LabelPosition",
            typeof(LabelPosition),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(LabelPosition.Outside, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public LabelPosition LabelPosition
        {
            get { return (LabelPosition)GetValue(LabelPositionProperty); }
            set { SetValue(LabelPositionProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
            "StartAngle",
            typeof(double),
            typeof(RoundDial),
            new FrameworkPropertyMetadata(-135.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Category("Dial")]
        public double StartAngle
        {
            get { return (double)GetValue(StartAngleProperty); }
            set { SetValue(StartAngleProperty, value); }
        }

        //---------------------------------------------------------------------
        static RoundDial()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(RoundDial), new FrameworkPropertyMetadata(typeof(RoundDial)));
        }

        //---------------------------------------------------------------------
        protected override void OnRender(DrawingContext dc)
        {
            Renderer renderer = new(this);
            renderer.Render(dc);
        }
    }
}
