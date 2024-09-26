using log4net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZusiFahrpultLib;
using ZusiKlassenLib.Vehicle;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.Components
{
    public enum DoorButtonType
    {
        DoorRelease,
        ForceClosing
    }

    public class DoorButtonEventArgs : EventArgs
    {
        public DoorButtonType ButtonType { get; private set; }
        public bool IsPressed { get; private set; }

        internal DoorButtonEventArgs(DoorButtonType type, bool pressed)
        {
            ButtonType = type;
            IsPressed = pressed;
        }
    }

    public delegate void DoorButtonEventHandler(object sender, DoorButtonEventArgs e);

    public class DoorSideSwitchPositionEventArg : EventArgs
    {
        public int CurrentPosition { get; private set; }
        public int DesiredPosition { get; private set; }

        internal DoorSideSwitchPositionEventArg(int current, int desired)
        {
            CurrentPosition = current;
            DesiredPosition = desired;
        }
    }

    public delegate void DoorSideSwitchPositionChangedEventHandler(object sender, DoorSideSwitchPositionEventArg e);

    [DisplayName("Baugruppe Türen")]
    [TemplatePart(Name = "PART_BtnForceClosing", Type = typeof(PushButton))]
    [TemplatePart(Name = "PART_BtnDoorRelease", Type = typeof(PushButton))]
    [TemplatePart(Name = "PART_Knob", Type = typeof(Knob))]
    public class ComponentTueren : ComponentControl
    {
        private const double Factor_M_S = 1 / 3.6;

        //private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentTueren));

        /*
         * Closed = 0,
         * Left = 1,
         * Right = 2,
         * Both = 3
         *
         * Zu
         * Rechts
         * Beide
         * Links
         */
        // mapping from position to Seitenwahlschalter
        //private static readonly int[] _switchMap = { 0, 2, 3, 1 };
        // mapping from StatusSeitenwahlschalter to position
        private static readonly int[] _positionMap = { 0, 3, 1, 2 };
        private static readonly ZFtdID[] _zFtdIDs = new ZFtdID[] { ZFtdID.Geschwindigkeit };

        private PushButton _btnForceClosing;
        private PushButton _btnDoorRelease;
        private Knob _knob;
        private readonly Tueren _tueren = new();
        private bool _canRememberDoorRelease;
        private double _speedThreshold = double.PositiveInfinity;
        private readonly Timer _rememberDoorReleaseTimer = new(10000) { AutoReset = false };


        //---------------------------------------------------------------------
        public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentTueren),
            new PropertyMetadata(ZFtdID.StatusTueren));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get { return (ZFtdID)GetValue(FtdIDProperty); }
            set { }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty RememberDoorReleaseProperty = DependencyProperty.Register(
            "RememberDoorRelease",
            typeof(bool),
            typeof(ComponentTueren),
            new PropertyMetadata(false));
        [Category("Component")]
        public bool RememberDoorRelease
        {
            get { return (bool)GetValue(RememberDoorReleaseProperty); }
            set { SetValue(RememberDoorReleaseProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SeitenwahlschalterProperty = DependencyProperty.Register(
            "Seitenwahlschalter",
            typeof(uint),
            typeof(ComponentTueren),
            new PropertyMetadata(0u));
        public uint Seitenwahlschalter
        {
            get => (uint)GetValue(SeitenwahlschalterProperty);
            set => SetValue(SeitenwahlschalterProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TextColorProperty = DependencyProperty.Register(
            "TextColor",
            typeof(Brush),
            typeof(ComponentTueren),
            new PropertyMetadata(null));
        [Category("Component")]
        public Brush TextColor
        {
            get { return (Brush)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public event DoorButtonEventHandler DoorButton;
        public event DoorSideSwitchPositionChangedEventHandler DoorSideSwitchPositionChanged;

        //---------------------------------------------------------------------
        static ComponentTueren()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentTueren), new FrameworkPropertyMetadata(typeof(ComponentTueren)));
        }

        //---------------------------------------------------------------------
        public ComponentTueren()
        {
            DataContext = _tueren;
            _tueren.PropertyChanged += Tueren_PropertyChanged;
            _rememberDoorReleaseTimer.Elapsed += RememberDoorReleaseTimer_Elapsed;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID && p.Value is Tueren t)
                {
                    _tueren.Update(t);
                    _speedThreshold = _tueren.DoorSystem switch
                    {
                        DoorSystem.TB0 or DoorSystem.SAT => 20 * Factor_M_S,
                        DoorSystem.SST => 30 * Factor_M_S,
                        DoorSystem.TAV => 3 * Factor_M_S,
                        DoorSystem.UIC_WTB => 2 * Factor_M_S,
                        DoorSystem.SBahn => 8 * Factor_M_S,
                        _ => double.PositiveInfinity
                    };
                }
                else if (p.ID == ZFtdID.Geschwindigkeit)
                {
                    double v = p.GetValue<double>();
                    if (v > _speedThreshold)
                    {
                        RememberDoorRelease = false;
                        _canRememberDoorRelease = true;
                        _rememberDoorReleaseTimer.Stop();
                    }
                    else
                    {
                        if (v > 0)
                        {
                            if (_canRememberDoorRelease && _tueren.Seitenwahlschalter == StatusSeitenwahlschalter.Closed)
                            {
                                RememberDoorRelease = true;
                                _canRememberDoorRelease = false;
                                _rememberDoorReleaseTimer.Start();
                            }
                        }
                        else
                        {
                            RememberDoorRelease = false;
                            _canRememberDoorRelease = false;
                            _rememberDoorReleaseTimer.Stop();
                        }
                    }
                }
            }

            return false;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);

#if false
            _btnDoorRelease = Template.FindMandatoryTemplatePart<PushButton>("PART_BtnDoorRelease", this);
            _btnDoorRelease.PushedChanged += BtnDoorRelease_PushedChanged;

            _btnForceClosing = Template.FindMandatoryTemplatePart<PushButton>("PART_BtnForceClosing", this);
            _btnForceClosing.PushedChanged += BtnForceClosing_PushedChanged;

            _knob = Template.FindMandatoryTemplatePart<Knob>("PART_Knob", this);
            _knob.SelectedNotchChanged += Knob_SelectedNotchChanged;
#else
            _btnDoorRelease = Template.FindName("PART_BtnDoorRelease", this) as PushButton;
            if (_btnDoorRelease is not null)
            {
                _btnDoorRelease.PushedChanged += BtnDoorRelease_PushedChanged;
            }

            _btnForceClosing = Template.FindName("PART_BtnForceClosing", this) as PushButton;
            if (_btnForceClosing is not null)
            {
                _btnForceClosing.PushedChanged += BtnDoorRelease_PushedChanged;
            }

            _knob = Template.FindName("PART_Knob", this) as Knob;
            if (_knob is not null)
            {
                _knob.SelectedNotchChanged += Knob_SelectedNotchChanged;
            }
#endif
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZFtdID> GetAdditionalIDs() => _zFtdIDs;

        //---------------------------------------------------------------------
        protected override string GetGaugeName() => "Baugruppe Türen";

        //---------------------------------------------------------------------
        private void OnDoorButton(DoorButtonType type, bool pressed)
        {
            DoorButton?.Invoke(this, new DoorButtonEventArgs(type, pressed));
        }

        //---------------------------------------------------------------------
        // desiredValue is notch position
        private void OnDoorSideSwitchPositionChanged(int desiredValue)
        {
            DoorSideSwitchPositionChanged?.Invoke(this, new DoorSideSwitchPositionEventArg(_positionMap[(int)_tueren.Seitenwahlschalter], desiredValue));
            if (desiredValue != 0)
            {
                RememberDoorRelease = false;
            }
        }

        //---------------------------------------------------------------------
        private void BtnDoorRelease_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            OnDoorButton(DoorButtonType.DoorRelease, e.Pushed);
            if (!e.Pushed)
            {
                RememberDoorRelease = false;
            }
        }

        //---------------------------------------------------------------------
        private void BtnForceClosing_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            OnDoorButton(DoorButtonType.ForceClosing, e.Pushed);
        }

        //---------------------------------------------------------------------
        private void Knob_SelectedNotchChanged(object sender, SelectedNotchEventArgs e)
        {
            OnDoorSideSwitchPositionChanged(e.SelectedNotch);
        }

        //---------------------------------------------------------------------
        private void RememberDoorReleaseTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Dispatcher.Invoke(() => RememberDoorRelease = false);
        }

        //---------------------------------------------------------------------
        private void Tueren_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Seitenwahlschalter")
            {
                Seitenwahlschalter = (uint)_positionMap[(int)_tueren.Seitenwahlschalter];
            }
        }
    }
}
