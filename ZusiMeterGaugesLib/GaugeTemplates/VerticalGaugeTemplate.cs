using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class VerticalGaugeTemplate : LinearGaugeTemplate
    {
        //---------------------------------------------------------------------
        public VerticalGaugeTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        { }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("VertGauge");
        }

        //---------------------------------------------------------------------
        protected override IGauge CreateGauge() => new VerticalGauge();
    }
}
