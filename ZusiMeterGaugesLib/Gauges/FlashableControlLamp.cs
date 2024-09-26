using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Extensions;

namespace ZusiMeterGaugesLib.Gauges
{
#if false
    public class FlashableControlLamp : ControlLamp
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private bool _flashState;
        private bool _flashing;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FlashingProperty = DependencyProperty.Register(
            "Flashing",
            typeof(bool),
            typeof(ControlLamp),
            new PropertyMetadata(false, OnFlashingChanged));
        [Category("ControlLamp")]
        public bool Flashing
        {
            get { return (bool)GetValue(FlashingProperty); }
            set { SetValue(FlashingProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FlashIntervalProperty = DependencyProperty.Register(
            "FlashInterval",
            typeof(int),
            typeof(ControlLamp),
            new PropertyMetadata(500));
        [Category("ControlLamp")]
        public int FlashInterval
        {
            get { return (int)GetValue(FlashIntervalProperty); }
            set { SetValue(FlashIntervalProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLightOn = DependencyProperty.RegisterReadOnly(
            "LightOn",
            typeof(bool),
            typeof(ControlLamp),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LightOnProperty = _keyLightOn.DependencyProperty;
        public bool LightOn
        {
            get { return (bool)GetValue(LightOnProperty); }
            private set { SetValue(_keyLightOn, value); }
        }

        public FlashableControlLamp()
        {
            _timer.Interval = new TimeSpan(FlashInterval.MillisecondsToTicks());
            _timer.Tick += FlashTimer_Tick;
        }

        //---------------------------------------------------------------------
        private static void OnOnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as FlashableControlLamp).OnOnChanged((bool?)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnOnChanged(bool? on)
        {
            if (!(on == true))
            {
                StopFlashing();
            }
            LightOn = on == true;
        }

        //---------------------------------------------------------------------
        private static void OnFlashingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as FlashableControlLamp).OnStatusChanged((bool)e.NewValue ? StatusMelder.Flashing : StatusMelder.Unknown);
        }

        //---------------------------------------------------------------------
        private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as FlashableControlLamp).OnStatusChanged((StatusMelder)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnStatusChanged(StatusMelder status)
        {
            switch (status)
            {
                case StatusMelder.Unknown:
                case StatusMelder.On:
                    CanOn = true;
                    StopFlashing();
                    break;
                case StatusMelder.Off:
                    CanOn = false;
                    StopFlashing();
                    break;
                case StatusMelder.Flashing:
                    CanOn = true;
                    StartFlashing();
                    break;
            }
        }

        //---------------------------------------------------------------------
        private void StartFlashing()
        {
            if (!_flashing)
            {
                LightOn = _flashState = true;
                _timer.Start();
                _flashing = true;
            if (_dependentLamp != null)
                {
                    _dependentLamp.LightOn = false;
                }
            }
        }

        //---------------------------------------------------------------------
        private void StopFlashing()
        {
            if (_flashing)
            {
                _timer.Stop();
                _flashing = false;
            if (_dependentLamp != null)
                {
                    _dependentLamp.LightOn = false;
                }
            }
        }

        //---------------------------------------------------------------------
        private void FlashTimer_Tick(object sender, EventArgs e)
        {
            _flashState = !_flashState;
            LightOn = _flashState;
            if (_dependentLamp != null)
            {
                _dependentLamp.LightOn = !_flashState;
            }
        }
    }
#endif
}
