using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Gauges
{
    public class VerticalDial : Dial
    {
        //---------------------------------------------------------------------
        private class Renderer
        {
            private readonly VerticalDial _dial;
            private readonly DrawingContext _dc;
            private readonly Typeface _typeface;

            //-----------------------------------------------------------------
            public Renderer(VerticalDial dial, DrawingContext dc)
            {
                _dial = dial;
                _dc = dc;
                _typeface = new Typeface(_dial.FontFamily, _dial.FontStyle, _dial.FontWeight, _dial.FontStretch);
            }

            //-----------------------------------------------------------------
            public void Render()
            {
                double c;
                double dy;
                double x0 = _dial.ActualWidth - 1;
                double x1;
                double a = 13;
                double e = _dial.ActualHeight - 13;

                Pen pen = new Pen(_dial.Foreground, _dial.StrokeThickness);
                Pen smallPen = new Pen(_dial.Foreground, 1);

                // vertical line
                _dc.DrawLine(pen, new Point(x0, 12), new Point(x0, _dial.ActualHeight - 12));

                // small ticks
                if (_dial.SmallTickFrequency != 0)
                {
                    c = _dial.SmallTickFrequency / (_dial.Maximum - _dial.Minimum);
                    dy = (e - a) * c;
                    x1 = x0 - _dial.SmallTickLength;
                    for (double y = a + dy; y < e; y += dy)
                    {
                        _dc.DrawLine(smallPen, new Point(x0, y), new Point(x1, y));
                    }
                }

                // ticks & labels

                // right aligned labels
                FormattedText txt = new FormattedText("888", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    _typeface, _dial.FontSize, _dial.Foreground, VisualTreeHelper.GetDpi(_dial).PixelsPerDip);
                double tWidth = txt.Width;

                double tf = _dial.TickFrequency / _dial.Scale;
                double v = _dial.Maximum / _dial.Scale;
                int ntick = 0;
                c = _dial.TickFrequency / (_dial.Maximum - _dial.Minimum);
                dy = (e - a) * c;
                if (dy <= 0)
                    return;
                double ee = e + dy * 0.5;
                x1 = x0 - _dial.TickLength;
                for (double y = a; y < ee; y += dy)
                {
                    _dc.DrawLine(pen, new Point(x0, y), new Point(x1, y));

                    if (_dial.LabelingFrequency > 0 && (ntick % _dial.LabelingFrequency) == 0)
                    {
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
                        _dc.DrawText(txt, new Point(_dial.InscriptionOffset + tWidth - txt.Width, y - txt.Height * 0.5));
                    }
                    v -= tf;
                    ntick++;
                }

                // start / end (0, max position)
                x1 = x0 - _dial.TickLength - 2;
                _dc.DrawLine(pen, new Point(x0, a), new Point(x1, a));
                _dc.DrawLine(pen, new Point(x0, e), new Point(x1, e));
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
