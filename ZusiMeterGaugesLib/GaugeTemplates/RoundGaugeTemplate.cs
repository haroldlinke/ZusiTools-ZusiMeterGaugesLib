using Sovoma;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class RoundGaugeTemplate : AnalogTemplateBase
    {
        private static readonly string[] _propertyNames =
        {
            "GaugeNameFontSize",
            "ClassicStyle",
            "NeedleFace",
            "HasDigitalDisplay",
            "HasPassepartout",
            "NumDecimals",
            "SuppressFirstTickLabel",
            "DialEndAngle",
            "DialStartAngle",
            "DialStrokeThickness"
        };

        private readonly bool? _classicStyle;
        private readonly double _dialEndAngle;
        private readonly double _dialStartAngle;
        private readonly double _dialStrokeThickness;
        private readonly double _gaugeNameFontSize;
        private readonly bool? _hasDigitalDisplay;
        private readonly bool? _hasPassepartout;
        private readonly NeedleFaceType _needleFace;
        private readonly uint _numDecimals;
        private readonly bool? _suppresFirstTickLabel;

        //---------------------------------------------------------------------
        public RoundGaugeTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            _classicStyle = x.GetAttrValue("ClassicStyle", (bool?)null);
            _gaugeNameFontSize = x.GetAttrValue("GaugeNameFontSize", double.NaN);
            _hasDigitalDisplay = x.GetAttrValue("HasDigitalDisplay", (bool?)null);
            _hasPassepartout = x.GetAttrValue("HasPassepartout", (bool?)null);
            _needleFace = x.GetAttrEnum<NeedleFaceType>("NeedleFace", NeedleFaceType.Simple);
            _numDecimals = x.GetAttrValue(ns + "NumDecimals", 0u);
            _suppresFirstTickLabel = x.GetAttrValue("SuppressFirstTickLabel", (bool?)null);

            _dialEndAngle = x.GetAttrValue("DialEndAngle", double.NaN);
            _dialStartAngle = x.GetAttrValue("DialStartAngle", double.NaN);
            _dialStrokeThickness = x.GetAttrValue("DialStrokeThickness", double.NaN);
        }

        //---------------------------------------------------------------------
        public override void ApplyTemplate(object obj)
        {
            obj.SetPropertyValueIf("ClassicStyle", _classicStyle, _classicStyle is not null);

            base.ApplyTemplate(obj);

            obj.SetPropertyValueIf("GaugeNameFontSize", _gaugeNameFontSize, !double.IsNaN(_gaugeNameFontSize));
            obj.SetPropertyValueIf("NeedleFace", _needleFace, _classicStyle is not null); //_needleFace != NeedleFaceType.Simple);
            obj.SetPropertyValueIf("HasDigitalDisplay", _hasDigitalDisplay, _hasDigitalDisplay is not null);
            obj.SetPropertyValueIf("HasPassepartout", _hasPassepartout, _hasPassepartout is not null);
            obj.SetPropertyValueIf("NumDecimals", _numDecimals, _numDecimals > 0u);
            obj.SetPropertyValueIf("SuppressFirstTickLabel", _suppresFirstTickLabel, _suppresFirstTickLabel is not null);

            obj.SetPropertyValueIf("DialEndAngle", _dialEndAngle, !double.IsNaN(_dialEndAngle));
            obj.SetPropertyValueIf("DialStartAngle", _dialStartAngle, !double.IsNaN(_dialStartAngle));
            obj.SetPropertyValueIf("DialStrokeThickness", _dialStrokeThickness, !double.IsNaN(_dialStrokeThickness));

        }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("RoundGauge");
        }

        //---------------------------------------------------------------------
        protected override IGauge CreateGauge() => new Gauge();

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGauge g)
        {
            base.WriteAttributes(writer, g);
            WriteAttributes(writer, g, _propertyNames);
        }
    }
}
