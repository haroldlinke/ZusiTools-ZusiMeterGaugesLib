using log4net;
using NAudio.Wave;
using OggPlayer;
using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using ZusiKlassenLib;
using ZusiMeterGaugesLib.TheRailRunner;

namespace ZusiMeterGaugesLib.Gauges
{
    public class SoundedMelderSifa : ControlLamp
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(SoundedMelderSifa));

        private VolumeDial _volDial;
        private readonly string _sifaPath;
        private readonly WaveFileReader _sifaReader;
        private double _volume = (Math.Exp(0.5) - 1.0) / VolumeDial.SoundK;
        private bool _loaded;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty VolumeProperty = DependencyProperty.Register(
            "Volume",
            typeof(double),
            typeof(SoundedMelderSifa),
            new PropertyMetadata(0.5, OnVolumeChanged));
        [Category("Instrument")]
        public double Volume
        {
            get { return (double)GetValue(VolumeProperty); }
            set { SetValue(VolumeProperty, value); }
        }

        public event EventHandler VolumeChanged;

        //---------------------------------------------------------------------
        static SoundedMelderSifa()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SoundedMelderSifa), new FrameworkPropertyMetadata(typeof(SoundedMelderSifa)));
            OnProperty.AddOwner(typeof(SoundedMelderSifa), new PropertyMetadata(false, OnOnChanged));
        }

        //---------------------------------------------------------------------
        public SoundedMelderSifa()
        {
            // Sifa-Sound finden
            _sifaPath = $"{Zusi.DataPath[DataPathType.Official]}RollingStock\\Deutschland\\Gemeinsame_Daten\\Generische_Sounds\\Sifa\\Sifa.wav";
            if (File.Exists(_sifaPath))
            {
                try
                {
                    _sifaReader = new(_sifaPath);
                }
                catch { }
            }

            Loaded += (s, e) => _loaded = true;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _volDial = Template.FindName("PART_VolumeDial", this) as VolumeDial;
                _volDial.PushedChanged += VolDial_PushedChanged;
            }
        }

        //---------------------------------------------------------------------
        private static void OnOnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as SoundedMelderSifa)?.OnOnChanged((bool?)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnOnChanged(bool? value)
        {
            try
            {
                if (value == true)
                {
                    OggSoundPlayer.PlaySoundLoop(new LoopStream(_sifaReader), _volume, OggSoundPlayer.CUTOFF_FREQ_OFF);
                }
                else
                {
                    OggSoundPlayer.StopSoundLoop();
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex.Message);
            }
        }

        //---------------------------------------------------------------------
        private static void OnVolumeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as SoundedMelderSifa).OnVolumeChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnVolumeChanged(double value)
        {
            _volume = (Math.Exp(value) - 1.0) / VolumeDial.SoundK;

            if (_loaded)
            {
                OggSoundPlayer.SetVolume((float)_volume);
                VolumeChanged?.Invoke(this, EventArgs.Empty);
                OnDirty();
            }
        }

        //---------------------------------------------------------------------
        private void VolDial_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed)
            {
                _volDial.IsLit = !_volDial.IsLit;

                try
                {
                    if (_volDial.IsLit)
                    {
                        OggSoundPlayer.PlaySoundLoop(new LoopStream(_sifaReader), _volume, OggSoundPlayer.CUTOFF_FREQ_OFF);
                    }
                    else
                    {
                        OggSoundPlayer.StopSoundLoop();
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex.Message);
                }
            }
        }
    }
}
