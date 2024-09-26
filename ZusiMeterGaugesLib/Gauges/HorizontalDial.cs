using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Gauges
{
    public class HorizontalDial : Dial
    {
        //---------------------------------------------------------------------
        private class Renderer
        {
            private readonly HorizontalDial _dial;
            private readonly DrawingContext _dc;
            private readonly Typeface _typeface;

            //-----------------------------------------------------------------
            public Renderer(HorizontalDial dial, DrawingContext dc)
            {
                _dial = dial;
                _dc = dc;
                _typeface = new Typeface(_dial.FontFamily, _dial.FontStyle, _dial.FontWeight, _dial.FontStretch);
            }

            //-----------------------------------------------------------------
            public void Render()
            {
                double c;
                double dx;
                double y0 = _dial.ActualHeight - 1;
                double y1;
                double a = 13;
                double e = _dial.ActualWidth - 13;

                Pen pen = new Pen(_dial.Foreground, _dial.StrokeThickness);
                Pen smallPen = new Pen(_dial.Foreground, 1);

                // horizontal line
                _dc.DrawLine(pen, new Point(12, y0), new Point(_dial.ActualWidth - 12, y0));

                // small ticks
                if (_dial.SmallTickFrequency != 0)
                {
                    c = _dial.SmallTickFrequency / (_dial.Maximum - _dial.Minimum);
                    dx = (e - a) * c;
                    y1 = y0 - _dial.SmallTickLength;
                    for (double x = a + dx; x < e; x += dx)
                    {
                        _dc.DrawLine(smallPen, new Point(x, y0), new Point(x, y1));
                    }
                }

                // ticks
                double tf = _dial.TickFrequency / _dial.Scale;
                double v = _dial.Minimum / _dial.Scale;
                int ntick = 0;
                c = _dial.TickFrequency / (_dial.Maximum - _dial.Minimum);
                dx = (e - a) * c;
                if (dx <= 0)
                    return;
                double ee = e + dx * 0.5;
                y1 = y0 - _dial.TickLength;
                for (double x = a; x < ee; x += dx)
                {
                    _dc.DrawLine(pen, new Point(x, y0), new Point(x, y1));

                    if (_dial.LabelingFrequency > 0 && (ntick % _dial.LabelingFrequency) == 0)
                    {
                        FormattedText txt;
                        if (v == 0 || tf >= 1)
                        {
                            txt = new FormattedText(v.ToString(), CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                _typeface, _dial.FontSize, _dial.Foreground, VisualTreeHelper.GetDpi(_dial).PixelsPerDip);
                        }
                        else
                        {
                            txt = new FormattedText(v.ToString("N1"), CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                _typeface, _dial.FontSize, _dial.Foreground, VisualTreeHelper.GetDpi(_dial).PixelsPerDip);
                        }
                        _dc.DrawText(txt, new Point(x - txt.Width * 0.5, _dial.InscriptionOffset));
                    }
                    v += tf;
                    ntick++;
                }

                // start / end (0, max position)
                y1 = y0 - _dial.TickLength - 2;
                _dc.DrawLine(pen, new Point(a, y0), new Point(a, y1));
                _dc.DrawLine(pen, new Point(e, y0), new Point(e, y1));
            }
        }

        //---------------------------------------------------------------------
        protected override void OnRender(DrawingContext dc)
        {
            Renderer renderer = new Renderer(this, dc);
            renderer.Render();
        }
    }
}
