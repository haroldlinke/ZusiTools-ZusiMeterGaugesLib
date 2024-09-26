using System;
using System.Windows;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    public class FahrschalterGauge : FahrstufenGauge
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasFastBrakeProperty = DependencyProperty.Register(
            "HasFastBrake",
            typeof(bool),
            typeof(FahrschalterGauge),
            new PropertyMetadata(true));
        public bool HasFastBrake
        {
            get { return (bool)GetValue(HasFastBrakeProperty); }
            set { SetValue(HasFastBrakeProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeutralProperty = DependencyProperty.Register(
            "Neutral",
            typeof(double),
            typeof(FahrschalterGauge),
            new PropertyMetadata(8.0, OnNeutralChanged, OnCoerceNeutral));
        public double Neutral
        {
            get { return (double)GetValue(NeutralProperty); }
            set { SetValue(NeutralProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsSettingsModeProperty = DependencyProperty.Register(
            "IsSettingsMode",
            typeof(bool),
            typeof(FahrschalterGauge),
            new PropertyMetadata(false, OnIsSettingsModeChanged));
        public bool IsSettingsMode
        {
            get { return (bool)GetValue(IsSettingsModeProperty); }
            set { SetValue(IsSettingsModeProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyState = DependencyProperty.RegisterReadOnly(
            "State",
            typeof(DriveLeverState),
            typeof(FahrschalterGauge),
            new PropertyMetadata(DriveLeverState.Neutral));
        public static readonly DependencyProperty StateProperty = _keyState.DependencyProperty;
        public DriveLeverState State
        {
            get { return (DriveLeverState)GetValue(StateProperty); }
            private set { SetValue(_keyState, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyValueString = DependencyProperty.RegisterReadOnly(
            "ValueString",
            typeof(string),
            typeof(FahrschalterGauge),
            new PropertyMetadata(null));
        public static readonly DependencyProperty ValueStringProperty = _keyValueString.DependencyProperty;
        public string ValueString
        {
            get { return (string)GetValue(ValueStringProperty); }
            private set { SetValue(_keyValueString, value); }
        }

        //---------------------------------------------------------------------
        static FahrschalterGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FahrschalterGauge), new FrameworkPropertyMetadata(typeof(FahrschalterGauge)));
        }

        //---------------------------------------------------------------------
        public void ChangeSetting(bool increase)
        {
            if (State == DriveLeverState.SettingMaximum)
            {
                if (increase)
                {
                    if (Maximum < 100)
                    {
                        Maximum++;
                    }
                }
                else
                {
                    if (Maximum > 2)
                    {
                        Maximum--;
                    }
                }
            }
            else if (State == DriveLeverState.SettingNeutral)
            {
                if (increase)
                {
                    if (Neutral < (Maximum - 1))
                    {
                        Neutral++;
                    }
                }
                else
                {
                    if (Neutral > 1)
                    {
                        Neutral--;
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        public void SetSettingsModeNeutral()
        {
            if (IsSettingsMode)
            {
                State = DriveLeverState.SettingNeutral;
                ValueString = Neutral.ToString();
            }
        }

        //---------------------------------------------------------------------
        protected override double CalcNeedlePos(double value)
        {
            double r = 0.0;

            if (State == DriveLeverState.EmergencyBrake || State == DriveLeverState.Brake)
            {
                double n = Neutral - 1;
                r = value / n;
            }
            else if (State == DriveLeverState.Drive)
            {
                double n = Neutral + 1;
                r = (value - n) / (Maximum - n);
            }

            r = Math.Max(0.0, Math.Min(1.0, r));
            return (ActualWidth - 27) * r + 4.5;
        }

        //---------------------------------------------------------------------
        protected override void OnMaximumChanged(double value)
        {
            base.OnMaximumChanged(value);
            if (State == DriveLeverState.SettingMaximum)
            {
                ValueString = value.ToString();

                if (Neutral > Maximum)
                    Neutral = Maximum;
            }
        }

        //---------------------------------------------------------------------
        protected override void OnValueChanged(double oldValue, double newValue)
        {
            if (!IsSettingsMode)
            {
                string vs = null;

                if (HasFastBrake && newValue == 0.0)
                {
                    State = DriveLeverState.EmergencyBrake;
                }
                else if (newValue < Neutral)
                {
                    State = DriveLeverState.Brake;
                }
                else if (newValue == Neutral)
                {
                    State = DriveLeverState.Neutral;
                    vs = "N";
                }
                else
                {
                    State = DriveLeverState.Drive;
                }

                ValueString = vs;
            }

            base.OnValueChanged(oldValue, newValue);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceNeutral(DependencyObject d, object baseValue)
        {
            return (d as FahrschalterGauge).OnCoerceNeutral((double)baseValue);
        }

        //---------------------------------------------------------------------
        private double OnCoerceNeutral(double baseValue)
        {
            return Math.Max(0.0, Math.Min(Maximum, baseValue));
        }

        //---------------------------------------------------------------------
        private static void OnNeutralChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as FahrschalterGauge).OnNeutralChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnNeutralChanged(double value)
        {
            if (State == DriveLeverState.SettingNeutral)
            {
                ValueString = value.ToString();
            }
        }

        //---------------------------------------------------------------------
        private static void OnIsSettingsModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as FahrschalterGauge).OnIsSettingsModeChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnIsSettingsModeChanged(bool value)
        {
            if (value)
            {
                State = DriveLeverState.SettingMaximum;
                ValueString = Maximum.ToString();
            }
            else
            {
                OnValueChanged(Value, Value);
            }
        }
    }
}
