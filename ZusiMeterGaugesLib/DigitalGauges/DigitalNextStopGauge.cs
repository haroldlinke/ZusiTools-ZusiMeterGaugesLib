using log4net;
using OggPlayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using ZusiFahrpultLib;
using ZusiKlassenLib;
using ZusiKlassenLib.Buchfahrplan;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Gimmicks;
using ZusiMeterGaugesLib.TheRailRunner;

namespace ZusiMeterGaugesLib.DigitalGauges
{
    public class DigitalNextStopGauge : Gauge
    {
        static class PrivateUtils
        {
            public static bool IsStop(FplZeile z)
            {
                return IsValidTime(z.Ankunft) && IsValidTime(z.Abfahrt);
            }

            private static bool IsValidTime(FplZeit time)
            {
                return time is not null && time.Time.HasValue && time.FplEintrag != FplEintrag.Helper;
            }
        }

        private const int _interval = 750;

        private static readonly ILog _log = LogManager.GetLogger(typeof(DigitalNextStopGauge));

        private readonly Morse _morse = new();
        private readonly List<FplZeile> _lines = new();
        private List<FplZeile> _allLines;
        private double _coveredTrack;
        private double _volume = (Math.Exp(0.5) - 1.0) / VolumeDial.SoundK;
        private readonly DispatcherTimer _volTestTimer;
        private bool _loaded;
        private readonly byte[] _gongBuffer;
        private double _halfTrainLength;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsAlertProperty = DependencyProperty.Register(
            "IsAlert",
            typeof(bool),
            typeof(DigitalNextStopGauge),
            new PropertyMetadata(false));
        public bool IsAlert
        {
            get => (bool)GetValue(IsAlertProperty);
            set => SetValue(IsAlertProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsGegengleisProperty = DependencyProperty.Register(
            "IsGegengleis",
            typeof(bool),
            typeof(DigitalNextStopGauge),
            new PropertyMetadata(false, OnIsGegengleisChanged));
        public bool IsGegengleis
        {
            get => (bool)GetValue(IsGegengleisProperty);
            set => SetValue(IsGegengleisProperty, value);
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _nextStopKey = DependencyProperty.RegisterReadOnly(
            "NextStop",
            typeof(string),
            typeof(DigitalNextStopGauge),
            new PropertyMetadata("Kein Halt"));
        public static readonly DependencyProperty NextStopProperty = _nextStopKey.DependencyProperty;
        public string NextStop
        {
            get => (string)GetValue(NextStopProperty);
            private set => SetValue(_nextStopKey, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SetupVolumeProperty = DependencyProperty.Register(
            "SetupVolume",
            typeof(bool),
            typeof(DigitalNextStopGauge),
            new PropertyMetadata(false));
        [Category("Instrument")]
        public bool SetupVolume
        {
            get { return (bool)GetValue(SetupVolumeProperty); }
            set { SetValue(SetupVolumeProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty VolumeProperty = DependencyProperty.Register(
            "Volume",
            typeof(double),
            typeof(DigitalNextStopGauge),
            new PropertyMetadata(0.5, OnVolumeChanged));
        [Category("Instrument")]
        public double Volume
        {
            get { return (double)GetValue(VolumeProperty); }
            set { SetValue(VolumeProperty, value); }
        }

        public event EventHandler VolumeChanged;

        //---------------------------------------------------------------------
        static DigitalNextStopGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DigitalNextStopGauge), new FrameworkPropertyMetadata(typeof(DigitalNextStopGauge)));
        }

        //---------------------------------------------------------------------
        public DigitalNextStopGauge()
        {
            Value = double.PositiveInfinity;

            _morse.BpM = 20;
            _morse.AppendText("cq");

            Binding b = new("Edge");
            b.Source = _morse;
            b.Mode = BindingMode.OneWay;
            BindingOperations.SetBinding(this, IsAlertProperty, b);

            // Gong finden
            string gongPath = $"{Zusi.InfrastructureDataPath}ZusiDisplay\\Rahmenansagen\\Gong.ogg";
            if (File.Exists(gongPath))
            {
                try
                {
                    using FileStream fs = new(gongPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    _gongBuffer = new byte[fs.Length];
                    fs.Read(_gongBuffer, 0, (int)fs.Length);
                }
                catch { }
            }

            _volTestTimer = new DispatcherTimer
            {
                Interval = new TimeSpan(_interval.MillisecondsToTicks())
            };
            _volTestTimer.Tick += VolTestTimer_Tick;

            Loaded += (s, e) => _loaded = true;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            // 8.0.8: Probeton nur, wenn der Anwender die Lautstaerke am Regler aendert
            if (Template?.FindName("PART_VolumeDial", this) is VolumeDial volDial)
            {
                volDial.UserValueChanged += (s, e) =>
                {
                    _volTestTimer.Stop();
                    _volTestTimer.Start();
                };
            }
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return new ZFtdID[] { ZFtdID.StatusZugverband };
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZProgID> GetProgIDs()
        {
            return new ZProgID[] { ZProgID.Buchfahrplan };
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            var data = (from FtdIdValuePair p in e.Values
                        where p.ID == ZFtdID.StatusZugverband
                        select p).FirstOrDefault();
            if (data is not null)
            {
                EvaluateZugverband(data.GetValue<Zugverband>());
            }

            data = (from FtdIdValuePair p in e.Values
                    where p.ID == FtdID
                    select p).FirstOrDefault();
            if (data is not null)
            {
                _coveredTrack = data.GetValue<double>();
                ObtainNextStop();
                return true;
            }

            return false;
        }

        //---------------------------------------------------------------------
        public override void SetProgData(ProgDataReceivedEventArgs e)
        {
            if ((from ProgIdValuePair p in e.Values
                 where p.ID == ZProgID.Buchfahrplan
                 select p.Value).FirstOrDefault() is Buchfahrplan bfpl)
            {
                _allLines?.Clear();
                _allLines = bfpl.FplZeilen;
                UpdateLines(IsGegengleis);
            }
        }

        //---------------------------------------------------------------------
        private static void OnIsGegengleisChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as DigitalNextStopGauge)?.UpdateLines((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private static void OnVolumeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as DigitalNextStopGauge).OnVolumeChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnVolumeChanged(double value)
        {
            _volume = (Math.Exp(value) - 1.0) / VolumeDial.SoundK;

            // 8.0.8: kein Probeton mehr hier (Lautstaerke wird auch beim Laden/aus den Einstellungen gesetzt)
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
            Gong();
        }

        //---------------------------------------------------------------------
        private void EvaluateZugverband(Zugverband zug)
        {
            float len = zug.Fahrzeuge.Sum((f) => f.Length) * 0.5f;
            if (len != _halfTrainLength)
            {
                _halfTrainLength = len;
                ObtainNextStop();
            }
        }

        //---------------------------------------------------------------------
        private void Gong()
        {
            if (_gongBuffer is not null)
            {
                try
                {
                    OggSoundPlayer.PlaySound(new MemoryStream(_gongBuffer), _volume, OggSoundPlayer.CUTOFF_FREQ_OFF, true);
                }
                catch (Exception ex)
                {
                    _log.Error(ex.Message);
                }
            }
        }

        //---------------------------------------------------------------------
        private void ObtainNextStop()
        {
            string stopName = string.Empty;
            double distance = double.NaN;

            for (int i = 0; i < (_lines.Count - 1); i++)
            {
                FplZeile z1 = _lines[i];
                double d1 = z1.Laufweg - _coveredTrack;
                if (d1 <= _halfTrainLength && d1 >= -_halfTrainLength)
                {
                    stopName = z1.Name?.Text;
                    distance = 0;
                    break;
                }
                else
                {
                    FplZeile z2 = _lines[i + 1];
                    double d2 = z2.Laufweg - _coveredTrack;

                    if ((d1 * d2) < 0)
                    {
                        stopName = z2.Name?.Text;
                        distance = z2.Laufweg - _coveredTrack;
                        break;
                    }
                }
            }

            if (double.IsNaN(distance))
            {
                NextStop = "Kein Halt";
                Value = double.PositiveInfinity;
            }
            else
            {
                NextStop = stopName;

                if (double.IsPositiveInfinity(Value) && distance <= 1500)
                {
                    _morse.Send();
                    Gong();
                }
                Value = distance <= 1500 ? distance + _halfTrainLength : double.PositiveInfinity;
            }
        }

        //---------------------------------------------------------------------
        private void UpdateLines(bool gegengleis)
        {
            if (_allLines is not null)
            {
                _lines.Clear();

                if (gegengleis)
                {
                    _lines.AddRange(from FplZeile z in _allLines
                                    where z.RglGgl != FplRglGgl.Regular && PrivateUtils.IsStop(z)
                                    select z);
                }
                else
                {
                    _lines.AddRange(from FplZeile z in _allLines
                                    where z.RglGgl != FplRglGgl.Wrong && PrivateUtils.IsStop(z)
                                    select z);
                }
            }
        }
    }
}
