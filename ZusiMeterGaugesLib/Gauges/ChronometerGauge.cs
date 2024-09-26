using Sovoma;
using System;
using System.ComponentModel;
using System.Timers;
using System.Windows;
using System.Windows.Media;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Uhr")]
    public class ChronometerGauge : Gauge
    {
        /*
         * Patek Philippe       Pateck Fielipp
         * A.Lange & Söhne      A.Kurze & Enkel
         * Greubel Forsey       Groibel Forsei
         * Rolex                Rollecks
         * Audemars Pig         Odemas Pigee
         * Cartier              Kartjee
         * Glashütte Original   Glaslaube Kopie
         * Roger Dubuis         Roschee Dübys
         *                      Fielipp Düfuhr
         * Aerowatch            Ärohwatsch
         * Bell & Ross          Hund & Pferd
         * Blancpain            Blangpehn
         * Chopard              Schoppart
         * Edox                 Edocks
         * Junghans             Altpaul
         * Maurice Lacroix      Moriess Lakroa
         */

        private static readonly string[] _gaugeNameParodies =
        {
            "Pateck Fielipp",
            "A.Kurze & Enkel",
            "Groibel Forsei",
            "Brägätt",
            "Rohlecks",
            "Odemahr Pigätt",
            "Wascherong Konstantin",
            "Kahtjee",
            "Glaslaube Kopie",
            "Roschee Dübys",
            "Fielipp Düfuhr",
            "Ärohwatsch",
            "Hund & Pferd",
            "Blangpehn",
            "Schoppart",
            "Edocks",
            "Altpaul",
            "Moriess Lakroa"
        };

        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.LM_Uhrzeit,
            ZFtdID.Datum
        };

        private readonly Timer _realtimeTimer = new(1000);
        private bool _showRealtime = true;

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyNeedlePosHour = DependencyProperty.RegisterReadOnly(
            "NeedlePosHour",
            typeof(double),
            typeof(ChronometerGauge),
            new PropertyMetadata(0.0));
        public static readonly DependencyProperty NeedlePosHourProperty = _keyNeedlePosHour.DependencyProperty;
        public double NeedlePosHour
        {
            get { return (double)GetValue(NeedlePosHourProperty); }
            private set { SetValue(_keyNeedlePosHour, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyNeedlePosMinute = DependencyProperty.RegisterReadOnly(
            "NeedlePosMinute",
            typeof(double),
            typeof(ChronometerGauge),
            new PropertyMetadata(0.0));
        public static readonly DependencyProperty NeedlePosMinuteProperty = _keyNeedlePosMinute.DependencyProperty;
        public double NeedlePosMinute
        {
            get { return (double)GetValue(NeedlePosMinuteProperty); }
            private set { SetValue(_keyNeedlePosMinute, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeedleColorHourProperty = DependencyProperty.Register(
            "NeedleColorHour",
            typeof(Brush),
            typeof(ChronometerGauge),
            new PropertyMetadata(Brushes.Black));
        public Brush NeedleColorHour
        {
            get { return (Brush)GetValue(NeedleColorHourProperty); }
            set { SetValue(NeedleColorHourProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeedleColorMinuteProperty = DependencyProperty.Register(
            "NeedleColorMinute",
            typeof(Brush),
            typeof(ChronometerGauge),
            new PropertyMetadata(Brushes.Black));
        public Brush NeedleColorMinute
        {
            get { return (Brush)GetValue(NeedleColorMinuteProperty); }
            set { SetValue(NeedleColorMinuteProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HourProperty = DependencyProperty.Register(
            "Hour",
            typeof(double),
            typeof(ChronometerGauge),
            new PropertyMetadata(0.0, OnHourChanged, OnCoerceHour));
        [Category("Uhr")]
        public double Hour
        {
            get { return (double)GetValue(HourProperty); }
            set { SetValue(HourProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MinuteProperty = DependencyProperty.Register(
            "Minute",
            typeof(double),
            typeof(ChronometerGauge),
            new PropertyMetadata(0.0, OnMinuteChanged, OnCoerceMinute));
        [Category("Uhr")]
        public double Minute
        {
            get { return (double)GetValue(MinuteProperty); }
            set { SetValue(MinuteProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SecondProperty = DependencyProperty.Register(
            "Second",
            typeof(double),
            typeof(ChronometerGauge),
            new PropertyMetadata(0.0, OnSecondChanged, OnCoerceSecond));
        [Category("Uhr")]
        public double Second
        {
            get { return (double)GetValue(SecondProperty); }
            set { SetValue(SecondProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyTimeString = DependencyProperty.RegisterReadOnly(
            "TimeString",
            typeof(string),
            typeof(ChronometerGauge),
            new PropertyMetadata("30.12.99"));
        public static readonly DependencyProperty TimeStringProperty = _keyTimeString.DependencyProperty;
        public string TimeString
        {
            get { return (string)GetValue(TimeStringProperty); }
            protected set { SetValue(_keyTimeString, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty WatchDisplayProperty = DependencyProperty.Register(
            "WatchDisplay",
            typeof(WatchDisplayType),
            typeof(ChronometerGauge),
            new PropertyMetadata(WatchDisplayType.Date, OnWatchDisplayChanged));
        [Category("Uhr")]
        public WatchDisplayType WatchDisplay
        {
            get { return (WatchDisplayType)GetValue(WatchDisplayProperty); }
            set { SetValue(WatchDisplayProperty, value); }
        }

        //---------------------------------------------------------------------
        static ChronometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ChronometerGauge), new FrameworkPropertyMetadata(typeof(ChronometerGauge)));
        }

        //---------------------------------------------------------------------
        public ChronometerGauge()
        {
            _realtimeTimer.AutoReset = true;
            _realtimeTimer.Elapsed += RealtimeTimer_Elapsed;

            SetAdditionalIDs(_ids);
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            bool res = base.SetFtdData(e);

            if (_realtimeTimer.Enabled)
            {
                _realtimeTimer.Stop();
                _showRealtime = false;
            }

            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID)
                {
                    int v = (int)(Value * 86400);
                    Second = v % 60;
                    v /= 60;
                    Minute = v % 60;
                    v /= 60;
                    Hour = v % 24;
                }
                else if (p.ID == _ids[1])
                {
                    UpdateTimeString();
                }
            }

            return res;
        }

        //---------------------------------------------------------------------
        public override void DidLoad()
        {
            base.DidLoad();

            GaugeName = _gaugeNameParodies[Randomizer.Next(0, _gaugeNameParodies.Length)];

            if (_showRealtime)
            {
                SetRealtime();
                _realtimeTimer.Start();
            }
        }

        //---------------------------------------------------------------------
        protected override void OnValueChanged(double oldValue, double newValue)
        {
            if (WatchDisplay == WatchDisplayType.Time)
            {
                UpdateTimeString();
            }
        }

        //---------------------------------------------------------------------
        private void SetRealtime()
        {
            DateTime now = DateTime.Now;
            Second = now.Second;
            Minute = now.Minute;
            Hour = now.Hour;
            if (WatchDisplay == WatchDisplayType.Date)
            {
                TimeString = now.ToString("dd.MM.yy");
            }
            else if (WatchDisplay == WatchDisplayType.Time)
            {
                TimeString = now.ToString("HH:mm:ss");
            }
        }

        //---------------------------------------------------------------------
        private void UpdateTimeString()
        {
            if (WatchDisplay == WatchDisplayType.Time)
            {
                TimeString = string.Format("{0:D2}:{1:D2}:{2:D2}", (int)Hour, (int)Minute, (int)Second);
            }
            else
            {
                DateTime dt = DateTime.FromOADate(_additionalIDs[ZFtdID.Datum]);
                TimeString = dt.ToString("dd.MM.yy");
            }
        }

        //---------------------------------------------------------------------
        private static object OnCoerceHour(DependencyObject d, object baseValue)
        {
            int v = (int)(double)baseValue;
            return OnCoerceHour(v);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceMinute(DependencyObject d, object baseValue)
        {
            int v = (int)(double)baseValue;
            return OnCoerceMinute(v);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceSecond(DependencyObject d, object baseValue)
        {
            int v = (int)(double)baseValue;
            return OnCoerceSecond(v);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceHour(int baseValue)
        {
            return (double)(baseValue % 24);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceMinute(int baseValue)
        {
            return (double)(baseValue % 60);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceSecond(int baseValue)
        {
            return (double)(baseValue % 60);
        }

        //---------------------------------------------------------------------
        private static void OnHourChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ChronometerGauge).OnHourChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private static void OnMinuteChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ChronometerGauge).OnMinuteChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private static void OnSecondChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ChronometerGauge).OnSecondChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnHourChanged(double value)
        {
            int h = (int)value % 12;
            NeedlePosHour = h * 30 + Minute * 0.5 + Second / 600;
        }

        //---------------------------------------------------------------------
        private void OnMinuteChanged(double value)
        {
            NeedlePosMinute = value * 6 + Second * 0.1;
        }

        //---------------------------------------------------------------------
        private void OnSecondChanged(double value)
        {
            NeedlePos = value * 6;
            NeedlePosMinute = Minute * 6 + value * 0.1;
            NeedlePosHour = Hour * 30 + Minute * 0.5 + value / 120;
        }

        //---------------------------------------------------------------------
        private static void OnWatchDisplayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ChronometerGauge).OnWatchDisplayChanged();
        }

        //---------------------------------------------------------------------
        private void OnWatchDisplayChanged()
        {
            UpdateTimeString();
        }

        //---------------------------------------------------------------------
        private void RealtimeTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                Dispatcher.Invoke(() => SetRealtime());
            }
            catch { }
        }
    }
}
