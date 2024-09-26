using Sovoma;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class TextControlLampTemplate : ControlLampTemplate
    {
        private readonly ExtraGaugeStyle _gaugeStyle;

        //---------------------------------------------------------------------
        public TextControlLampTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            _gaugeStyle = x.GetAttrEnum<ExtraGaugeStyle>("style", ExtraGaugeStyle.ControlLampText);
            if (version == 1.1f)
            {
                _sizeX = 1;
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
            writer.WriteStartElement("TextControlLamp");
        }

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            base.WriteAttributes(writer, gc);
            writer.WriteAttributeIf(_gaugeStyle != ExtraGaugeStyle.ControlLampText, "style", _gaugeStyle);
        }
    }
}
