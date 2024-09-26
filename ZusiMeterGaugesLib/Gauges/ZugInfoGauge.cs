using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using ZusiFahrpultLib;
using ZusiKlassenLib.Buchfahrplan;
using ZusiKlassenLib.Vehicle;
using ZusiMeterGaugesLib.Converter;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class ZugInfoGauge : Gauge
    {
        private const int UNSET = -1;

        //private static readonly ILog _log = LogManager.GetLogger(typeof(ZugInfoGauge));
        private static readonly FontFamily _ffSegoeUI = new("Segoe UI");
        private static readonly Bremsstellung2StringConverter _brakeSettingConverter = new();

        private int _bremsH = UNSET;
        private double _mass = double.NaN;
        private Bremsstellung _bremsstellung;
        private int _length = UNSET;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedVariantProperty = DependencyProperty.Register(
            "SelectedVariant",
            typeof(uint),
            typeof(ZugInfoGauge),
            new PropertyMetadata(0u, OnSelectedVariantChanged));
        [Category("Instrument")]
        public uint SelectedVariant
        {
            get { return (uint)GetValue(SelectedVariantProperty); }
            set { SetValue(SelectedVariantProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyStringValue = DependencyProperty.RegisterReadOnly(
            "StringValue",
            typeof(string),
            typeof(ZugInfoGauge),
            new PropertyMetadata("---"));
        public static readonly DependencyProperty StringValueProperty = _keyStringValue.DependencyProperty;
        public string StringValue
        {
            get { return (string)GetValue(StringValueProperty); }
            private set { SetValue(_keyStringValue, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueFontFamilyProperty = DependencyProperty.Register(
            "ValueFontFamily",
            typeof(FontFamily),
            typeof(ZugInfoGauge),
            new PropertyMetadata(_ffSegoeUI));
        public FontFamily ValueFontFamily
        {
            get { return (FontFamily)GetValue(ValueFontFamilyProperty); }
            set { SetValue(ValueFontFamilyProperty, value); }
        }

        //---------------------------------------------------------------------
        static ZugInfoGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ZugInfoGauge), new FrameworkPropertyMetadata(typeof(ZugInfoGauge)));
        }

        //---------------------------------------------------------------------
        public ZugInfoGauge()
        {
            FtdID = ZFtdID.StatusZugverband;
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZProgID> GetProgIDs()
        {
            return new ZProgID[] { ZProgID.Buchfahrplan };
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            var q = (from x in e.Values
                     where x.ID == FtdID
                     select x.Value).FirstOrDefault();
            if (q is Zugverband z)
            {
                _bremsstellung = (Bremsstellung)z.EffectiveBrakeSetting;
            }

            return false;
        }

        //---------------------------------------------------------------------
        public override void SetProgData(ProgDataReceivedEventArgs e)
        {
            foreach (ProgIdValuePair p in e.Values)
            {
                if (p.ID == ZProgID.Buchfahrplan)
                {
                    if (p.Value is Buchfahrplan bfp)
                    {
                        _bremsH = bfp.BremsH;
                        _mass = bfp.Mass;
                        //_bremsstellung = bfp.Bremsstellung;
                        _length = (int)Math.Round(bfp.Length);
                        OnSelectedVariantChanged(SelectedVariant);
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        public void UpdateDisplay(uint variant)
        {
            SelectedVariant = variant;
        }

        //---------------------------------------------------------------------
        private static void OnSelectedVariantChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ZugInfoGauge).OnSelectedVariantChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnSelectedVariantChanged(uint value)
        {
            switch (value)
            {
                case 0:
                    GaugeName = "Bremsstellung";
                    Unit = MeasuringUnit.None;
                    StringValue = (string)_brakeSettingConverter.Convert(_bremsstellung, typeof(string), null, null);
                    break;
                case 1:
                    GaugeName = "Bremshundertstel";
                    Unit = MeasuringUnit.None;
                    StringValue = _bremsH == UNSET ? "---" : _bremsH.ToString();
                    break;
                case 2:
                    GaugeName = "Zuglänge";
                    Unit = MeasuringUnit.Length;
                    StringValue = _length == UNSET ? "---" : $"{_length}";
                    break;
                case 3:
                    GaugeName = "Gesamtmasse Zug";
                    Unit = MeasuringUnit.Mass_t;
                    StringValue = double.IsNaN(_mass) ? "---" : string.Format("{0}", Math.Round(_mass * 0.001));
                    break;
            }
        }
    }
}
