using Sovoma;
using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class TextGaugeTemplate : DigitalGaugeTemplate
    {
        private readonly List<ZFtdID> _altIds = new();
        private readonly ExtraGaugeStyle _gaugeStyle;

        //---------------------------------------------------------------------
        public TextGaugeTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            foreach (XElement xx in x.Elements("AltID"))
            {
                _altIds.Add((ZFtdID)Enum.Parse(typeof(ZFtdID), xx.Value));
            }

            _gaugeStyle = x.GetAttrEnum<ExtraGaugeStyle>("style", ExtraGaugeStyle.DigitalTextGauge);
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
        public override object GetGauge()
        {
            object obj = base.GetGauge();
            ApplyStyle(obj, _gaugeStyle);
            return obj;
        }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("TextGauge");
        }

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            base.WriteAttributes(writer, gc);
            writer.WriteAttributeIf(_gaugeStyle != ExtraGaugeStyle.DigitalTextGauge, "style", _gaugeStyle);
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
    }
}
