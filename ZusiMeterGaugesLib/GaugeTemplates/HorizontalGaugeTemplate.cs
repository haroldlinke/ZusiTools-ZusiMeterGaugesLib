using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class HorizontalGaugeTemplate : LinearGaugeTemplate
    {
        //---------------------------------------------------------------------
        public HorizontalGaugeTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        { }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("HorzGauge");
        }

        //---------------------------------------------------------------------
        protected override IGauge CreateGauge() => new HorizontalGauge();
    }
}
