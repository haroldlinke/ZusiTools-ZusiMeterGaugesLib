using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ZusiMeterGaugesLib.Extensions;

namespace ZusiMeterGaugesLib.Gauges
{
#if false
    public class UpDown : Control
    {
        private const int _interval = 500;

        private DispatcherTimer _timer;
        private bool _upwards;

        public event PlusMinusKnobEventHandler Tick;

        //---------------------------------------------------------------------
        static UpDown()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(UpDown), new FrameworkPropertyMetadata(typeof(UpDown)));
        }

        //---------------------------------------------------------------------
        public UpDown()
        {
            MouseLeftButtonDown += UpDown_MouseLeftButtonDown;
            MouseLeftButtonUp += UpDown_MouseUp;
            MouseRightButtonDown += UpDown_MouseRightButtonDown;
            MouseRightButtonUp += UpDown_MouseUp;
        }

        //---------------------------------------------------------------------
        private void OnTick()
        {
            Tick?.Invoke(this, new PlusMinusKnobEventArgs(_upwards));
        }

        //---------------------------------------------------------------------
        private void Timer_Tick(object sender, EventArgs e)
        {
            OnTick();
        }

        //---------------------------------------------------------------------
        private void UpDown_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }

        //---------------------------------------------------------------------
        private void UpDown_MouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_timer == null)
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
        }

        //---------------------------------------------------------------------
        private void UpDown_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_timer == null)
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
        }
    }
#endif
}
