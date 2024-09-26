using log4net;
using Sovoma.WPF;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ATC;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.Components
{
    [TemplatePart(Name = "PART_Brd", Type = typeof(Border))]
    [TemplatePart(Name = "PART_ZAU", Type = typeof(ControlLamp))]
    [TemplatePart(Name = "PART_ZAM", Type = typeof(ControlLamp))]
    [TemplatePart(Name = "PART_ZAO", Type = typeof(ControlLamp))]
    [DisplayName("Baugruppe Zugbeeinflussung")]
    public class ComponentZugbeeinflussungA : ComponentControl
    {
        //private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentZugbeeinflussungA));

        private readonly AtcObject _atc = new();
        private Border _brd;
        private ControlLamp _clZAU;
        private ControlLamp _clZAM;
        private ControlLamp _clZAO;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(ZFtdID.StatusZugbeeinflussung));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get { return (ZFtdID)GetValue(FtdIDProperty); }
            set { SetValue(FtdIDProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DisplayModeProperty = DependencyProperty.Register(
            "DisplayMode",
            typeof(int),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(0));
        [Category("Component")]
        public int DisplayMode
        {
            get => (int)GetValue(DisplayModeProperty);
            set => SetValue(DisplayModeProperty, value);
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLmFlashU = DependencyProperty.RegisterReadOnly(
            "LmFlashU",
            typeof(bool),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashUProperty = _keyLmFlashU.DependencyProperty;
        public bool LmFlashU
        {
            get { return (bool)GetValue(LmFlashUProperty); }
            private set { SetValue(_keyLmFlashU, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLmFlashM = DependencyProperty.RegisterReadOnly(
            "LmFlashM",
            typeof(bool),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashMProperty = _keyLmFlashM.DependencyProperty;
        public bool LmFlashM
        {
            get { return (bool)GetValue(LmFlashMProperty); }
            private set { SetValue(_keyLmFlashM, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLmFlashO = DependencyProperty.RegisterReadOnly(
            "LmFlashO",
            typeof(bool),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashOProperty = _keyLmFlashO.DependencyProperty;
        public bool LmFlashO
        {
            get { return (bool)GetValue(LmFlashOProperty); }
            private set { SetValue(_keyLmFlashO, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLmFlashBefehl = DependencyProperty.RegisterReadOnly(
            "LmFlashBefehl",
            typeof(bool),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashBefehlProperty = _keyLmFlashBefehl.DependencyProperty;
        public bool LmFlashBefehl
        {
            get { return (bool)GetValue(LmFlashBefehlProperty); }
            private set { SetValue(_keyLmFlashBefehl, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLmFlash500Hz = DependencyProperty.RegisterReadOnly(
            "LmFlash500Hz",
            typeof(bool),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlash500HzProperty = _keyLmFlash500Hz.DependencyProperty;
        public bool LmFlash500Hz
        {
            get { return (bool)GetValue(LmFlash500HzProperty); }
            private set { SetValue(_keyLmFlash500Hz, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyLmFlash1000Hz = DependencyProperty.RegisterReadOnly(
            "LmFlash1000Hz",
            typeof(bool),
            typeof(ComponentZugbeeinflussungA),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlash1000HzProperty = _keyLmFlash1000Hz.DependencyProperty;
        public bool LmFlash1000Hz
        {
            get { return (bool)GetValue(LmFlash1000HzProperty); }
            private set { SetValue(_keyLmFlash1000Hz, value); }
        }

        //---------------------------------------------------------------------
        static ComponentZugbeeinflussungA()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentZugbeeinflussungA), new FrameworkPropertyMetadata(typeof(ComponentZugbeeinflussungA)));
        }

        //---------------------------------------------------------------------
        public ComponentZugbeeinflussungA()
        {
            DataContext = _atc;
            _atc.PropertyChanged += ATC_PropertyChanged;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID && p.Value is AtcObject a)
                {
                    _atc.Update(a);
                }
            }

            return false;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _brd = Template.FindName("PART_Brd", this) as Border;
                if (_brd is not null)
                {
                    _brd.MouseLeftButtonUp += (s, e) =>
                    {
                        DisplayMode = (DisplayMode + 1) % 3;
                        OnDirty();
                        AppHelper.BringZusiToFront();
                    };
                }

                _clZAM = Template.FindMandatoryTemplatePart<ControlLamp>("PART_ZAM", this);
                _clZAO = Template.FindMandatoryTemplatePart<ControlLamp>("PART_ZAO", this);
                _clZAU = Template.FindMandatoryTemplatePart<ControlLamp>("PART_ZAU", this);
            }
        }

        //---------------------------------------------------------------------
        protected override uint GetSelectedVariant() => (uint)DisplayMode;

        //---------------------------------------------------------------------
        protected override void SetSelectedVariant(uint value)
        {
            DisplayMode = (int)value;
        }

        //---------------------------------------------------------------------
        private void ATC_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "RunningData")
            {
                UpdateFlashingLights();
            }
        }

        //---------------------------------------------------------------------
        private void UpdateFlashingLights()
        {
            if (_atc.RunningData is AtcRunningData r)
            {
                LmFlash1000Hz = r.Status == StatusTrainControl.Disturbed || r.Status == StatusTrainControl.PressureUnderflow;

                if (r.Info == ATCMelderbild.Restrictive || r.Info == ATCMelderbild.Restrictive_1000Hz || r.Info == ATCMelderbild.Restrictive_500Hz)
                {
                    if (r.LMU)
                    {
                        if (_clZAU is not null)
                        {
                            _clZAU.DependentLamp = _clZAM;
                        }
                        LmFlashU = true;
                    }
                    else if (r.LMM)
                    {
                        if (_clZAM is not null)
                        {
                            _clZAM.DependentLamp = _clZAU;
                        }
                        LmFlashM = true;
                    }
                    else if (r.LMO)
                    {
                        if (_clZAO is not null)
                        {
                            _clZAO.DependentLamp = _clZAM;
                        }
                        LmFlashO = true;
                    }
                }
                else
                {
                    if (_clZAU is not null)
                    {
                        _clZAU.DependentLamp = null;
                    }
                    if (_clZAM is not null)
                    {
                        _clZAM.DependentLamp = null;
                    }
                    if (_clZAO is not null)
                    {
                        _clZAO.DependentLamp = null;
                    }
                    bool f = r.LM1000Hz && (r.Info == ATCMelderbild.Normal || r.Info == ATCMelderbild._1000HzAfter700m);
                    LmFlashO = r.LMO && f;
                    LmFlashM = r.LMM && f;
                    LmFlashU = r.LMU && f;
                }
            }
        }
    }
}
