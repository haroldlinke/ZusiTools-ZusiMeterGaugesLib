using OggPlayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using ZusiFahrpultLib;
using ZusiKlassenLib;
using ZusiKlassenLib.Buchfahrplan;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.TheRailRunner
{
    [TemplatePart(Name = "PART_VolumeDial", Type = typeof(VolumeDial))]
    [DisplayName("Railrunner")]
    public class RailRunner : OperatorControl
    {
        private const int _interval = 750;

        private readonly DispatcherTimer _volTestTimer;
        private readonly Zugverband _zugverband = new();
        private VolumeDial _volDial;
        private bool _loaded;
        private float _value;
        private double _volume = (Math.Exp(0.5) - 1.0) / VolumeDial.SoundK;
        private double _trainLength;

        //---------------------------------------------------------------------
        public override ZFtdID FtdID
        {
            get => ZFtdID.ZurueckgelegterGesamtweg;
            set { }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyCanActivate = DependencyProperty.RegisterReadOnly(
            "CanActivate",
            typeof(bool),
            typeof(RailRunner),
            new PropertyMetadata(false));
        public static readonly DependencyProperty CanActivateProperty = _keyCanActivate.DependencyProperty;
        public bool CanActivate
        {
            get => (bool)GetValue(CanActivateProperty);
            private set => SetValue(_keyCanActivate, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
            "IsActive",
            typeof(bool),
            typeof(RailRunner),
            new PropertyMetadata(false, OnIsActiveChanged));
        [Category("Instrument")]
        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TrainLengthProperty = DependencyProperty.Register(
            "TrainLength",
            typeof(double),
            typeof(RailRunner),
            new PropertyMetadata(0.0, OnTrainLengthChanged));
        [Category("Instrument")]
        public double TrainLength
        {
            get => (double)GetValue(TrainLengthProperty);
            set => SetValue(TrainLengthProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty VolumeProperty = DependencyProperty.Register(
            "Volume",
            typeof(double),
            typeof(RailRunner),
            new PropertyMetadata(0.5, OnVolumeChanged));
        [Category("Instrument")]
        public double Volume
        {
            get => (double)GetValue(VolumeProperty);
            set => SetValue(VolumeProperty, value);
        }

        public event EventHandler Activated;
        public event EventHandler Expired;
        public event EventHandler VolumeChanged;

        //---------------------------------------------------------------------
        static RailRunner()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(RailRunner), new FrameworkPropertyMetadata(typeof(RailRunner)));
        }

        //---------------------------------------------------------------------
        public RailRunner()
        {
            _volTestTimer = new DispatcherTimer
            {
                Interval = new TimeSpan(_interval.MillisecondsToTicks())
            };
            _volTestTimer.Tick += VolTestTimer_Tick;

            Loaded += (s, e) => _loaded = true;
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return new ZFtdID[] { ZFtdID.StatusZugverband };
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZProgID> GetProgIDs()
        {
            if (Zusi.SimVersion < 0x0003000400030007L)
            {
                return new ZProgID[] { ZProgID.Buchfahrplan };
            }
            else
            {
                return base.GetProgIDs();
            }
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _volDial = Template.FindName("PART_VolumeDial", this) as VolumeDial;
                // 8.0.8: Probeton nur, wenn der Anwender die Lautstaerke am Regler aendert
                _volDial.UserValueChanged += (s, e) =>
                {
                    _volTestTimer.Stop();
                    _volTestTimer.Start();
                };
                _volDial.PushedChanged += (s, e) =>
                {
                    if (e.Pushed)
                    {
                        IsActive = !IsActive;
                    }
                };
            }

            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);
        }

        //---------------------------------------------------------------------
        public override void ResetValue()
        {
            base.ResetValue();

            IsActive = false;
            _trainLength = 0;
            TrainLength = 0;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID)
                {
                    if (IsActive)
                    {
                        double v = p.GetValue<float>();
                        double r = v - _value;
                        if (r >= _trainLength)
                        {
                            IsActive = false;
                            OnExpired();
                        }
                        else
                        {
                            TrainLength = _trainLength - r;
                        }
                    }
                    else
                    {
                        _value = p.GetValue<float>();
                    }
                }
                else if (p.ID == ZFtdID.StatusZugverband)
                {
                    _zugverband.Update(p.GetValue<Zugverband>());
                    TrainLength = _trainLength = _zugverband.Fahrzeuge.Sum((f) => f.Length);
                }
            }

            return false;
        }

        //---------------------------------------------------------------------
        public override void SetProgData(ProgDataReceivedEventArgs e)
        {
            foreach (ProgIdValuePair p in e.Values)
            {
                if (p.ID == ZProgID.Buchfahrplan && p.Value is Buchfahrplan bfp)
                {
                    TrainLength = _trainLength = bfp.Length;
                }
            }
        }

        //---------------------------------------------------------------------
        private void OnActivated()
        {
            Activated?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void OnExpired()
        {
            PlaySound();
            Expired?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as RailRunner).OnIsActiveChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnIsActiveChanged(bool value)
        {
            if (value)
            {
                OnActivated();
            }
            else
            {
                TrainLength = _trainLength;
            }
            AppHelper.BringZusiToFront();
        }

        //---------------------------------------------------------------------
        private static void OnTrainLengthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as RailRunner).OnTrainLengthChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnTrainLengthChanged(double value)
        {
            CanActivate = value > 0.0;
        }

        //---------------------------------------------------------------------
        private static void OnVolumeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as RailRunner).OnVolumeChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnVolumeChanged(double value)
        {
            _volume = (Math.Exp(value) - 1.0) / VolumeDial.SoundK;

            // 8.0.8: kein Probeton mehr hier: die Lautstaerke wird auch beim Laden des Layouts,
            // in der Layoutvorschau und aus den Einstellungen gesetzt (Ton beim Programmstart)
            if (_loaded)
            {
                VolumeChanged?.Invoke(this, EventArgs.Empty);
                OnDirty();
            }
        }

        //---------------------------------------------------------------------
        private void VolTestTimer_Tick(object sender, EventArgs e)
        {
            _volTestTimer.Stop();
            PlaySound();
        }

        //---------------------------------------------------------------------
        private void PlaySound()
        {
            try
            {
                OggSoundPlayer.PlaySound(new MemoryStream(Properties.Resources.rr_meep), _volume, OggSoundPlayer.CUTOFF_FREQ_OFF, true);
            }
            catch { }
        }
    }
}
