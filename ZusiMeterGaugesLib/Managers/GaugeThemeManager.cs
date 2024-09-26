using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ZusiMeterGaugesLib.Common;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Managers
{
    public class GaugeThemeManager : DependencyObject
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(GaugeThemeManager));

        private static readonly string[] _themeKeys =
        {
            "WhiteOnBlack",
            "BlackOnWhite",
            "Digital",
            "Steuerwagen",
            "Tachometer",
            "Manometer",
            "Dynamometer",
            "Amperemeter",
            "Voltmeter",
            "Gyrometer",
            "Torquemeter",
            "Accelerometer",
            "Flowmeter"
        };

        private static readonly string[] _subThemeKeys =
        {
            "Background",
            "Foreground"
        };

        private static readonly string _keyBase = "GaugeTheme.";

        private static readonly Dictionary<string, Brush> _brushes = new();

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DefaultThemeProperty = DependencyProperty.RegisterAttached(
            "DefaultTheme",
            typeof(GaugeTheme),
            typeof(GaugeThemeManager),
            new PropertyMetadata(GaugeTheme.Unset, OnDefaultThemeChanged));
        public static GaugeTheme GetDefaultTheme(DependencyObject d)
        {
            return (GaugeTheme)d.GetValue(DefaultThemeProperty);
        }
        public static void SetDefaultTheme(DependencyObject d, GaugeTheme value)
        {
            d.SetValue(DefaultThemeProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ThemeProperty = DependencyProperty.RegisterAttached(
            "Theme",
            typeof(GaugeTheme),
            typeof(GaugeThemeManager),
            new PropertyMetadata(GaugeTheme.Unset, OnThemeChanged));
        public static GaugeTheme GetTheme(DependencyObject d)
        {
            return (GaugeTheme)d.GetValue(ThemeProperty);
        }
        public static void SetTheme(DependencyObject d, GaugeTheme value)
        {
            d.SetValue(ThemeProperty, value);
        }

        //---------------------------------------------------------------------
        static GaugeThemeManager()
        {
            Type gaugeThemeColorsType = typeof(GaugeThemeColors);

            foreach (string tk in _themeKeys)
            {
                foreach (string stk in _subThemeKeys)
                {
                    string res = string.Format("{0}{1}.{2}", _keyBase, tk, stk);
                    string propName = $"{tk}{stk}BrushKey";
                    try
                    {
                        PropertyInfo pi = gaugeThemeColorsType.GetProperty(propName, BindingFlags.Public | BindingFlags.Static);
                        if (pi is null)
                        {
                            throw new Exception($"GaugeThemeColors doesn't have this resource key: {propName}.");
                        }

                        _brushes[res] = Application.Current.FindResource(pi.GetValue(null)) as Brush;
                    }
                    catch (Exception ex)
                    {
                        _log.Fatal(ex.ToString());
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        public static void ApplyTheme_(Control control, GaugeTheme theme)
        {
            if (control is not null)
            {
                control.Background = GetBackground(theme);
                control.Foreground = GetForeground(theme);
            }
        }

        //---------------------------------------------------------------------
        public static Brush GetBackground(GaugeTheme theme)
        {
            return _brushes[$"{_keyBase}{theme}.Background"];
        }

        //---------------------------------------------------------------------
        public static Brush GetForeground(GaugeTheme theme)
        {
            return _brushes[$"{_keyBase}{theme}.Foreground"];
        }

        //---------------------------------------------------------------------
        private static void OnDefaultThemeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (GetTheme(d) == (GaugeTheme)e.OldValue)
            {
                ApplyTheme_(d as Control, (GaugeTheme)e.NewValue);
            }
        }

        //---------------------------------------------------------------------
        private static void OnThemeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ApplyTheme_(d as Control, (GaugeTheme)e.NewValue);
        }
    }
}
