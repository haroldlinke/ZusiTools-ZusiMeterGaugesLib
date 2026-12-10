using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ZusiMeterGaugesLib.Components;
using ZusiMeterGaugesLib.Common;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.Managers
{
    //=========================================================================
    /// <summary>
    /// 8.0.4: Design der Instrumente (Standard, A; B und C folgen).
    /// Die angehaengte Eigenschaft "Design" wird an den Layout-Container gesetzt und vererbt sich
    /// an alle Instrumente darin. Instrumente, fuer die es eine Vorlage im gewaehlten Design gibt,
    /// tauschen dann ihre Vorlage aus.
    ///
    /// 8.0.6: Baugruppen behalten ihre Vorlage, Rahmen/Farben/Schrift kommen vom Design (ApplyComponentLook).
    /// 8.0.5: allgemeiner Vorlagentausch fuer alle Steuerelemente. Der Name der Vorlage ergibt sich aus
    /// dem verwendeten Stil: impliziter Stil = Typname (z.B. "ControlLamp"), benannter Stil aus Styles =
    /// Name des Schluessels ohne "StyleKey" (z.B. "ControlLampRound", "DigitalGauge").
    /// Schluessel der Vorlage: ComponentResourceKey(DesignManager, "&lt;Name&gt;&lt;Design&gt;Template").
    /// </summary>
    public static class DesignManager
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty DesignProperty = DependencyProperty.RegisterAttached(
            "Design",
            typeof(GaugeDesign),
            typeof(DesignManager),
            new FrameworkPropertyMetadata(GaugeDesign.Standard, FrameworkPropertyMetadataOptions.Inherits, OnDesignChanged));
        public static GaugeDesign GetDesign(DependencyObject d) => (GaugeDesign)d.GetValue(DesignProperty);
        public static void SetDesign(DependencyObject d, GaugeDesign value) => d.SetValue(DesignProperty, value);

        //---------------------------------------------------------------------
        // merkt sich, dass der Vorlagentausch die Vorlage gesetzt hat (fuer die Rueckkehr zu Standard)
        private static readonly DependencyProperty DesignTemplateActiveProperty = DependencyProperty.RegisterAttached(
            "DesignTemplateActive",
            typeof(bool),
            typeof(DesignManager),
            new PropertyMetadata(false));

        //---------------------------------------------------------------------
        /// <summary>Ressourcenschluessel der Vorlage mit dem angegebenen Namen im angegebenen Design.</summary>
        public static ComponentResourceKey TemplateKey(string name, GaugeDesign design) => new(typeof(DesignManager), $"{name}{design}Template");

        /// <summary>Ressourcenschluessel der Vorlage fuer Rundinstrumente im angegebenen Design.</summary>
        public static ComponentResourceKey RoundGaugeTemplateKey(GaugeDesign design) => TemplateKey("RoundGauge", design);

        public static ComponentResourceKey RoundGaugeATemplateKey => RoundGaugeTemplateKey(GaugeDesign.A);

        //---------------------------------------------------------------------
        // Rundinstrumente mit der gemeinsamen Rundinstrument-Vorlage
        private static readonly HashSet<string> _roundGauges = new()
        {
            nameof(Gauge),
            nameof(TachometerGauge),
            nameof(ManometerGauge),
            nameof(DynamometerGauge),
            nameof(AmperemeterGauge),
            nameof(VoltmeterGauge),
            nameof(GyrometerGauge),
            nameof(TorquemeterGauge),
            nameof(AccelerometerGauge),
            nameof(FlowmeterGaugeA),
            nameof(FlowmeterGaugeB),
            nameof(FahrstufenGauge),
        };

        // Typen/Stile, die die Vorlage eines anderen verwenden
        private static readonly Dictionary<string, string> _aliases = new()
        {
            { "HorizontalFahrstufenGauge", "HorizontalGauge" },
            { "PlusMinusKnob", "Knob" },
        };

        private static readonly Dictionary<Style, string> _styleNames = new();
        private static readonly HashSet<string> _missing = new();

        //---------------------------------------------------------------------
        /// <summary>Wert des XML-Attributs "design" lesen (fehlt/unbekannt = Standard).</summary>
        public static GaugeDesign Parse(string value)
        {
            if (!string.IsNullOrEmpty(value) && Enum.TryParse(value, true, out GaugeDesign d))
            {
                return d;
            }
            return GaugeDesign.Standard;
        }

        //---------------------------------------------------------------------
        /// <summary>
        /// Name der Vorlage fuer das Steuerelement (siehe Klassenbeschreibung) oder null,
        /// wenn es einen unbekannten Stil verwendet (dann bleibt es beim Standard-Aussehen).
        /// </summary>
        public static string TemplateName(Control c)
        {
            string name = StyleName(c);
            if (name is null)
            {
                return null;
            }
            if (_roundGauges.Contains(name))
            {
                return "RoundGauge";
            }
            return _aliases.TryGetValue(name, out string alias) ? alias : name;
        }

        //---------------------------------------------------------------------
        private static string StyleName(Control c)
        {
            Style s = c.Style;
            string typeName = c.GetType().Name;
            if (s is null)
            {
                return typeName;
            }
            if (_styleNames.TryGetValue(s, out string cached))
            {
                return cached;
            }

            string name = null;
            if (ReferenceEquals(c.TryFindResource(c.GetType()), s))
            {
                name = typeName;
            }
            else
            {
                foreach (PropertyInfo pi in typeof(Styles).GetProperties(BindingFlags.Public | BindingFlags.Static))
                {
                    if (pi.PropertyType == typeof(ComponentResourceKey) && pi.Name.EndsWith("StyleKey")
                        && ReferenceEquals(c.TryFindResource(pi.GetValue(null)), s))
                    {
                        name = pi.Name.Substring(0, pi.Name.Length - "StyleKey".Length);
                        break;
                    }
                }
            }
            _styleNames[s] = name;
            return name;
        }

        //---------------------------------------------------------------------
        /// <summary>Vorlage fuer das Steuerelement im angegebenen Design oder null.</summary>
        public static ControlTemplate FindTemplate(Control c, GaugeDesign design)
        {
            if (design == GaugeDesign.Standard)
            {
                return null;
            }
            string name = TemplateName(c);
            if (name is null)
            {
                return null;
            }
            // Designs ohne eigene Vorlage fallen auf A zurueck
            foreach (GaugeDesign d in design == GaugeDesign.A ? new[] { design } : new[] { design, GaugeDesign.A })
            {
                string id = name + d;
                if (_missing.Contains(id))
                {
                    continue;
                }
                if (c.TryFindResource(TemplateKey(name, d)) is ControlTemplate ct)
                {
                    return ct;
                }
                _missing.Add(id);
            }
            return null;
        }

        //---------------------------------------------------------------------
        private static void OnDesignChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Instrumente (Gauge) tauschen ihre Vorlage selbst (Rundinstrument-Sonderfaelle)
            if (d is Control c && d is not Gauge)
            {
                Apply(c);
                if (!c.IsLoaded)
                {
                    // der Stil kann erst beim Laden feststehen (DynamicResource)
                    RoutedEventHandler h = null;
                    h = (s, a) =>
                    {
                        c.Loaded -= h;
                        Apply(c);
                    };
                    c.Loaded += h;
                }
            }
        }

        //---------------------------------------------------------------------
        /// <summary>Vorlage eines Steuerelements passend zum geerbten Design setzen bzw. zuruecksetzen.</summary>
        public static void Apply(Control c)
        {
            // 8.0.6: Baugruppen (PZB, LZB, ETCS, Tueren, Sifa, ...) behalten ihre Vorlage und bekommen Rahmen, Farben und Schrift des Designs
            if (c is ComponentControl)
            {
                ApplyComponentLook(c, GetDesign(c));
                return;
            }

            ControlTemplate ct = FindTemplate(c, GetDesign(c));
            if (ct is not null)
            {
                if (!ReferenceEquals(c.Template, ct))
                {
                    c.SetValue(DesignTemplateActiveProperty, true);
                    c.Template = ct;
                }
            }
            else if ((bool)c.GetValue(DesignTemplateActiveProperty))
            {
                c.SetValue(DesignTemplateActiveProperty, false);
                c.ClearValue(Control.TemplateProperty);
            }
        }

        //---------------------------------------------------------------------
        // 8.0.6: Aussehen der Baugruppen im Design A
        private sealed class SavedLook
        {
            public readonly Dictionary<DependencyProperty, object> Values = new();
            public ResourceDictionary Resources;
        }

        private static readonly DependencyProperty SavedLookProperty = DependencyProperty.RegisterAttached(
            "SavedLook",
            typeof(SavedLook),
            typeof(DesignManager),
            new PropertyMetadata(null));

        private static SolidColorBrush Frozen(uint argb)
        {
            SolidColorBrush b = new(Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb));
            b.Freeze();
            return b;
        }

        private static readonly Brush _compBackground = Frozen(0xFF111317);
        private static readonly Brush _compBorder = Frozen(0xFF2A2E35);
        private static readonly Brush _compText = Frozen(0xFFE9EDF2);
        private static readonly FontFamily _compFont = new("Segoe UI");

        private static ResourceDictionary _componentResourcesA;

        // Farben, die die Baugruppen-Vorlagen ueber DynamicResource beziehen, fuer Design A ersetzt
        private static ResourceDictionary ComponentResourcesA()
        {
            if (_componentResourcesA is null)
            {
                ResourceDictionary rd = new();
                rd[GaugeColors.DigitalDisplay_BackgroundBrushKey] = Frozen(0xFF1B1E24);     // Kopfzeile/Felder
                rd[GaugeColors.DigitalDisplay_BorderBrushKey] = Frozen(0xFF15181D);         // Hintergrund PZB/LZB
                rd[GaugeColors.DigitalDisplay_ForegroundNightBrushKey] = Frozen(0xFFE9EDF2); // Schrift, Skalen
                rd[GaugeColors.MiddleBorderBrushKey] = Frozen(0xFF2A2E35);
                rd[GaugeColors.MiddleBorderOnBrushKey] = Frozen(0xFF5B9BFF);
                rd[GaugeColors.InnerBorderBrushKey] = Brushes.Transparent;
                rd[GaugeColors.ControlLamp_BkgndOffBrushKey] = Frozen(0xFF1B1E24);
                rd[GaugeColors.DesignFrameBrushKey] = Frozen(0xFF2A2E35);
                rd[GaugeColors.DesignSymbolBrushKey] = Frozen(0xFF9AA3AF);
                rd[GaugeColors.DesignPanelBrushKey] = Frozen(0xFF1B1E24);
                rd[GaugeColors.DesignPanelTextBrushKey] = Frozen(0xFFE9EDF2);
                _componentResourcesA = rd;
            }
            return _componentResourcesA;
        }

        private static void ApplyComponentLook(Control c, GaugeDesign design)
        {
            SavedLook saved = (SavedLook)c.GetValue(SavedLookProperty);
            // nur das grafische Aussehen (impliziter Stil), nicht die Text-Stile
            bool active = design != GaugeDesign.Standard && TemplateName(c) == c.GetType().Name;
            if (active && saved is null)
            {
                saved = new SavedLook();
                void Set(DependencyProperty dp, object value)
                {
                    saved.Values[dp] = c.ReadLocalValue(dp);
                    c.SetValue(dp, value);
                }
                Set(Control.BackgroundProperty, _compBackground);
                Set(Control.BorderBrushProperty, _compBorder);
                Set(Control.BorderThicknessProperty, new Thickness(1.5));
                Set(Control.ForegroundProperty, _compText);
                Set(Control.FontFamilyProperty, _compFont);
                saved.Resources = ComponentResourcesA();
                c.Resources.MergedDictionaries.Add(saved.Resources);
                c.SetValue(SavedLookProperty, saved);
            }
            else if (!active && saved is not null)
            {
                foreach (KeyValuePair<DependencyProperty, object> kv in saved.Values)
                {
                    if (kv.Value == DependencyProperty.UnsetValue)
                    {
                        c.ClearValue(kv.Key);
                    }
                    else
                    {
                        c.SetValue(kv.Key, kv.Value);
                    }
                }
                c.Resources.MergedDictionaries.Remove(saved.Resources);
                c.ClearValue(SavedLookProperty);
            }
        }
    }
}
