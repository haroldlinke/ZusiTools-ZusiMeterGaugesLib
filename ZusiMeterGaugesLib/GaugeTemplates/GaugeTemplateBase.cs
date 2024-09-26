using log4net;
using Sovoma;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Common;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.GaugeTemplates
{
    public abstract class GaugeTemplateBase : DependencyObject, IGaugeTemplate
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(GaugeTemplateBase));

        private static readonly Dictionary<ExtraGaugeStyle, Style> _resStyles = new();

        private static readonly string[] _attributeNames1 =
        {
            "IsSteuerwagen",
            "SelectedVariant",
            "Indicator"
        };

        private static readonly string[] _attributeNames2 =
        {
            "FtdID",
            "Unit",
            "ValueMultiplier"
        };

        private int _column;
        private int _row;
        private readonly bool? _isSteuerwagen;
        private readonly uint _selectedVariant;
        private readonly string _displayGroup;
        private readonly string _displayName;
        private readonly string _gaugeName;
        private readonly MeasuringUnit _unit;
        // TextControlLampTemplate have to change this on layout files with version < 1.2
        protected int _sizeX;
        private readonly int _sizeY;
        private readonly string _typeName_;
        private readonly double _valueMultiplier;

        protected ZFtdID _ftdId;
        protected uint _selectedMaximum;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty GaugeTemplateProperty = DependencyProperty.RegisterAttached(
            "GaugeTemplate",
            typeof(IGaugeTemplate),
            typeof(GaugeTemplateBase),
            new PropertyMetadata(null));
        public static IGaugeTemplate GetGaugeTemplate(DependencyObject d)
        {
            return (IGaugeTemplate)d.GetValue(GaugeTemplateProperty);
        }
        public static void SetGaugeTemplate(DependencyObject d, IGaugeTemplate value)
        {
            d.SetValue(GaugeTemplateProperty, value);
        }

        protected string TypeName => _typeName_;

        public int Column { get => _column; }

        public string DisplayGroup { get => _displayGroup; }

        public string DisplayName { get => string.IsNullOrEmpty(_displayName) ? _gaugeName : _displayName; }

        public int Row { get => _row; }

        public int SizeX { get => _sizeX; }

        public int SizeY { get => _sizeY; }

        //---------------------------------------------------------------------
        public GaugeTemplateBase(XNamespace _, XElement x, float version)
        {
            _displayGroup = x.GetAttrValue("displayGroup", string.Empty);
            _displayName = x.GetAttrValue("displayName", string.Empty);

            int col = x.GetAttrValue("col", 0);
            if (version <= 1f) col += col;
            _column = col;
            _row = x.GetAttrValue("row", 0);
            int sx = x.GetAttrValue("sizeX", 0);
            _sizeX = (version <= 1) ? sx + sx : sx;
            _sizeY = x.GetAttrValue("sizeY", 0);

            _typeName_ = x.GetAttrValue("type", string.Empty);
            _ftdId = x.GetAttrEnum<ZFtdID>("FtdID", ZFtdID.None);
            _gaugeName = x.GetAttrValue("Name", string.Empty);
            _unit = x.GetAttrEnum<MeasuringUnit>("Unit", MeasuringUnit.None);
            _valueMultiplier = x.GetAttrValue("ValueMultiplier", double.NaN);

            _isSteuerwagen = x.GetAttrValue("IsSteuerwagen", (bool?)null);
            _selectedVariant = x.GetAttrValue("SelectedVariant", 0u);
        }

        //---------------------------------------------------------------------
        public virtual void ApplyTemplate(object obj)
        {
            if (!(obj is Gauge))
            {
                obj.SetPropertyValueIf("IsSteuerwagen", _isSteuerwagen, _isSteuerwagen is not null);
            }
            obj.SetPropertyValueIf("SelectedVariant", _selectedVariant, _selectedVariant > 0u);

            obj.SetPropertyValueIf("FtdID", _ftdId, _ftdId != ZFtdID.None);
            obj.SetPropertyValueIf("GaugeName", _gaugeName, !string.IsNullOrEmpty(_gaugeName));
            obj.SetPropertyValueIf("Unit", _unit, _unit != MeasuringUnit.None);
            obj.SetPropertyValueIf("ValueMultiplier", _valueMultiplier, !double.IsNaN(_valueMultiplier));
        }

        //---------------------------------------------------------------------
        public virtual object GetGauge()
        {
            object result;

            if (!string.IsNullOrEmpty(_typeName_))
            {
                Type type = AppDomain.CurrentDomain.GetAssemblies()
                    .Where(a => a.FullName.StartsWith("ZusiMeterGaugesLib,"))
                    .SelectMany(a => a.GetTypes())
                    .Where(t => t.Name == _typeName_)
                    .FirstOrDefault();
                result = Activator.CreateInstance(type);
            }
            else
            {
                result = CreateGauge();
            }

            SetGaugeTemplate(result as DependencyObject, this);

            return result;
        }

        //---------------------------------------------------------------------
        public void Save(XmlWriter writer, IGaugeControl gc, int column, int row)
        {
            _column = column;
            _row = row;

            BeginSave(writer);
            WriteAttributes(writer, gc);
            WriteChildren_(writer);
            writer.WriteEndElement();
        }

        //---------------------------------------------------------------------
        protected static void ApplyStyle(object obj, ExtraGaugeStyle styleType)
        {
            if (styleType != ExtraGaugeStyle.Default)
            {
                PropertyInfo pi;
                Style style;

                try
                {
                    if (!_resStyles.ContainsKey(styleType))
                    {
                        string propName = $"{styleType}StyleKey";
                        pi = typeof(Styles).GetProperty(propName, BindingFlags.Public | BindingFlags.Static);
                        if (pi is null)
                        {
                            throw new Exception($"Styles has no property for style type {styleType}.");
                        }

                        style = Application.Current.FindResource(pi.GetValue(null)) as Style;
                        _resStyles[styleType] = style;
                    }
                    else
                    {
                        style = _resStyles[styleType];
                    }
                }
                catch (Exception ex)
                {
                    _log.Fatal(ex.Message);
                    return;
                }

                pi = obj.GetType().GetProperty("Style");
                if (pi is not null)
                {
                    pi.SetValue(obj, style);
                }
            }
        }

        //---------------------------------------------------------------------
        protected abstract IGauge CreateGauge();

        //---------------------------------------------------------------------
        protected abstract void BeginSave(XmlWriter writer);

        //---------------------------------------------------------------------
        protected virtual void WriteAttributes(XmlWriter writer, IGaugeControl gc)
        {
            writer.WriteAttributeIf(_column > 0, "col", _column);
            writer.WriteAttributeIf(_row > 0, "row", _row);
            writer.WriteAttribute("sizeX", _sizeX);
            writer.WriteAttribute("sizeY", _sizeY);
            writer.WriteAttributeStringIfNotEmpty("type", _typeName_);
            writer.WriteAttributeStringIfNotEmpty("Name", _gaugeName);

            WriteAttributes(writer, gc, _attributeNames1);

            PropertyInfo pi = gc.GetType().GetProperty("Device");
            if (pi is not null)
            {
                if (pi.GetValue(gc) is IGauge g)
                {
                    WriteAttributes(writer, g);
                }
            }
        }

        //---------------------------------------------------------------------
        protected virtual void WriteAttributes(XmlWriter writer, IGauge g)
        {
            WriteAttributes(writer, g, _attributeNames2);
        }

        //---------------------------------------------------------------------
        protected static void WriteAttributes(XmlWriter writer, object obj, string[] propertyNames)
        {
            Type t = obj.GetType();

            foreach (PropertyDescriptor pd in TypeDescriptor.GetProperties(obj, new Attribute[] { new PropertyFilterAttribute(PropertyFilterOptions.All) }))
            {
                if (propertyNames.Contains(pd.Name))
                {
                    PropertyInfo pi;
                    object defaultValue = null;
                    string propertyName;

                    DependencyPropertyDescriptor dpd = DependencyPropertyDescriptor.FromProperty(pd);
                    if (dpd is not null)
                    {
                        propertyName = dpd.Name;
                        DependencyProperty dp = dpd.DependencyProperty;
                        PropertyMetadata pmd = dp.DefaultMetadata;
                        pi = t.GetProperty(dp.Name);
                        if (pi is not null)
                        {
                            defaultValue = pmd.DefaultValue;
                        }
                    }
                    else
                    {
                        propertyName = pd.Name;
                        pi = t.GetProperty(pd.Name);
                        if (pi is not null)
                        {
                            defaultValue = pi.GetCustomAttribute<DefaultValueAttribute>()?.Value;
                        }
                    }

                    if (pi is not null)
                    {
                        object currentValue = pi.GetValue(obj);
                        bool? clean = defaultValue?.Equals(currentValue);
                        writer.WriteAttributeIf(!(clean == true), propertyName, currentValue);
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        protected virtual void WriteChildren_(XmlWriter writer)
        { }
    }
}
