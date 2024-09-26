using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalFahrschalter.xaml
    /// </summary>
    public partial class DigitalFahrschalter : DigitalGaugeControlBase
    {
        private const int _settingsInterval = 1500;

        private readonly DispatcherTimer _timerSettings;
        private bool _longPress;
        private int _settingsMode;


        private bool IsSettingsMode
        {
            get { return device.IsSettingsMode; }
            set { device.IsSettingsMode = value; }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(double),
            typeof(DigitalFahrschalter),
            new PropertyMetadata(8.0));
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        //---------------------------------------------------------------------
        public DigitalFahrschalter()
        {
            InitializeComponent();

            _timerSettings = new DispatcherTimer
            {
                Interval = new TimeSpan(_settingsInterval.MillisecondsToTicks())
            };
            _timerSettings.Tick += TimerSettings_Timeout;

            MouseWheel += DigitalFahrschalter_MouseWheel;
        }

        //---------------------------------------------------------------------
        private void DigitalFahrschalter_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (IsSettingsMode)
            {
                device.ChangeSetting(e.Delta > 0);
                e.Handled = true;
            }
        }

        //---------------------------------------------------------------------
        private void PB_Settings_StatusChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed)
            {
                _timerSettings.Start();
            }
            else
            {
                if (!_longPress)
                {
                    _timerSettings.Stop();
                    device.ChangeSetting(true);
                }
                _longPress = false;
            }
        }

        //---------------------------------------------------------------------
        private void PB_Minus_StatusChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed && IsSettingsMode)
            {
                device.ChangeSetting(false);
            }
        }

        //---------------------------------------------------------------------
        private void TimerSettings_Timeout(object sender, EventArgs e)
        {
            _timerSettings.Stop();

            _settingsMode = (++_settingsMode % 3);
            switch (_settingsMode)
            {
                case 0:
                    IsSettingsMode = false;
                    break;
                case 1:
                    IsSettingsMode = true;
                    break;
                case 2:
                    device.SetSettingsModeNeutral();
                    break;
            }

            _longPress = true;
        }
    }
}
