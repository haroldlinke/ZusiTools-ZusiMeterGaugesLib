using Sovoma;
using System;
using System.Linq;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class ControlLampTemplate : GaugeTemplateBase
    {
#pragma warning disable IDE0052
        private static readonly string[] _propertyNames =
        {
            "caption",
            "color",
            "statusmelder",
            "steuerwagenid"
        };
#pragma warning restore IDE0052

        private readonly string _caption;
        private readonly ControlLampColor _color;
        private readonly ZFtdID _id;
        private readonly ZFtdID _statusmelder;
        private readonly ZFtdID _steuerwagenId;
        private readonly float _volume;

        //---------------------------------------------------------------------
        public ControlLampTemplate(XNamespace ns, XElement x, float version)
            : base(ns, x, version)
        {
            _id = x.GetAttrEnum<ZFtdID>("id", ZFtdID.None);
            _caption = x.GetAttrValue("caption", "");
            // Bugfix ----
            if (_caption == "Federspeicherbremse") _caption = "Federspeicher bremse";
            // ----
            _color = x.GetAttrEnum<ControlLampColor>("color", ControlLampColor.White);
            _statusmelder = x.GetAttrEnum<ZFtdID>("statusmelder", ZFtdID.None);
            _steuerwagenId = x.GetAttrEnum<ZFtdID>("steuerwagenid", ZFtdID.None);
            _volume = x.GetAttrValue("volume", float.NaN);
        }

        //---------------------------------------------------------------------
        public override void ApplyTemplate(object obj)
        {
            base.ApplyTemplate(obj);
            if (obj is ControlLamp lamp)
            {
                lamp.FtdID = _id;
                lamp.Content = _caption;
                lamp.Color = _color;
                lamp.SetPropertyValueIf("StatusMelderFtdID", _statusmelder, _statusmelder != ZFtdID.None);
                lamp.SetPropertyValueIf("SteuerwagenID", _steuerwagenId, _steuerwagenId != ZFtdID.None);
            }
            if (obj is SoundedMelderSifa sms)
            {
                sms.SetPropertyValueIf("Volume", _volume, !float.IsNaN(_volume));
            }
        }

        //---------------------------------------------------------------------
        protected override void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("ControlLamp");
        }

        //---------------------------------------------------------------------
        protected override IGauge CreateGauge() => new ControlLamp();

        //---------------------------------------------------------------------
        protected override void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            // This in an evil hack!
            // To avoid writing attribute 'FtdID', we have to set it to ZFtdID.None
            // before calling the base class method and reset it afterwards
            (gc as DependencyObject).SetPropertyValueIf("FtdID", ZFtdID.None, true);
            base.WriteAttributes(writer, gc);
            (gc as DependencyObject).SetPropertyValueIf("FtdID", _id, true);
            if (gc is ControlLamp lamp)
            {
                writer.WriteAttribute("id", lamp.FtdID);
                writer.WriteAttribute("caption", lamp.Content);
                writer.WriteAttribute("color", lamp.Color);
                writer.WriteAttributeIf(lamp.StatusMelderFtdID != ZFtdID.None, "statusmelder", lamp.StatusMelderFtdID);
                writer.WriteAttributeIf(lamp.SteuerwagenID != ZFtdID.None, "steuerwagenid", lamp.SteuerwagenID);
            }
            if (gc is SoundedMelderSifa sms)
            {
                writer.WriteAttributeDoubleIf(sms.Volume != 0.5, "volume", sms.Volume, 3);
            }
        }
    }
}
