using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.Converter
{
    //=========================================================================
    /// <summary>
    /// 8.0.4 (Design A): Kreisbogen als Geometrie.
    /// values: [0] Startwinkel, [1] Endwinkel (Grad, 0 = oben, im Uhrzeigersinn),
    ///         optional [2] Minimum, [3] Maximum, [4] Skalen-Startwinkel, [5] Skalen-Endwinkel:
    ///         dann beginnt der Bogen beim Wert 0, falls 0 im Skalenbereich liegt (z.B. Beschleunigung).
    /// parameter: "cx,cy,r" (Mittelpunkt und Radius).
    /// </summary>
    public class DesignArcConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 2 || !(values[0] is double a0) || !(values[1] is double a1))
            {
                return Geometry.Empty;
            }

            if (values.Length >= 6 && values[2] is double min && values[3] is double max
                && values[4] is double s0 && values[5] is double s1 && min < 0 && max > 0 && max > min)
            {
                a0 = s0 + (s1 - s0) * (0 - min) / (max - min);
            }

            string[] p = (parameter as string ?? "100,100,80").Split(',');
            double cx = double.Parse(p[0], CultureInfo.InvariantCulture);
            double cy = double.Parse(p[1], CultureInfo.InvariantCulture);
            double r = double.Parse(p[2], CultureInfo.InvariantCulture);

            if (a1 < a0)
            {
                (a0, a1) = (a1, a0);
            }
            double sweep = a1 - a0;
            if (sweep < 0.2 || double.IsNaN(sweep))
            {
                return Geometry.Empty;
            }
            if (sweep >= 360)
            {
                return new EllipseGeometry(new Point(cx, cy), r, r);
            }

            PathFigure fig = new() { StartPoint = Polar(cx, cy, r, a0), IsClosed = false, IsFilled = false };
            fig.Segments.Add(new ArcSegment(Polar(cx, cy, r, a1), new Size(r, r), 0, sweep > 180, SweepDirection.Clockwise, true));
            PathGeometry g = new();
            g.Figures.Add(fig);
            g.Freeze();
            return g;
        }

        private static Point Polar(double cx, double cy, double r, double deg)
        {
            double a = (deg - 90) * Math.PI / 180.0;
            return new Point(cx + r * Math.Cos(a), cy + r * Math.Sin(a));
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //=========================================================================
    /// <summary>
    /// 8.0.4 (Design A): Akzentfarbe des Wertebogens aus dem Farbschema des Instruments.
    /// values: [0] Theme, [1] DefaultTheme (GaugeThemeManager)
    /// </summary>
    public class DesignAccentConverter : IMultiValueConverter
    {
        private static SolidColorBrush B(string c)
        {
            SolidColorBrush b = new((Color)ColorConverter.ConvertFromString(c));
            b.Freeze();
            return b;
        }

        private static readonly Brush _white = B("#FFE9EDF2");
        private static readonly Brush _orange = B("#FFF5A623");
        private static readonly Brush _green = B("#FF46C46A");
        private static readonly Brush _blue = B("#FF3FA7FF");
        private static readonly Brush _yellow = B("#FFFFD43B");
        private static readonly Brush _violet = B("#FFB67CFF");
        private static readonly Brush _red = B("#FFFF7A45");
        private static readonly Brush _teal = B("#FF2EC4B6");
        private static readonly Brush _lime = B("#FFA3E635");
        private static readonly Brush _cyan = B("#FF4FD1FF");

        public static Brush AccentFor(GaugeTheme theme)
        {
            return theme switch
            {
                GaugeTheme.Tachometer => _orange,
                GaugeTheme.Steuerwagen => _orange,
                GaugeTheme.Manometer => _green,
                GaugeTheme.Dynamometer => _blue,
                GaugeTheme.Amperemeter => _yellow,
                GaugeTheme.Voltmeter => _violet,
                GaugeTheme.Gyrometer => _red,
                GaugeTheme.Torquemeter => _teal,
                GaugeTheme.Accelerometer => _lime,
                GaugeTheme.Flowmeter => _cyan,
                _ => _white
            };
        }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            GaugeTheme t = GaugeTheme.Unset;
            if (values is not null && values.Length > 0 && values[0] is GaugeTheme t0)
            {
                t = t0;
            }
            if (t == GaugeTheme.Unset && values is not null && values.Length > 1 && values[1] is GaugeTheme t1)
            {
                t = t1;
            }
            Brush accent = AccentFor(t);
            // 8.0.7: Instrumente ohne eigene Akzentfarbe nehmen die Zeigerfarbe der Palette (values[2] = Element)
            if (ReferenceEquals(accent, _white) && values is not null && values.Length > 2 && values[2] is FrameworkElement fe
                && fe.TryFindResource(DesignManager.PaletteKey("Needle")) is Brush needle)
            {
                return needle;
            }
            return accent;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //=========================================================================
    /// <summary>
    /// 8.0.4 (Design A): Zahlenwert fuer die Digitalanzeige in der Mitte.
    /// values: [0] Wert, [1] Anzahl Nachkommastellen
    /// </summary>
    public class DesignValueTextConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 1 || !(values[0] is double v) || double.IsNaN(v))
            {
                return "";
            }
            int dec = 0;
            if (values.Length > 1)
            {
                try
                {
                    dec = System.Convert.ToInt32(values[1], CultureInfo.InvariantCulture);
                }
                catch
                {
                    dec = 0;
                }
            }
            dec = Math.Max(0, Math.Min(3, dec));
            return v.ToString("F" + dec, CultureInfo.CurrentCulture);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //=========================================================================
    /// <summary>
    /// 8.0.4 (Design A): Instrumentenname kompakt (Leerzeichenfolgen zusammenfassen).
    /// Der Urheberhinweis des Tachometers (enthaelt "©") passt nicht ins Zifferblatt und wird hier nicht angezeigt.
    /// </summary>
    public class DesignNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string s = value as string;
            if (string.IsNullOrWhiteSpace(s) || s.Contains("\u00A9"))
            {
                return "";
            }
            return System.Text.RegularExpressions.Regex.Replace(s.Trim(), @"\s+", " ");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //=========================================================================
    /// <summary>8.0.5 (Design A): Wert plus Parameter, mindestens 0 (z.B. Breite des Wertebalkens aus der Zeigerposition).</summary>
    public class DesignOffsetConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double v = value is double d && !double.IsNaN(d) ? d : 0;
            double p = parameter is string s ? double.Parse(s, CultureInfo.InvariantCulture) : 0;
            return Math.Max(0, v + p);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //=========================================================================
    /// <summary>8.0.5 (Design A): values[0] - values[1] - Parameter, mindestens 0 (z.B. Hoehe des Wertebalkens bei senkrechten Anzeigen).</summary>
    public class DesignSubtractConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            double a = values is not null && values.Length > 0 && values[0] is double d0 && !double.IsNaN(d0) ? d0 : 0;
            double b = values is not null && values.Length > 1 && values[1] is double d1 && !double.IsNaN(d1) ? d1 : 0;
            double p = parameter is string s ? double.Parse(s, CultureInfo.InvariantCulture) : 0;
            return Math.Max(0, a - b - p);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //=========================================================================
    /// <summary>8.0.5 (Design A): Farbe einer Meldeleuchte (ControlLampColor) als Pinsel, ausgeschaltet gedaempft.</summary>
    public class DesignLampColorConverter : IValueConverter
    {
        private static SolidColorBrush B(string c)
        {
            SolidColorBrush b = new((Color)ColorConverter.ConvertFromString(c));
            b.Freeze();
            return b;
        }

        // Reihenfolge wie ControlLampColor: Red, Yellow, Green, Blue, White
        private static readonly Brush[] _brushes = { B("#FFE5484D"), B("#FFF5C400"), B("#FF46C46A"), B("#FF5B9BFF"), B("#FFF2F4F7") };
        private static readonly Brush _off = B("#FF3A3F47");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Enum e)
            {
                int i = System.Convert.ToInt32(e, CultureInfo.InvariantCulture);
                if (i >= 0 && i < _brushes.Length)
                {
                    return _brushes[i];
                }
            }
            return _off;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }
}
