using Sovoma;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.DigitalGauges;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class DigitalGaugeTemplate : GaugeTemplateBase
    {
        private readonly uint _numDecimals;
        private readonly double _dialScale;
        private readonly double _volume;

        //---------------------------------------------------------------------
        public DigitalGaugeTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            _numDecimals = x.GetAttrValue("NumDecimals", 0u);
            _dialScale = x.GetAttrValue("DialScale", double.NaN);
            _volume = x.GetAttrValue("volume", double.NaN);
        }

        //---------------------------------------------------------------------
        public override void ApplyTemplate(object obj)
        {
            base.ApplyTemplate(obj);
            if (obj is DigitalNextStopGauge ns)
            {
                ns.SetPropertyValueIf("Volume", _volume, !double.IsNaN(_volume));
            }
            if (obj is Gauge g)
            {
                g.SetPropertyValueIf("DialScale", _dialScale, !double.IsNaN(_dialScale));
                g.SetPropertyValueIf("NumDecimals", _numDecimals, _numDecimals > 0u);
            }
        }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("DigitalGauge");
        }

        //---------------------------------------------------------------------
        protected override IGauge CreateGauge() => new DigitalGauge();

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            base.WriteAttributes(writer, gc);

            if (gc.Device is not null)
            {
                List<string> extraAttribs = new() { "NumDecimals", "DialScale" };

                if (gc.Device is DigitalNextStopGauge ns)
                {
                    extraAttribs.Add("volume");
                    writer.WriteAttributeDoubleIf(ns.Volume != 0.5, "volume", ns.Volume, 3);
                }
                WriteAttributes(writer, gc.Device, extraAttribs.ToArray());
            }
        }
    }
}
