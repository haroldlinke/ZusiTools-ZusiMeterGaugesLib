using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Tachometer")]
    [TemplatePart(Name = "PART_DigitalDisplay", Type = typeof(DigitalDisplay))]
    public class TachometerGauge : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.ZurueckgelegterGesamtweg,
            ZFtdID.StreckenMaxGeschwindigkeit,
            ZFtdID.AFBSollgeschwindigkeit,
        };

        private DigitalDisplay _digitalDisplay;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ExtraSourceProperty = DependencyProperty.Register(
            "ExtraSource",
            typeof(TachometerExtraSource),
            typeof(TachometerGauge),
            new PropertyMetadata(TachometerExtraSource.None, OnExtraSourceChanged));
        [Category("Tachometer")]
        public TachometerExtraSource ExtraSource
        {
            get { return (TachometerExtraSource)GetValue(ExtraSourceProperty); }
            set { SetValue(ExtraSourceProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasKilometerCounterProperty = DependencyProperty.Register(
            "HasKilometerCounter",
            typeof(bool),
            typeof(TachometerGauge),
            new PropertyMetadata(true, OnHasKilometerCounterChanged));
        [Category("Tachometer")]
        public bool HasKilometerCounter
        {
            get { return (bool)GetValue(HasKilometerCounterProperty); }
            set { SetValue(HasKilometerCounterProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty KilometerCounterProperty = DependencyProperty.Register(
            "KilometerCounter",
            typeof(double),
            typeof(TachometerGauge),
            new PropertyMetadata(0.0));
        [Category("Tachometer")]
        public double KilometerCounter
        {
            get { return (double)GetValue(KilometerCounterProperty); }
            set { SetValue(KilometerCounterProperty, value); }
        }

        //---------------------------------------------------------------------
        static TachometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TachometerGauge), new FrameworkPropertyMetadata(typeof(TachometerGauge)));
        }

        //---------------------------------------------------------------------
        public TachometerGauge()
        {
            SetAdditionalIDs(_ids);
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            bool res = base.SetFtdData(e);

            foreach (FtdIdValuePair p in e.Values)
            {
                switch (p.ID)
                {
                    case ZFtdID.ZurueckgelegterGesamtweg:
                        _additionalIDs[p.ID] = KilometerCounter = p.GetValue<float>();
                        if (ExtraSource == TachometerExtraSource.KilometerCounter)
                        {
                            Extra = Math.Round(KilometerCounter * 0.01) * 0.1;
                        }
                        break;
                    case ZFtdID.StreckenMaxGeschwindigkeit:
                        if (Indicator == IndicatorType.TrackMaxSpeed)
                        {
                            IndicatorValue = _additionalIDs[p.ID];
                        }
                        if (ExtraSource == TachometerExtraSource.TrackMaxSpeed)
                        {
                            Extra = _additionalIDs[p.ID];
                        }
                        break;
                    case ZFtdID.AFBSollgeschwindigkeit:
                        if (Indicator == IndicatorType.AFBTargetSpeed)
                        {
                            IndicatorValue = _additionalIDs[p.ID];
                        }
                        if (ExtraSource == TachometerExtraSource.AFBTargetSpeed)
                        {
                            Extra = _additionalIDs[p.ID];
                        }
                        break;
                }
            }

            return res;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _digitalDisplay = Template.FindName("PART_DigitalDisplay", this) as DigitalDisplay;
                OnHasKilometerCounterChanged(HasKilometerCounter);
            }
        }

        //---------------------------------------------------------------------
        public override void DidLoad()
        {
            base.DidLoad();
            IndicatorPos = CalcNeedlePos(IndicatorValue);
        }

        //---------------------------------------------------------------------
        public void UpdateExtra(TachometerExtraSource value)
        {
            switch (value)
            {
                case TachometerExtraSource.None:
                    HasExtra = false;
                    break;
                case TachometerExtraSource.KilometerCounter:
                    HasExtra = true;
                    Extra = Math.Round(KilometerCounter * 0.01) * 0.1;
                    break;
                case TachometerExtraSource.TrackMaxSpeed:
                    HasExtra = true;
                    Extra = _additionalIDs[ZFtdID.StreckenMaxGeschwindigkeit];
                    break;
                case TachometerExtraSource.AFBTargetSpeed:
                    HasExtra = true;
                    Extra = _additionalIDs[ZFtdID.AFBSollgeschwindigkeit];
                    break;
            }
        }

        //---------------------------------------------------------------------
        protected override void OnIndicatorChanged(IndicatorType value)
        {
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
        protected override void OnMaximumChanged(double value)
        {
            base.OnMaximumChanged(value);
            LabelingFrequency = value < 140 ? 1u : 2u;
        }

        //---------------------------------------------------------------------
        private static void OnHasKilometerCounterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as TachometerGauge).OnHasKilometerCounterChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnHasKilometerCounterChanged(bool value)
        {
            if (_digitalDisplay is not null)
            {
                BindingOperations.ClearBinding(_digitalDisplay, DigitalDisplay.ValueProperty);

                Binding b = new(value ? "KilometerCounter" : "Value")
                {
                    Source = this,
                    Mode = BindingMode.OneWay
                };
                BindingOperations.SetBinding(_digitalDisplay, DigitalDisplay.ValueProperty, b);

                UpdateDigitalDisplayMode(value ? DigitalDisplayMode.Tachometer : DigitalDisplayMode.Normal);
            }
        }

        //---------------------------------------------------------------------
        private static void OnExtraSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as TachometerGauge).OnExtraSourceChanged((TachometerExtraSource)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnExtraSourceChanged(TachometerExtraSource value)
        {
            UpdateExtra(value);
        }

        //---------------------------------------------------------------------
        private void UpdateDigitalDisplayMode(DigitalDisplayMode mode)
        {
            _digitalDisplay?.SetValue(DigitalDisplay.ModeProperty, mode);
        }
    }
}
