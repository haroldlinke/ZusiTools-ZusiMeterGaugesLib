using Sovoma;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class TextComponentTemplate : ComponentTemplate
    {
        private readonly ExtraGaugeStyle _gaugeStyle;

        //---------------------------------------------------------------------
        public TextComponentTemplate(XNamespace ns, XElement x, float version)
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
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("TextComponent");
        }

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            base.WriteAttributes(writer, gc);
        }
    }
}
