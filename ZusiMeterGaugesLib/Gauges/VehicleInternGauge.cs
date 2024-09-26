using Sovoma;
using Sovoma.WPF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    public class VehicleInternItem : ObservableObject
    {
        private string _caption;
        private double _value;

        public ZFtdID FtdID { get; set; }
        public string Caption
        {
            get => _caption;
            set
            {
                if (string.Compare(_caption, value) != 0)
                {
                    _caption = value;
                    RaisePropertyChanged(nameof(Caption));
                }
            }
        }
        public double Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    RaisePropertyChanged(nameof(Value));
                }
            }
        }
    }

    [DisplayName("Fahrzeug/Fahrpult intern")]
    public class VehicleInternGauge : Gauge
    {
        private readonly ObservableCollection<VehicleInternItem> _values = new()
        {
            new() { FtdID = ZFtdID.Fahrpultintern_01, Caption = "01", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_02, Caption = "02", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_03, Caption = "03", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_04, Caption = "04", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_05, Caption = "05", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_06, Caption = "06", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_07, Caption = "07", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_08, Caption = "08", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_09, Caption = "09", Value = 0 },
            new() { FtdID = ZFtdID.Fahrpultintern_10, Caption = "10", Value = 0 }
        };
        private bool _idsChangeable = true;

        public ObservableCollection<VehicleInternItem> Values => _values;

        //---------------------------------------------------------------------
        static VehicleInternGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VehicleInternGauge), new FrameworkPropertyMetadata(typeof(VehicleInternGauge)));
        }

        //---------------------------------------------------------------------
        public VehicleInternGauge()
        {
            FtdID = _values[0].FtdID;
            SetAdditionalIDs((from VehicleInternItem vii in _values
                              where vii.FtdID != FtdID
                              select vii.FtdID).ToArray());
        }

        //---------------------------------------------------------------------
        public override void ResetValue()
        {
            _values.ForEach((i) => i.Value = 0);
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            _idsChangeable = false;

            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID >= ZFtdID.Fahrzeugintern_01 && p.ID <= ZFtdID.Fahrzeugintern_10)
                {
                    try
                    {
                        int ix = p.ID - ZFtdID.Fahrzeugintern_01;
                        if (ix >= 0 && ix < _values.Count)
                        {
                            _values[ix].Value = p.GetValue<float>() * ValueMultiplier;
                        }
                    }
                    catch { }
                }
            }

            return base.SetFtdData(e);
        }

        //---------------------------------------------------------------------
        internal void SetupInternalID(uint value)
        {
            if (_idsChangeable)
            {
                ZFtdID id;

                // 0..3: Fahrpult intern
                // 4..5: Fahrzeug intern
                if (value < 4)
                {
                    GaugeName = "Fahrpult intern";
                    id = value < 2 ? ZFtdID.Fahrpultintern_01 : ZFtdID.Fahrpultintern_21;
                }
                else
                {
                    GaugeName = "Fahrzeug intern";
                    id = ZFtdID.Fahrzeugintern_01;
                    value -= 4;
                }

                value *= 10;
                for (int i = 0; i < 10; i++)
                {
                    value++;
                    _values[i].Caption = $"{value:D2}";
                    _values[i].FtdID = id;
                    id++;
                }
            }
        }

        //---------------------------------------------------------------------
        public void UpdateValue(ZFtdID id)
        {
            if (_additionalIDs.ContainsKey(id))
            {
                Value = _additionalIDs[id];
            }
        }
    }
}
