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
    public class ComponentTemplate : GaugeTemplateBase
    {
        private readonly ExtraGaugeStyle _gaugeStyle;

        //---------------------------------------------------------------------
        public ComponentTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            _gaugeStyle = x.GetAttrEnum<ExtraGaugeStyle>("style", ExtraGaugeStyle.Default);
        }

        //---------------------------------------------------------------------
        public override object GetGauge()
        {
            object obj = base.GetGauge();
            ApplyStyle(obj, _gaugeStyle);
            return obj;
        }

        //---------------------------------------------------------------------
        protected override IGauge CreateGauge()
        {
            throw new NotImplementedException();
        }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("Component");
        }

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            base.WriteAttributes(writer, gc);
            writer.WriteAttributeIf(!(_gaugeStyle == ExtraGaugeStyle.Default || _gaugeStyle == ExtraGaugeStyle.DigitalTextGauge), "style", _gaugeStyle);
        }
    }
}
