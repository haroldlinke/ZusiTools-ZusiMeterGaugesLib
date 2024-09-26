using Sovoma;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public abstract class AnalogTemplateBase : GaugeTemplateBase
    {
        private static readonly string[] _propertyNames =
        {
            "HasOverflowLED",
            "LabelingFrequency",
            "Maximum",
            "Minimum",
            "SmallTickFrequency",
            "TickFrequency",
            "DialScale",
            "NeedleColor"
        };

        private readonly Brush _background;
        private readonly GaugeTheme _defaultTheme;
        private readonly double _dialScale;
        private readonly Brush _foreground;
        private readonly bool? _hasOverflowLED;
        private readonly IndicatorType _indicator;
        private readonly uint _labelingFrequency;
        private readonly double _maximum;
        private readonly double _minimum;
        private readonly Brush _needleColor;
        private readonly double _smallTickFrequency;
        private readonly GaugeTheme _theme;
        private readonly double _tickFrequency;

        //---------------------------------------------------------------------
        public AnalogTemplateBase(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            _hasOverflowLED = x.GetAttrValue("HasOverflowLED", (bool?)null);
            _indicator = x.GetAttrEnum<IndicatorType>("Indicator", IndicatorType.Off);
            _labelingFrequency = x.GetAttrValue("LabelingFrequency", 0u);
            _maximum = x.GetAttrValue("Maximum", double.NaN);
            _minimum = x.GetAttrValue("Minimum", double.NaN);
            _smallTickFrequency = x.GetAttrValue("SmallTickFrequency", double.NaN);
            _tickFrequency = x.GetAttrValue("TickFrequency", double.NaN);

            _defaultTheme = x.GetAttrEnum<GaugeTheme>("DefaultTheme", GaugeTheme.Unset);
            _theme = x.GetAttrEnum<GaugeTheme>("Theme", GaugeTheme.Unset);

            _dialScale = x.GetAttrValue("DialScale", double.NaN);

            BrushConverter bc = new();
            string s = x.GetAttrValue("Background", "");
            _background = string.IsNullOrEmpty(s) ? null : bc.ConvertFromString(s) as Brush;
            s = x.GetAttrValue("Foreground", "");
            _foreground = string.IsNullOrEmpty(s) ? null : bc.ConvertFromString(s) as Brush;
            s = x.GetAttrValue("NeedleColor", "");
            _needleColor = string.IsNullOrEmpty(s) ? null : bc.ConvertFromString(s) as Brush;
        }

        //---------------------------------------------------------------------
        public override void ApplyTemplate(object obj)
        {
            base.ApplyTemplate(obj);

            obj.SetPropertyValueIf("HasOverflowLED", _hasOverflowLED, _hasOverflowLED is not null);
            obj.SetPropertyValueIf("LabelingFrequency", _labelingFrequency, _labelingFrequency > 0u);
            obj.SetPropertyValueIf("Maximum", _maximum, !double.IsNaN(_maximum));
            obj.SetPropertyValueIf("Minimum", _minimum, !double.IsNaN(_minimum));
            obj.SetPropertyValueIf("SmallTickFrequency", _smallTickFrequency, !double.IsNaN(_smallTickFrequency));
            obj.SetPropertyValueIf("TickFrequency", _tickFrequency, !double.IsNaN(_tickFrequency));
            obj.SetPropertyValueIf("DialScale", _dialScale, !double.IsNaN(_dialScale));
            obj.SetPropertyValueIf("NeedleColor", _needleColor, _needleColor is not null);

            if (obj is Gauge g)
            {
                if (_defaultTheme != GaugeTheme.Unset)
                {
                    GaugeThemeManager.SetDefaultTheme(g, _theme);
                }
                if (_theme != GaugeTheme.Unset)
                {
                    GaugeThemeManager.SetTheme(g, _theme);
                }

                g.SetPropertyValueIf("Background", _background, _background is not null);
                g.SetPropertyValueIf("Foreground", _foreground, _foreground is not null);
            }
            if (obj is LinearGaugeBase || !(obj is Gauge))
            {
                obj.SetPropertyValueIf("Indicator", _indicator, _indicator != IndicatorType.Off);
            }
        }

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGauge g)
        {
            base.WriteAttributes(writer, g);
            WriteAttributes(writer, g, _propertyNames);

            // special handling for Background/Foreground
            FieldInfo fi = typeof(GaugeThemeManager).GetMember("ThemeProperty")[0] as FieldInfo;
            DependencyProperty dp = fi.GetValue((DependencyObject)g) as DependencyProperty;
            GaugeTheme theme = (GaugeTheme)((DependencyObject)g).GetValue(dp);
            if (theme == GaugeTheme.Unset)
            {
                fi = typeof(GaugeThemeManager).GetMember("DefaultThemeProperty")[0] as FieldInfo;
                dp = fi.GetValue((DependencyObject)g) as DependencyProperty;
                theme = (GaugeTheme)((DependencyObject)g).GetValue(dp);
            }

            Brush bkgnd = g.GetPropertyValue<Brush>("Background");
            Brush fgnd = g.GetPropertyValue<Brush>("Foreground");

            if (theme == GaugeTheme.Unset)
            {
                writer.WriteAttribute("Background", bkgnd);
                writer.WriteAttribute("Foreground", fgnd);
            }
            else
            {
                bool dirty;
                Brush tbkgnd = GaugeThemeManager.GetBackground(theme);
                if (bkgnd is not null)
                {
                    dirty = !bkgnd.Equals(tbkgnd);
                }
                else
                {
                    dirty = bkgnd != tbkgnd;
                }
                writer.WriteAttributeIf(dirty, "Background", bkgnd);

                Brush tfgnd = GaugeThemeManager.GetForeground(theme);
                if (fgnd is not null)
                {
                    dirty = !fgnd.Equals(tfgnd);
                }
                else
                {
                    dirty = fgnd != tfgnd;
                }
                writer.WriteAttributeIf(dirty, "Foreground", fgnd);
            }
        }
    }
}
