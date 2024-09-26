using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ZusiMeterGaugesLib.Extensions;

namespace ZusiMeterGaugesLib.Gauges
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class PlusMinusKnobEventArgs : EventArgs
    {
        public bool Upwards { get; private set; }

        public PlusMinusKnobEventArgs(bool upwards)
        {
            Upwards = upwards;
        }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public delegate void PlusMinusKnobEventHandler(object sender, PlusMinusKnobEventArgs e);

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class PlusMinusKnob : Knob
    {
        private const int _interval = 500;

        private DispatcherTimer _timer;
        private bool _upwards;
        private bool _startTimer = true;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty EnableMouseWheelProperty = DependencyProperty.Register(
            "EnableMouseWheel",
            typeof(bool),
            typeof(PlusMinusKnob),
            new PropertyMetadata(false, OnEnableMouseWheel));
        public bool EnableMouseWheel
        {
            get { return (bool)GetValue(EnableMouseWheelProperty); }
            set { SetValue(EnableMouseWheelProperty, value); }
        }

        public event PlusMinusKnobEventHandler Tick;

        //---------------------------------------------------------------------
        static PlusMinusKnob()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PlusMinusKnob), new FrameworkPropertyMetadata(typeof(PlusMinusKnob)));
        }

        //---------------------------------------------------------------------
        public PlusMinusKnob()
        {
            for (int i = -1; i < 2; i++)
            {
                Notches.Add(new Notch() { Position = i * 45, IsLit = i != 0 });
            }
            SelectedNotch = 1;

            MouseLeftButtonUp += Knob_MouseButtonUp;
            MouseRightButtonUp += Knob_MouseButtonUp;
        }

        //---------------------------------------------------------------------
        private void Timer_Tick(object sender, EventArgs e)
        {
            OnTick();
        }

        //---------------------------------------------------------------------
        protected override void LeftButtonDown()
        {
            if (_timer is null && _startTimer)
            {
                _timer = new DispatcherTimer
                {
                    Interval = new TimeSpan(_interval.MillisecondsToTicks())
                };
                _timer.Tick += Timer_Tick;
                _upwards = false;
                _timer.Start();
                OnTick();
            }
            else
            {
                _upwards = false;
                OnTick();
            }
            SelectedNotch = 0;
            _startTimer = true;
        }

        //---------------------------------------------------------------------
        protected override void RightButtonDown()
        {
            if (_timer is null && _startTimer)
            {
                _timer = new DispatcherTimer
                {
                    Interval = new TimeSpan(_interval.MillisecondsToTicks())
                };
                _timer.Tick += Timer_Tick;
                _upwards = true;
                _timer.Start();
                OnTick();
            }
            else
            {
                _upwards = true;
                OnTick();
            }
            SelectedNotch = 2;
            _startTimer = true;
        }

        //---------------------------------------------------------------------
        private void OnTick()
        {
            Tick?.Invoke(this, new PlusMinusKnobEventArgs(_upwards));
        }

        //---------------------------------------------------------------------
        private void Knob_MouseButtonUp(object sender, MouseButtonEventArgs e)
        {
            _timer?.Stop();
            _timer = null;
            SelectedNotch = 1;
        }

        //---------------------------------------------------------------------
        private static void OnEnableMouseWheel(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as PlusMinusKnob).OnEnableMouseWheel((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnEnableMouseWheel(bool value)
        {
            if (value)
            {
                MouseWheel += PlusMinusKnob_MouseWheel;
            }
            else
            {
                MouseWheel -= PlusMinusKnob_MouseWheel;
            }
        }

        //---------------------------------------------------------------------
        private void PlusMinusKnob_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta < 0)
            {
                _startTimer = false;
                LeftButtonDown();
            }
            else if (e.Delta > 0)
            {
                _startTimer = false;
                RightButtonDown();
            }

            e.Handled = true;
        }
    }
}
