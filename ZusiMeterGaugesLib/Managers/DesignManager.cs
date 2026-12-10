using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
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
    /// 8.0.7: Designs B "Glas" und C "Hell" als Farbpaletten auf den Vorlagen von A (PaletteKey, ApplyPalette).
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
            // 8.0.7: B und C verwenden die Vorlagen von A mit eigener Farbpalette (siehe ApplyPalette)
            foreach (GaugeDesign d in new[] { GaugeDesign.A })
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
            GaugeDesign design = GetDesign(c);

            // 8.0.6: Baugruppen (PZB, LZB, ETCS, Tueren, Sifa, ...) behalten ihre Vorlage und bekommen Rahmen, Farben und Schrift des Designs
            if (c is ComponentControl)
            {
                ApplyComponentLook(c, design);
                return;
            }

            ControlTemplate ct = FindTemplate(c, design);
            if (ct is not null)
            {
                bool paletteChanged = ApplyPalette(c, design);
                if (paletteChanged || !ReferenceEquals(c.Template, ct))
                {
                    c.SetValue(DesignTemplateActiveProperty, true);
                    if (paletteChanged && ReferenceEquals(c.Template, ct))
                    {
                        c.Template = null; // neu aufbauen, damit farbabhaengige Konverter die neue Palette sehen
                    }
                    c.Template = ct;
                }
            }
            else
            {
                ApplyPalette(c, GaugeDesign.Standard);
                if ((bool)c.GetValue(DesignTemplateActiveProperty))
                {
                    c.SetValue(DesignTemplateActiveProperty, false);
                    c.ClearValue(Control.TemplateProperty);
                }
            }
        }

        //---------------------------------------------------------------------
        // 8.0.7: Farbpaletten. Die Design-Vorlagen beziehen ihre Farben ueber DynamicResource PaletteKey(name);
        // die Werte fuer A stehen in Generic.DesignA.xaml, B und C werden pro Steuerelement eingeblendet.
        public static ComponentResourceKey PaletteKey(string name) => new(typeof(DesignManager), "Pal" + name);

        private static readonly string[] _paletteNames =
            { "Face", "Rim", "Text", "Needle", "TextDim", "DialText", "Track", "Tick", "Off", "Line", "Line2", "Display", "Knob", "Handle", "Panel", "Symbol", "Lit", "LitText", "Yellow", "LampEdge" };

        private static uint[] PaletteValues(GaugeDesign d) => d switch
        {
            //                 Face        Rim         Text        Needle      TextDim     DialText    Track       Tick        Off         Line        Line2       Display     Knob        Handle      Panel       Symbol      Lit         LitText     Yellow      LampEdge
            GaugeDesign.B => new[] { 0xEB0B1220, 0xFF1E2A3A, 0xFFF2F6FA, 0xFF4FD1FF, 0xFF7F93A8, 0xFFB8C7D6, 0xFF16202D, 0xFF4A5B6E, 0xFF121A26, 0xFF2A3A4E, 0xFF3E5268, 0xFF060A12, 0xFF141D2A, 0xFF4FD1FF, 0xFF0E1624, 0xFF7F93A8, 0xFFF2F4F7, 0xFF111317, 0xFFF5C400, 0x00000000 },
            GaugeDesign.C => new[] { 0xFFF4F5F7, 0xFFC2C8D0, 0xFF1B1F24, 0xFFD7262E, 0xFF5F6873, 0xFF2B3037, 0xFFDDE1E6, 0xFF9AA3AF, 0xFFE6E9ED, 0xFFC2C8D0, 0xFF9AA3AF, 0xFFFFFFFF, 0xFFE6E9ED, 0xFF6B7480, 0xFFECEEF1, 0xFF5F6873, 0xFF2B3037, 0xFFF4F5F7, 0xFFC9A000, 0xFFB4BBC4 },
            _ =>              new[] { 0xFF111317, 0xFF2A2E35, 0xFFE9EDF2, 0xFFE9EDF2, 0xFF8F98A5, 0xFFC9CED6, 0xFF2B3037, 0xFF7D8591, 0xFF1B1E24, 0xFF3A3F47, 0xFF5A616B, 0xFF0B0D10, 0xFF23272E, 0xFFC9CED6, 0xFF15181D, 0xFF9AA3AF, 0xFFF2F4F7, 0xFF111317, 0xFFF5C400, 0x00000000 },
        };

        private static readonly Dictionary<GaugeDesign, ResourceDictionary> _palettes = new();

        private static Brush PaletteBrush(GaugeDesign d, string name) => Frozen(PaletteValues(d)[Array.IndexOf(_paletteNames, name)]);

        /// <summary>Palette des Designs B oder C (A und Standard: null, A steht in Generic.DesignA.xaml).</summary>
        private static ResourceDictionary Palette(GaugeDesign d)
        {
            if (d != GaugeDesign.B && d != GaugeDesign.C)
            {
                return null;
            }
            if (!_palettes.TryGetValue(d, out ResourceDictionary rd))
            {
                rd = new ResourceDictionary();
                foreach (string n in _paletteNames)
                {
                    rd[PaletteKey(n)] = PaletteBrush(d, n);
                }
                if (d == GaugeDesign.B)
                {
                    // Glas: leuchtender Zeiger
                    DropShadowEffect glow = new() { Color = Color.FromRgb(0x4F, 0xD1, 0xFF), BlurRadius = 10, ShadowDepth = 0, Opacity = 0.9 };
                    glow.Freeze();
                    rd[PaletteKey("NeedleEffect")] = glow;
                }
                else
                {
                    rd[PaletteKey("NeedleEffect")] = null;
                }
                _palettes[d] = rd;
            }
            return rd;
        }

        private static readonly DependencyProperty PaletteProperty = DependencyProperty.RegisterAttached(
            "Palette",
            typeof(ResourceDictionary),
            typeof(DesignManager),
            new PropertyMetadata(null));

        /// <summary>Palette des Designs am Steuerelement einblenden; true, wenn sie sich geaendert hat.</summary>
        public static bool ApplyPalette(FrameworkElement fe, GaugeDesign design)
        {
            ResourceDictionary old = (ResourceDictionary)fe.GetValue(PaletteProperty);
            ResourceDictionary pal = Palette(design);
            if (ReferenceEquals(old, pal))
            {
                return false;
            }
            if (old is not null)
            {
                fe.Resources.MergedDictionaries.Remove(old);
                fe.ClearValue(PaletteProperty);
            }
            if (pal is not null)
            {
                fe.Resources.MergedDictionaries.Add(pal);
                fe.SetValue(PaletteProperty, pal);
            }
            return true;
        }

        //---------------------------------------------------------------------
        // 8.0.6: Aussehen der Baugruppen in den Designs A, B, C
        private sealed class SavedLook
        {
            public readonly Dictionary<DependencyProperty, object> Values = new();
            public ResourceDictionary Resources;
            public GaugeDesign Design;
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

        private static readonly FontFamily _compFont = new("Segoe UI");
        private static readonly Dictionary<GaugeDesign, ResourceDictionary> _componentResources = new();

        // Farben, die die Baugruppen-Vorlagen ueber DynamicResource beziehen, fuer das Design ersetzt
        private static ResourceDictionary ComponentResources(GaugeDesign d)
        {
            if (!_componentResources.TryGetValue(d, out ResourceDictionary rd))
            {
                Brush P(string n) => PaletteBrush(d, n);
                rd = new ResourceDictionary();
                rd[GaugeColors.DigitalDisplay_BackgroundBrushKey] = P("Off");          // Kopfzeile/Felder
                rd[GaugeColors.DigitalDisplay_BorderBrushKey] = P("Panel");            // Hintergrund PZB/LZB
                rd[GaugeColors.DigitalDisplay_ForegroundNightBrushKey] = P("Text");    // Schrift, Skalen
                rd[GaugeColors.MiddleBorderBrushKey] = P("Rim");
                rd[GaugeColors.MiddleBorderOnBrushKey] = Frozen(0xFF5B9BFF);
                rd[GaugeColors.InnerBorderBrushKey] = Brushes.Transparent;
                rd[GaugeColors.ControlLamp_BkgndOffBrushKey] = P("Off");
                rd[GaugeColors.DesignFrameBrushKey] = P("Rim");
                rd[GaugeColors.DesignSymbolBrushKey] = P("Symbol");
                rd[GaugeColors.DesignPanelBrushKey] = P("Off");
                rd[GaugeColors.DesignPanelTextBrushKey] = P("Text");
                // Melder, Anzeigen usw. in der Baugruppe: Palette des Designs
                ResourceDictionary pal = Palette(d);
                if (pal is not null)
                {
                    rd.MergedDictionaries.Add(pal);
                }
                _componentResources[d] = rd;
            }
            return rd;
        }

        private static void RestoreComponentLook(Control c, SavedLook saved)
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

        private static void ApplyComponentLook(Control c, GaugeDesign design)
        {
            SavedLook saved = (SavedLook)c.GetValue(SavedLookProperty);
            // nur das grafische Aussehen (impliziter Stil), nicht die Text-Stile
            bool active = design != GaugeDesign.Standard && TemplateName(c) == c.GetType().Name;
            if (saved is not null && (!active || saved.Design != design))
            {
                RestoreComponentLook(c, saved);
                saved = null;
            }
            if (active && saved is null)
            {
                saved = new SavedLook { Design = design };
                void Set(DependencyProperty dp, object value)
                {
                    saved.Values[dp] = c.ReadLocalValue(dp);
                    c.SetValue(dp, value);
                }
                Set(Control.BackgroundProperty, PaletteBrush(design, "Face"));
                Set(Control.BorderBrushProperty, PaletteBrush(design, "Rim"));
                Set(Control.BorderThicknessProperty, new Thickness(1.5));
                Set(Control.ForegroundProperty, PaletteBrush(design, "Text"));
                Set(Control.FontFamilyProperty, _compFont);
                saved.Resources = ComponentResources(design);
                c.Resources.MergedDictionaries.Add(saved.Resources);
                c.SetValue(SavedLookProperty, saved);
            }
        }
    }
}
