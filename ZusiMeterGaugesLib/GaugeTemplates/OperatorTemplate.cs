using Sovoma;
using System;
using System.Linq;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.TheRailRunner;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public class OperatorTemplate : DependencyObject, IGaugeTemplate
    {
        private int _column;
        private int _row;
        private readonly int _sizeX;
        private readonly int _sizeY;
        //private readonly string _displayGroup;
        private readonly string _displayName;
        private readonly string _typeName;
        private readonly double _volume;

        public int Column => _column;

        public string DisplayName => _displayName;

        public int Row => _row;

        public int SizeX => _sizeX;

        public int SizeY => _sizeY;

        //---------------------------------------------------------------------
        public OperatorTemplate(XNamespace _, XElement x, float version)
        {
            int col = x.GetAttrValue("col", 0);
            int sx = x.GetAttrValue("sizeX", 0);
            if (version <= 1f)
            {
                col += col;
                sx += sx;
            }
            _column = col;
            _row = x.GetAttrValue("row", 0);
            _sizeX = sx;
            _sizeY = x.GetAttrValue("sizeY", 0);
            //_displayGroup = x.GetAttrValue("displayGroup", string.Empty);
            _displayName = x.GetAttrValue("displayName", string.Empty);
            _typeName = x.GetAttrValue("type", string.Empty);
            _volume = x.GetAttrValue("volume", double.NaN);
        }

        //---------------------------------------------------------------------
        public void ApplyTemplate(object obj)
        {
            if (obj is RailRunner rr)
            {
                rr.SetPropertyValueIf("Volume", _volume, !double.IsNaN(_volume));
            }
        }

        //---------------------------------------------------------------------
        public object GetGauge()
        {
            if (!string.IsNullOrEmpty(_typeName))
            {
                Type type = AppDomain.CurrentDomain.GetAssemblies()
                    .Where(a => a.FullName.StartsWith("ZusiMeterGaugesLib,"))
                    .SelectMany(a => a.GetTypes())
                    .Where(t => t.Name == _typeName)
                    .FirstOrDefault();
                object obj = Activator.CreateInstance(type);
                GaugeTemplateBase.SetGaugeTemplate(obj as DependencyObject, this);
                return obj;
            }
            else
            {
                return null;
            }
        }

        //---------------------------------------------------------------------
        public void Save(XmlWriter writer, IGaugeControl gc, int column, int row)
        {
            _column = column;
            _row = row;

            BeginSave(writer);
            WriteAttributes(writer, gc);
            writer.WriteEndElement();
        }

        //---------------------------------------------------------------------
        protected void BeginSave(XmlWriter writer)
        {
            writer.WriteStartElement("Operator");
        }

        //---------------------------------------------------------------------
        protected void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            writer.WriteAttribute("col", _column);
            writer.WriteAttribute("row", _row);
            writer.WriteAttribute("sizeX", _sizeX);
            writer.WriteAttribute("sizeY", _sizeY);
            writer.WriteAttributeString("type", _typeName);
            if (gc is RailRunner rr)
            {
                writer.WriteAttributeDoubleIf(rr.Volume != 0.5, "volume", rr.Volume, 3);
            }
        }
    }
}
