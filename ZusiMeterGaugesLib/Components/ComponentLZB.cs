using log4net;
using System;
using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ATC;

namespace ZusiMeterGaugesLib.Components
{
    [DisplayName("Baugruppe Zugbeeinflussung")]
    public class ComponentLZB : ComponentControl
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentLZB));

        private readonly AtcObject _atc = new();

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashUeProperty = _lmFlashUeKey.DependencyProperty;
        public bool LmFlashUe
        {
            get { return (bool)GetValue(LmFlashUeProperty); }
            private set { SetValue(_lmFlashUeKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _lmFlashBKey = DependencyProperty.RegisterReadOnly(
            "LmFlashB",
            typeof(bool),
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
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
            typeof(ComponentLZB),
            new PropertyMetadata(false));
        public static readonly DependencyProperty LmFlashStoerProperty = _lmFlashStoerKey.DependencyProperty;
        public bool LmFlashStoer
        {
            get { return (bool)GetValue(LmFlashStoerProperty); }
            private set { SetValue(_lmFlashStoerKey, value); }
        }

        //---------------------------------------------------------------------
        static ComponentLZB()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentLZB), new FrameworkPropertyMetadata(typeof(ComponentLZB)));
        }

        //---------------------------------------------------------------------
        public ComponentLZB()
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
            }
        }
    }
}
