using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Timers;
using System.Windows;
using System.Windows.Input;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.DigitalGauges
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class DigitalGauge : Gauge
    {
        private uint _curIndex;
        private Action _switchUnit;
        private readonly Timer _timerUnitSwitch = new(2000);
        private bool _unitSwitchEnabled = true;
        private Action _pendingAction;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty AltIDsProperty = DependencyProperty.Register(
            "AltIDs",
            typeof(ObservableCollection<ZFtdID>),
            typeof(DigitalGauge),
            new PropertyMetadata(null));
        [Category("Instrument")]
        public ObservableCollection<ZFtdID> AltIDs
        {
            get { return (ObservableCollection<ZFtdID>)GetValue(AltIDsProperty); }
            set { SetValue(AltIDsProperty, value); }
        }

        //---------------------------------------------------------------------
        static DigitalGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DigitalGauge), new FrameworkPropertyMetadata(typeof(DigitalGauge)));
            UnitProperty.AddOwner(typeof(DigitalGauge), new FrameworkPropertyMetadata(OnUnitChanged));
        }

        //---------------------------------------------------------------------
        public DigitalGauge()
        {
            ObservableCollection<ZFtdID> altIDs = new();
            altIDs.CollectionChanged += (s, e) =>
            {
                SetAdditionalIDs(AltIDs);
            };
            SetValue(AltIDsProperty, altIDs);

            MouseLeftButtonDown += DigitalGauge_MouseLeftButtonDown;

            _timerUnitSwitch.AutoReset = false;
            _timerUnitSwitch.Elapsed += TimerUnitSwitch_Elapsed;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            bool res = base.SetFtdData(e);
            _switchUnit?.Invoke();
            return res;
        }

        //---------------------------------------------------------------------
        private void DigitalGauge_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_additionalIDs.Count == 2)
            {
                _curIndex = (_curIndex + 1) & 1;
                FtdID = _additionalIDs.Keys.ElementAt((int)_curIndex);
                Value = _additionalIDs[_additionalIDs.Keys.ElementAt((int)_curIndex)];
                IsSteuerwagen = _curIndex == 1;
            }
        }

        //---------------------------------------------------------------------
        private void TimerUnitSwitch_Elapsed(object sender, ElapsedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                _pendingAction?.Invoke();
                _pendingAction = null;
                _unitSwitchEnabled = true;
            });
        }

        //---------------------------------------------------------------------
        private static void OnUnitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as DigitalGauge)?.OnUnitChanged((MeasuringUnit)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnUnitChanged(MeasuringUnit value)
        {
            if (value == MeasuringUnit.Kraft || value == MeasuringUnit.Kraftx1000)
            {
                _switchUnit = new Action(() => SwitchUnit());
            }
        }

        //---------------------------------------------------------------------
        private void SwitchDisplayToKiloNewton()
        {
            NumDecimals = 2;
            DialScale = 1000;
            Unit = MeasuringUnit.Kraftx1000;
        }

        //---------------------------------------------------------------------
        private void SwitchDisplayToNewton()
        {
            NumDecimals = 0;
            DialScale = 1;
            Unit = MeasuringUnit.Kraft;
        }

        //---------------------------------------------------------------------
        private void SwitchUnit()
        {
            if (Math.Abs(Value) < 1000)
            {
                if (DialScale == 1000)
                {
                    if (_unitSwitchEnabled)
                    {
                        SwitchDisplayToNewton();
                        _unitSwitchEnabled = false;
                        _timerUnitSwitch.Start();
                    }
                    else
                    {
                        _pendingAction = new Action(() => SwitchDisplayToNewton());
                    }
                }
            }
            else
            {
                if (DialScale == 1)
                {
                    if (_unitSwitchEnabled)
                    {
                        SwitchDisplayToKiloNewton();
                        _unitSwitchEnabled = false;
                        _timerUnitSwitch.Start();
                    }
                }
                else
                {
                    _pendingAction = new Action(() => SwitchDisplayToKiloNewton());
                }
            }
        }
    }
}
