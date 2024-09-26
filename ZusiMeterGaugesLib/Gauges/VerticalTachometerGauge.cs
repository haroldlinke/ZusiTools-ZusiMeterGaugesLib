using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Converter;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class VerticalTachometerGauge : VerticalGauge
    {
        private static readonly double[] _maxima =
        {
            100, 120, 140, 160, 200, 250, 300
        };

        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.ZurueckgelegterGesamtweg,
            ZFtdID.StreckenMaxGeschwindigkeit,
            ZFtdID.AFBSollgeschwindigkeit,
        };

        private readonly NumToIndicatorColorConverter _numToIndicatorColorConverter = new NumToIndicatorColorConverter();

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedMaximumProperty = DependencyProperty.Register(
            "SelectedMaximum",
            typeof(uint),
            typeof(VerticalTachometerGauge),
            new PropertyMetadata(0u, OnSelectedMaximumChanged, OnCoerceSelectedMaximum));
        [Category("Tachometer")]
        public uint SelectedMaximum
        {
            get { return (uint)GetValue(SelectedMaximumProperty); }
            set { SetValue(SelectedMaximumProperty, value); }
        }

#if false
        //---------------------------------------------------------------------
        [Category("Instrument")]
        public ObservableCollection<double> Maxima
        {
            get { return GaugeMaximaManager.GetMaxima(this); }
            set { GaugeMaximaManager.SetMaxima(this, value); }
        }
#endif

        //---------------------------------------------------------------------
        static VerticalTachometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VerticalTachometerGauge), new FrameworkPropertyMetadata(typeof(VerticalTachometerGauge)));
        }

        //---------------------------------------------------------------------
        public VerticalTachometerGauge()
        {
            SetAdditionalIDs(_ids);

#if false
            ObservableCollection<double> maxima = new ObservableCollection<double>();
            foreach (double d in _maxima)
            {
                maxima.Add(d);
            }
            Maxima = maxima;
#endif
        }

        //---------------------------------------------------------------------
        protected override void MaximumChanged(bool upwards)
        {
            SelectedMaximum = (uint)(SelectedMaximum + (upwards ? 1 : -1));
        }

        //---------------------------------------------------------------------
        protected override void OnIndicatorChanged(IndicatorType value)
        {
            OnDirty();
            IndicatorColor = (Brush)_numToIndicatorColorConverter.Convert((int)value, typeof(Brush), null, null);

            switch (value)
            {
                case IndicatorType.TrackMaxSpeed:
                    IndicatorValue = _additionalIDs[ZFtdID.StreckenMaxGeschwindigkeit];
                    break;
                case IndicatorType.AFBTargetSpeed:
                    IndicatorValue = _additionalIDs[ZFtdID.AFBSollgeschwindigkeit];
                    break;
            }
        }

        //---------------------------------------------------------------------
        private static object OnCoerceSelectedMaximum(DependencyObject d, object baseValue)
        {
            return (d as VerticalTachometerGauge).OnCoerceSelectedMaximum((uint)baseValue);
        }

        //---------------------------------------------------------------------
        private uint OnCoerceSelectedMaximum(uint baseValue)
        {
            return (uint)Math.Max(0, Math.Min(_maxima.Length - 1, (int)baseValue));
        }

        //---------------------------------------------------------------------
        private static void OnSelectedMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as VerticalTachometerGauge).OnSelectedMaximumChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnSelectedMaximumChanged(uint value)
        {
            OnDirty();

            Maximum = _maxima[(int)value];
            LabelingFrequency = value == 0 ? 1u : 2u;
            TickFrequency = value < 4 ? 10 : 20;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            bool res = base.SetFtdData(e);

            foreach (FtdIdValuePair p in e.Values)
            {
                switch (p.ID)
                {
                    case ZFtdID.StreckenMaxGeschwindigkeit:
                        if (Indicator == IndicatorType.TrackMaxSpeed)
                        {
                            IndicatorValue = _additionalIDs[p.ID];
                        }
                        break;
                    case ZFtdID.AFBSollgeschwindigkeit:
                        if (Indicator == IndicatorType.AFBTargetSpeed)
                        {
                            IndicatorValue = _additionalIDs[p.ID];
                        }
                        break;
                }
            }

            return res;
        }
    }
}
