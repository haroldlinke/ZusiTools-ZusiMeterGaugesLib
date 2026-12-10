using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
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
    }
}
