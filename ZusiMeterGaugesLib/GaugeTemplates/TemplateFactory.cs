using System;
using System.Collections.Generic;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public static class GaugeTemplateFactory
    {
        private static readonly Dictionary<string, Type> _factoryPool = new()
        {
            { "RoundGauge",      typeof(RoundGaugeTemplate) },
            { "HorzGauge",       typeof(HorizontalGaugeTemplate) },
            { "VertGauge",       typeof(VerticalGaugeTemplate) },
            { "DigitalGauge",    typeof(DigitalGaugeTemplate) },
            { "TextGauge",       typeof(TextGaugeTemplate) },
            { "ControlLamp",     typeof(ControlLampTemplate) },
            { "TextControlLamp", typeof(TextControlLampTemplate) },
            { "Component",       typeof(ComponentTemplate) },
            { "TextComponent",   typeof(TextComponentTemplate) },
            { "Operator",        typeof(OperatorTemplate) }
        };

        public static IGaugeTemplate CreateTemplate(XNamespace ns, XElement x, float version)
        {
            return _factoryPool.ContainsKey(x.Name.LocalName) ? (IGaugeTemplate)Activator.CreateInstance(_factoryPool[x.Name.LocalName], ns, x, version) : null;
        }
    }
}
