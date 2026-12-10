using System;
using System.Windows;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Managers
{
    //=========================================================================
    /// <summary>
    /// 8.0.4: Design der Instrumente (Standard, A; B und C folgen).
    /// Die angehaengte Eigenschaft "Design" wird an den Layout-Container gesetzt und vererbt sich
    /// an alle Instrumente darin. Instrumente, die ein Design unterstuetzen, tauschen dann ihre Vorlage aus.
    /// </summary>
    public static class DesignManager
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty DesignProperty = DependencyProperty.RegisterAttached(
            "Design",
            typeof(GaugeDesign),
            typeof(DesignManager),
            new FrameworkPropertyMetadata(GaugeDesign.Standard, FrameworkPropertyMetadataOptions.Inherits));
        public static GaugeDesign GetDesign(DependencyObject d) => (GaugeDesign)d.GetValue(DesignProperty);
        public static void SetDesign(DependencyObject d, GaugeDesign value) => d.SetValue(DesignProperty, value);

        //---------------------------------------------------------------------
        /// <summary>Ressourcenschluessel der Vorlage fuer Rundinstrumente im angegebenen Design.</summary>
        public static ComponentResourceKey RoundGaugeTemplateKey(GaugeDesign design) => new(typeof(DesignManager), $"RoundGauge{design}Template");

        public static ComponentResourceKey RoundGaugeATemplateKey => RoundGaugeTemplateKey(GaugeDesign.A);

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
    }
}
