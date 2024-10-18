using log4net;
using Sovoma.WPF;
using System;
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
  [DisplayName("Baugruppe Zugbeeinflussung PZB_LZB")]
  public class ComponentPZB_LZB : ComponentControl
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentPZB_LZB));

    private readonly AtcObject _atc = new();

    private Border _brd;
    private ControlLamp _clZAU;
    private ControlLamp _clZAM;
    private ControlLamp _clZAO;

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(ZFtdID.StatusZugbeeinflussung));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get => (ZFtdID)GetValue(FtdIDProperty);
            set => SetValue(FtdIDProperty, value);
        }

#if false
        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _distanceKey = DependencyProperty.RegisterReadOnly(
            "Distance",
            typeof(int),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(0));
        public static DependencyProperty DistanceProperty = _distanceKey.DependencyProperty;
        public int Distance
        {
            get { return (int)GetValue(DistanceProperty); }
            private set { SetValue(_distanceKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _targetSpeedKey = DependencyProperty.RegisterReadOnly(
            "TargetSpeed",
            typeof(int),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(0));
        public static DependencyProperty TargetSpeedProperty = _targetSpeedKey.DependencyProperty;
        public int TargetSpeed
        {
            get { return (int)GetValue(TargetSpeedProperty); }
            private set { SetValue(_targetSpeedKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _desiredSpeedKey = DependencyProperty.RegisterReadOnly(
            "DesiredSpeed",
            typeof(int),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(0));
        public static DependencyProperty DesiredSpeedProperty = _desiredSpeedKey.DependencyProperty;
        public int DesiredSpeed
        {
            get { return (int)GetValue(DesiredSpeedProperty); }
            private set { SetValue(_desiredSpeedKey, value); }
        }
#endif

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashE40Key = DependencyProperty.RegisterReadOnly(
            "LmFlashE40",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashE40Property = _lmFlashE40Key.DependencyProperty;
        public bool LmFlashE40
        {
            get { return (bool)GetValue(LmFlashE40Property); }
            private set { SetValue(_lmFlashE40Key, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashEndeKey = DependencyProperty.RegisterReadOnly(
            "LmFlashEnde",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashEndeProperty = _lmFlashEndeKey.DependencyProperty;
        public bool LmFlashEnde
        {
            get { return (bool)GetValue(LmFlashEndeProperty); }
            private set { SetValue(_lmFlashEndeKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashUeKey = DependencyProperty.RegisterReadOnly(
            "LmFlashUe",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashUeProperty = _lmFlashUeKey.DependencyProperty;
        public bool LmFlashUe
        {
          get { return (bool)GetValue(LmFlashUeProperty); }
            private set
            { 
              SetValue(_lmFlashUeKey, value);
            }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashBKey = DependencyProperty.RegisterReadOnly(
            "LmFlashB",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashBProperty = _lmFlashBKey.DependencyProperty;
        public bool LmFlashB
        {
            get { return (bool)GetValue(LmFlashBProperty); }
            private set { SetValue(_lmFlashBKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashGKey = DependencyProperty.RegisterReadOnly(
            "LmFlashG",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashGProperty = _lmFlashGKey.DependencyProperty;
        public bool LmFlashG
        {
            get { return (bool)GetValue(LmFlashGProperty); }
            private set { SetValue(_lmFlashGKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashV40Key = DependencyProperty.RegisterReadOnly(
            "LmFlashV40",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashV40Property = _lmFlashV40Key.DependencyProperty;
        public bool LmFlashV40
        {
            get { return (bool)GetValue(LmFlashV40Property); }
            private set { SetValue(_lmFlashV40Key, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashBefehlKey = DependencyProperty.RegisterReadOnly(
            "LmFlashBefehl",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashBefehlProperty = _lmFlashBefehlKey.DependencyProperty;
        public bool LmFlashBefehl
        {
            get { return (bool)GetValue(LmFlashBefehlProperty); }
            private set { SetValue(_lmFlashBefehlKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashHKey = DependencyProperty.RegisterReadOnly(
            "LmFlashH",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashHProperty = _lmFlashHKey.DependencyProperty;
        public bool LmFlashH
        {
            get { return (bool)GetValue(LmFlashHProperty); }
            private set { SetValue(_lmFlashHKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashSKey = DependencyProperty.RegisterReadOnly(
            "LmFlashS",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashSProperty = _lmFlashSKey.DependencyProperty;
        public bool LmFlashS
        {
            get { return (bool)GetValue(LmFlashSProperty); }
            private set { SetValue(_lmFlashSKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashStoerKey = DependencyProperty.RegisterReadOnly(
            "LmFlashStoer",
            typeof(bool),
            typeof(ComponentPZB_LZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashStoerProperty = _lmFlashStoerKey.DependencyProperty;
        public bool LmFlashStoer
        {
            get { return (bool)GetValue(LmFlashStoerProperty); }
            private set { SetValue(_lmFlashStoerKey, value); }
        }


    // From ZugbeeinflussungA
    //---------------------------------------------------------------------
    public static readonly DependencyProperty DisplayModeProperty = DependencyProperty.Register(
        "DisplayMode",
        typeof(int),
        typeof(ComponentPZB_LZB),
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
        typeof(ComponentPZB_LZB),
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
        typeof(ComponentPZB_LZB),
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
        typeof(ComponentPZB_LZB),
        new PropertyMetadata(false));
    public static readonly DependencyProperty LmFlashOProperty = _keyLmFlashO.DependencyProperty;
    public bool LmFlashO
    {
      get { return (bool)GetValue(LmFlashOProperty); }
      private set { SetValue(_keyLmFlashO, value); }
    }

    //---------------------------------------------------------------------
    /*private static readonly DependencyPropertyKey _keyLmFlashBefehl = DependencyProperty.RegisterReadOnly(
        "LmFlashBefehl",
        typeof(bool),
        typeof(ComponentZugbeeinflussungA),
        new PropertyMetadata(false));
    public static readonly DependencyProperty LmFlashBefehlProperty = _keyLmFlashBefehl.DependencyProperty;
    public bool LmFlashBefehl
    {
      get { return (bool)GetValue(LmFlashBefehlProperty); }
      private set { SetValue(_keyLmFlashBefehl, value); }
    }*/

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _keyLmFlash500Hz = DependencyProperty.RegisterReadOnly(
        "LmFlash500Hz",
        typeof(bool),
        typeof(ComponentPZB_LZB),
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
        typeof(ComponentPZB_LZB),
        new PropertyMetadata(false));
    public static readonly DependencyProperty LmFlash1000HzProperty = _keyLmFlash1000Hz.DependencyProperty;
    public bool LmFlash1000Hz
    {
      get { return (bool)GetValue(LmFlash1000HzProperty); }
      private set { SetValue(_keyLmFlash1000Hz, value); }
    }

    //---------------------------------------------------------------------
    static ComponentPZB_LZB()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentPZB_LZB), new FrameworkPropertyMetadata(typeof(ComponentPZB_LZB)));
        }

        //---------------------------------------------------------------------
    public ComponentPZB_LZB()
        {
            DataContext = _atc;
            _atc.PropertyChanged += ATC_PropertyChanged;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == ZFtdID.StatusZugbeeinflussung && p.Value is AtcObject a)
                {
                    _atc.Update(a);
                }
            }

            return false;
        }

    //From ZugbeeinflussungA---------------------------------------------------------------------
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

    //From ZugbeeinflussungA---------------------------------------------------------------------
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
            _log.Debug("UpdateFlashingLights");

            if (_atc.RunningData is AtcRunningData r)
            {
                bool f;
                bool fue;

                if (r.TransmissionFailure is not null && r.TransmissionFailure.Status == AtcLZBTransmissionFailureStatus.UeFlashing)
                {
                    f = false;
                    fue = true;
                }
                else
                {
                    f = r.FunctionCheck is not null && r.FunctionCheck.AllFlashing;
                    fue = false;
                }
                LmFlashB = f;
                LmFlashBefehl = f;
                LmFlashE40 = f;
                LmFlashH = f;
                LmFlashEnde = f;
                LmFlashG = f;
                LmFlashS = f;
                LmFlashStoer = f;
                LmFlashUe = fue;
                LmFlashV40 = f;

        // from ZugbeeinflussungA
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
          f = r.LM1000Hz && (r.Info == ATCMelderbild.Normal || r.Info == ATCMelderbild._1000HzAfter700m);
          LmFlashO = r.LMO && f;
          LmFlashM = r.LMM && f;
          LmFlashU = r.LMU && f;
        }
      }
        }
    }
}
