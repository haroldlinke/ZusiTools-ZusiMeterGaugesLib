using Sovoma;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public abstract class LinearGaugeTemplate : AnalogTemplateBase
    {
        private readonly List<ZFtdID> _altIds = new();

        //---------------------------------------------------------------------
        public LinearGaugeTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            foreach (XElement xx in x.Elements("AltID"))
            {
                _altIds.Add((ZFtdID)Enum.Parse(typeof(ZFtdID), xx.Value));
            }
        }

        //---------------------------------------------------------------------
        public override void ApplyTemplate(object obj)
        {
            base.ApplyTemplate(obj);
            if (obj is Gauge g)
            {
                g.SetAdditionalIDs(_altIds);
            }
        }

        //---------------------------------------------------------------------
        protected override void WriteChildren_(XmlWriter writer)
        {
            base.WriteChildren_(writer);

            foreach (ZFtdID id in _altIds)
            {
                writer.WriteElementString("AltID", id.ToString());
            }
        }

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGauge g)
        {
            base.WriteAttributes(writer, g);

            // special handling for Background/Foreground
            GaugeTheme theme = GaugeThemeManager.GetTheme(g as DependencyObject);
            if (theme != GaugeTheme.Unset)
            {
                Brush bkgnd = g.GetPropertyValue<Brush>("Background");
                Brush fgnd = g.GetPropertyValue<Brush>("Foreground");
                Brush tbkgnd = GaugeThemeManager.GetBackground(theme);
                Brush tfgnd = GaugeThemeManager.GetForeground(theme);
                if (tbkgnd.Equals(bkgnd) && tfgnd.Equals(fgnd))
                {
                    writer.WriteAttribute("Theme", theme);
                }
            }
        }
    }
}
