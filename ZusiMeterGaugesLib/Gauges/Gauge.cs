using log4net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Common;
using ZusiMeterGaugesLib.Editors;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.Gauges
{
    public class Gauge : Control, IGauge, IGaugeControl
    {
        //private static readonly ILog _log = LogManager.GetLogger(typeof(Gauge));

        protected Dictionary<ZFtdID, double> _additionalIDs = new();

        private Dial _dial;
        private bool _bakHasDigitalDisplay;
        private bool _designTemplateActive; // 8.0.4: Vorlage eines Designs (A, B, C) ist aktiv

        // 8.0.4: Instrumente, die die gemeinsame Rundinstrument-Vorlage verwenden und deshalb ein Design unterstuetzen
        private static readonly HashSet<Type> _designTypes = new()
        {
            typeof(Gauge),
            typeof(TachometerGauge),
            typeof(ManometerGauge),
            typeof(DynamometerGauge),
            typeof(AmperemeterGauge),
            typeof(VoltmeterGauge),
            typeof(GyrometerGauge),
            typeof(TorquemeterGauge),
            typeof(AccelerometerGauge),
            typeof(FlowmeterGaugeA),
            typeof(FlowmeterGaugeB),
            typeof(FahrstufenGauge),
        };

        //---------------------------------------------------------------------
        // 8.0.4: Design (vom Layout-Container geerbt, siehe DesignManager)
        public static readonly DependencyProperty DesignProperty = DesignManager.DesignProperty.AddOwner(
            typeof(Gauge),
            new FrameworkPropertyMetadata(GaugeDesign.Standard, FrameworkPropertyMetadataOptions.Inherits, OnDesignChanged));
        [Browsable(false)]
        public GaugeDesign Design
        {
            get => (GaugeDesign)GetValue(DesignProperty);
            set => SetValue(DesignProperty, value);
        }

        //---------------------------------------------------------------------
        /// <summary>8.0.4: true, wenn das Instrument ein Design (A, B, C) unterstuetzt.</summary>
        protected virtual bool SupportsDesign => _designTypes.Contains(GetType());

        //---------------------------------------------------------------------
        private static void OnDesignChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge)?.ApplyDesign();
        }

        //---------------------------------------------------------------------
        private void ApplyDesign()
        {
            if (!SupportsDesign)
            {
                return;
            }

            ControlTemplate ct = null;
            if (Design != GaugeDesign.Standard)
            {
                // Designs ohne eigene Vorlage fallen auf A zurueck
                ct = TryFindResource(DesignManager.RoundGaugeTemplateKey(Design)) as ControlTemplate
                    ?? TryFindResource(DesignManager.RoundGaugeATemplateKey) as ControlTemplate;
            }

            if (ct is not null)
            {
                _designTemplateActive = true;
                Template = ct;
            }
            else if (_designTemplateActive)
            {
                _designTemplateActive = false;
                ClearValue(TemplateProperty);
                // Skala der Standardvorlage wieder wie eingestellt
                if (ClassicStyle)
                {
                    ApplyTemplate();
                    ApplyClassicStyle();
                }
            }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ClassicStyleProperty = DependencyProperty.Register(
            "ClassicStyle",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false, OnClassicStyleChanged));
        [Category("Instrument")]
        [DisplayName("alternativer Stil")]
        [Description("Skala mit außen liegender Teilung und innen liegender Beschriftung")]
        [RefreshProperties(RefreshProperties.All)]
        public bool ClassicStyle
        {
            get => (bool)GetValue(ClassicStyleProperty);
            set => SetValue(ClassicStyleProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ExtraProperty = DependencyProperty.Register(
            "Extra",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0));
        [Category("Instrument")]
        public double Extra
        {
            get => (double)GetValue(ExtraProperty);
            set => SetValue(ExtraProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty GaugeNameProperty = DependencyProperty.Register(
            "GaugeName",
            typeof(string),
            typeof(Gauge),
            new PropertyMetadata("Gauge"));
        [Category("Instrument")]
        public string GaugeName
        {
            get => (string)GetValue(GaugeNameProperty);
            set => SetValue(GaugeNameProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty GaugeNameFontSizeProperty = DependencyProperty.Register(
            "GaugeNameFontSize",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(12.0));
        [Category("Instrument")]
        public double GaugeNameFontSize
        {
            get => (double)GetValue(GaugeNameFontSizeProperty);
            set => SetValue(GaugeNameFontSizeProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasDigitalDisplayProperty = DependencyProperty.Register(
            "HasDigitalDisplay",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false, OnPropertyDirty));
        [Category("Instrument")]
        [DisplayName("Digitalanzeige")]
        [Editor(typeof(HasDigitalDisplayEditor), typeof(HasDigitalDisplayEditor))]
        [RefreshProperties(RefreshProperties.All)]
        [Description("Instrument hat eine zusätzliche Digitalanzeige")]
        public bool HasDigitalDisplay
        {
            get => (bool)GetValue(HasDigitalDisplayProperty);
            set => SetValue(HasDigitalDisplayProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasExtraProperty = DependencyProperty.Register(
            "HasExtra",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false));
        [Category("Instrument")]
        public bool HasExtra
        {
            get => (bool)GetValue(HasExtraProperty);
            set => SetValue(HasExtraProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasOverflowLEDProperty = DependencyProperty.Register(
            "HasOverflowLED",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false, OnPropertyDirty));
        [Category("Instrument")]
        [DisplayName("Überlauf-LED")]
        [Description("LED zur Anzeige, dass der Wert den Skalenbereich über- oder unterschritten hat")]
        public bool HasOverflowLED
        {
            get => (bool)GetValue(HasOverflowLEDProperty);
            set => SetValue(HasOverflowLEDProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasPassepartoutProperty = DependencyProperty.Register(
            "HasPassepartout",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false));
        [Category("Instrument")]
        public bool HasPassepartout
        {
            get { return (bool)GetValue(HasPassepartoutProperty); }
            set { SetValue(HasPassepartoutProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IndicatorProperty = DependencyProperty.Register(
            "Indicator",
            typeof(IndicatorType),
            typeof(Gauge),
            new PropertyMetadata(IndicatorType.Off, OnIndicatorChanged));
        [Category("Instrument")]
        public IndicatorType Indicator
        {
            get { return (IndicatorType)GetValue(IndicatorProperty); }
            set { SetValue(IndicatorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IndicatorColorProperty = DependencyProperty.Register(
            "IndicatorColor",
            typeof(Brush),
            typeof(Gauge),
            new PropertyMetadata(null));
        [Category("Instrument")]
        public Brush IndicatorColor
        {
            get { return (Brush)GetValue(IndicatorColorProperty); }
            set { SetValue(IndicatorColorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IndicatorValueProperty = DependencyProperty.Register(
            "IndicatorValue",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0, OnIndicatorValueChanged));
        [Category("Instrument")]
        public double IndicatorValue
        {
            get { return (double)GetValue(IndicatorValueProperty); }
            set { SetValue(IndicatorValueProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IndicatorPosProperty = DependencyProperty.Register(
            "IndicatorPos",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0));
        [Browsable(false)]
        public double IndicatorPos
        {
            get { return (double)GetValue(IndicatorPosProperty); }
            set { SetValue(IndicatorPosProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsSteuerwagenProperty = DependencyProperty.Register(
            "IsSteuerwagen",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false, OnIsSteuerwagenChanged));
        [Category("Instrument")]
        public bool IsSteuerwagen
        {
            get { return (bool)GetValue(IsSteuerwagenProperty); }
            set { SetValue(IsSteuerwagenProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelingFrequencyProperty = DependencyProperty.Register(
            "LabelingFrequency",
            typeof(uint),
            typeof(Gauge),
            new PropertyMetadata(1u));
        [Category("Instrument")]
        public uint LabelingFrequency
        {
            get { return (uint)GetValue(LabelingFrequencyProperty); }
            set { SetValue(LabelingFrequencyProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(100.0, OnMaximumChanged/*, OnCoerceMaximum*/));
        [Category("Instrument")]
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            "Minimum",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0, OnMinimumChanged/*, OnCoerceMinimum*/));
        [Category("Instrument")]
        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeedleColorProperty = DependencyProperty.Register(
            "NeedleColor",
            typeof(Brush),
            typeof(Gauge),
            new PropertyMetadata(Brushes.Yellow, OnNeedleColorChanged/* OnPropertyDirty*/));
        [Category("Farben")]
        [DisplayName("Zeigerfarbe")]
        [Description("Die Farbe des Zeigers")]
        public Brush NeedleColor
        {
            get { return (Brush)GetValue(NeedleColorProperty); }
            set { SetValue(NeedleColorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeedleFaceProperty = DependencyProperty.Register(
            "NeedleFace",
            typeof(NeedleFaceType),
            typeof(Gauge),
            new PropertyMetadata(NeedleFaceType.Simple, OnPropertyDirty));
        [Category("Instrument")]
        [DisplayName("Zeigertyp")]
        [Description("Ändert das Aussehen des Zeigers")]
        public NeedleFaceType NeedleFace
        {
            get => (NeedleFaceType)GetValue(NeedleFaceProperty);
            set => SetValue(NeedleFaceProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NeedlePosProperty = DependencyProperty.Register(
            "NeedlePos",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0));
        [Browsable(false)]
        public double NeedlePos
        {
            get { return (double)GetValue(NeedlePosProperty); }
            set { SetValue(NeedlePosProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty NumDecimalsProperty = DependencyProperty.Register(
            "NumDecimals",
            typeof(uint),
            typeof(Gauge),
            new PropertyMetadata(0u, OnPropertyDirty));
        [Category("Instrument")]
        [DisplayName("Nachkommastellen")]
        [Description("Anzahl der Nachkommastellen der Digitalanzeige")]
        [Editor(typeof(NumDecimalsEditor), typeof(NumDecimalsEditor))]
        public uint NumDecimals
        {
            get { return (uint)GetValue(NumDecimalsProperty); }
            set { SetValue(NumDecimalsProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyOverflow = DependencyProperty.RegisterReadOnly(
            "Overflow",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false));
        public static readonly DependencyProperty OverflowProperty = _keyOverflow.DependencyProperty;
        public bool Overflow
        {
            get { return (bool)GetValue(OverflowProperty); }
            protected set { SetValue(_keyOverflow, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SmallTickFrequencyProperty = DependencyProperty.Register(
            "SmallTickFrequency",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0));
        [Category("Instrument")]
        public double SmallTickFrequency
        {
            get { return (double)GetValue(SmallTickFrequencyProperty); }
            set { SetValue(SmallTickFrequencyProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SuppressFirstTickLabelProperty = DependencyProperty.Register(
            "SuppressFirstTickLabel",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(false));
        [Category("Instrument")]
        public bool SuppressFirstTickLabel
        {
            get { return (bool)GetValue(SuppressFirstTickLabelProperty); }
            set { SetValue(SuppressFirstTickLabelProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TickFrequencyProperty = DependencyProperty.Register(
            "TickFrequency",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(10.0));
        [Category("Instrument")]
        public double TickFrequency
        {
            get { return (double)GetValue(TickFrequencyProperty); }
            set { SetValue(TickFrequencyProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
            "Unit",
            typeof(MeasuringUnit),
            typeof(Gauge),
            new PropertyMetadata(MeasuringUnit.None));
        [Category("Instrument")]
        public MeasuringUnit Unit
        {
            get => (MeasuringUnit)GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(0.0, OnValueChanged));
        [Category("Instrument")]
        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ValueMultiplierProperty = DependencyProperty.Register(
            "ValueMultiplier",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(1.0));
        [Category("Instrument")]
        public double ValueMultiplier
        {
            get { return (double)GetValue(ValueMultiplierProperty); }
            set { SetValue(ValueMultiplierProperty, value); }
        }

        #region dial

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DialColorProperty = DependencyProperty.Register(
            "DialColor",
            typeof(Brush),
            typeof(Gauge),
            new PropertyMetadata(Brushes.WhiteSmoke));
        public Brush DialColor
        {
            get { return (Brush)GetValue(DialColorProperty); }
            set { SetValue(DialColorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DialScaleProperty = DependencyProperty.Register(
            "DialScale",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(1.0));
        [Category("Instrument")]
        public double DialScale
        {
            get { return (double)GetValue(DialScaleProperty); }
            set { SetValue(DialScaleProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DialStartAngleProperty = DependencyProperty.Register(
            "DialStartAngle",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(-135.0, OnDialAngleChanged));
        [Category("Instrument")]
        public double DialStartAngle
        {
            get { return (double)GetValue(DialStartAngleProperty); }
            set { SetValue(DialStartAngleProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DialEndAngleProperty = DependencyProperty.Register(
            "DialEndAngle",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(135.0, OnDialAngleChanged));
        [Category("Instrument")]
        public double DialEndAngle
        {
            get { return (double)GetValue(DialEndAngleProperty); }
            set { SetValue(DialEndAngleProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DialStrokeThicknessProperty = DependencyProperty.Register(
            "DialStrokeThickness",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(2.0));
        [Category("Instrument")]
        public double DialStrokeThickness
        {
            get { return (double)GetValue(DialStrokeThicknessProperty); }
            set { SetValue(DialStrokeThicknessProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DrawDialRangeProperty = DependencyProperty.Register(
            "DrawDialRange",
            typeof(bool),
            typeof(Gauge),
            new PropertyMetadata(true));
        [Category("Dial")]
        public bool DrawDialRange
        {
            get { return (bool)GetValue(DrawDialRangeProperty); }
            set { SetValue(DrawDialRangeProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelPositionProperty = DependencyProperty.Register(
            "LabelPosition",
            typeof(LabelPosition),
            typeof(Gauge),
            new PropertyMetadata(LabelPosition.Outside));
        [Category("Dial")]
        public LabelPosition LabelPosition
        {
            get { return (LabelPosition)GetValue(LabelPositionProperty); }
            set { SetValue(LabelPositionProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SmallTickLengthProperty = DependencyProperty.Register(
            "SmallTickLength",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(4.0));
        [Category("Instrument")]
        public double SmallTickLength
        {
            get { return (double)GetValue(SmallTickLengthProperty); }
            set { SetValue(SmallTickLengthProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TickLengthProperty = DependencyProperty.Register(
            "TickLength",
            typeof(double),
            typeof(Gauge),
            new PropertyMetadata(6.0));
        [Category("Instrument")]
        public double TickLength
        {
            get { return (double)GetValue(TickLengthProperty); }
            set { SetValue(TickLengthProperty, value); }
        }

        #endregion

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(Gauge),
            new PropertyMetadata(ZFtdID.None));
        [Category("Instrument")]
        public ZFtdID FtdID
        {
            get { return (ZFtdID)GetValue(FtdIDProperty); }
            set { SetValue(FtdIDProperty, value); }
        }

        #region switchable style

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _gaugeNameAlignmentKey = DependencyProperty.RegisterReadOnly(
            "GaugeNameAlignment",
            typeof(VerticalAlignment),
            typeof(Gauge),
            new PropertyMetadata(VerticalAlignment.Top));
        public static readonly DependencyProperty GaugeNameAlignmentProperty = _gaugeNameAlignmentKey.DependencyProperty;
        public VerticalAlignment GaugeNameAlignment
        {
            get => (VerticalAlignment)GetValue(GaugeNameAlignmentProperty);
            private set => SetValue(_gaugeNameAlignmentKey, value);
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _gaugeNameMarginKey = DependencyProperty.RegisterReadOnly(
            "GaugeNameMargin",
            typeof(Thickness),
            typeof(Gauge),
            new PropertyMetadata(new Thickness(0, 55, 0, 0)));
        public static readonly DependencyProperty GaugeNameMarginProperty = _gaugeNameMarginKey.DependencyProperty;
        public Thickness GaugeNameMargin
        {
            get => (Thickness)GetValue(GaugeNameMarginProperty);
            private set => SetValue(_gaugeNameMarginKey, value);
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _unitDisplayAlignmentKey = DependencyProperty.RegisterReadOnly(
            "UnitDisplayAlignment",
            typeof(VerticalAlignment),
            typeof(Gauge),
            new PropertyMetadata(VerticalAlignment.Bottom));
        public static readonly DependencyProperty UnitDisplayAlignmentProperty = _unitDisplayAlignmentKey.DependencyProperty;
        public VerticalAlignment UnitDisplayAlignment
        {
            get => (VerticalAlignment)GetValue(UnitDisplayAlignmentProperty);
            private set => SetValue(_unitDisplayAlignmentKey, value);
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _unitDisplayMarginKey = DependencyProperty.RegisterReadOnly(
            "UnitDisplayMargin",
            typeof(Thickness),
            typeof(Gauge),
            new PropertyMetadata(new Thickness(0, 0, 0, 20)));
        public static readonly DependencyProperty UnitDisplayMarginProperty = _unitDisplayMarginKey.DependencyProperty;
        public Thickness UnitDisplayMargin
        {
            get => (Thickness)GetValue(UnitDisplayMarginProperty);
            private set => SetValue(_unitDisplayMarginKey, value);
        }

        #endregion

        public IGauge Device => this;

        public event EventHandler Dirty;

        //---------------------------------------------------------------------
        static Gauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Gauge), new FrameworkPropertyMetadata(typeof(Gauge)));

            BackgroundProperty.AddOwner(typeof(Gauge), new FrameworkPropertyMetadata(OnPropertyDirty));
            ForegroundProperty.AddOwner(typeof(Gauge), new FrameworkPropertyMetadata(OnPropertyDirty));
        }

        //---------------------------------------------------------------------
        public Gauge()
        {
            Loaded += (s, e) => DidLoad();
        }

        //---------------------------------------------------------------------
        public void ClearOverflow()
        {
            Overflow = false;
        }

        //---------------------------------------------------------------------
        public virtual IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return _additionalIDs.Keys;
        }

        //---------------------------------------------------------------------
        public virtual IEnumerable<ZProgID> GetProgIDs()
        {
            return Array.Empty<ZProgID>();
        }

        //---------------------------------------------------------------------
        public virtual void ResetValue()
        {
            Binding b = BindingOperations.GetBinding(this, ValueProperty);
            MultiBinding mb = BindingOperations.GetMultiBinding(this, ValueProperty);
            if (b is null && mb is null)
            {
                Value = 0;
            }
        }

        //---------------------------------------------------------------------
        public void SetAdditionalIDs(IEnumerable<ZFtdID> collection)
        {
            List<ZFtdID> temp = new(_additionalIDs.Keys);
            temp.AddRange(collection);

            _additionalIDs.Clear();

            foreach (ZFtdID id in temp.Distinct())
            {
                _additionalIDs[id] = 0.0;
            }
        }

        //---------------------------------------------------------------------
        public virtual bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            bool res = false;

            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID)
                {
                    try
                    {
                        Value = p.GetValue<float>() * ValueMultiplier;
                    }
                    catch { }
                }

                if (_additionalIDs.ContainsKey(p.ID))
                {
                    _additionalIDs[p.ID] = p.GetValue<float>() * ValueMultiplier;
                    res = true;
                }
            }

            return res;
        }

        //---------------------------------------------------------------------
        public virtual void SetProgData(ProgDataReceivedEventArgs e)
        { }

        //---------------------------------------------------------------------
        public virtual void DidLoad()
        {
            IndicatorPos = CalcNeedlePos(IndicatorValue);
            NeedlePos = CalcNeedlePos(Value);
            RaiseEvent(new RoutedEventArgs(GaugeEventsManager.RegisterGaugeEvent, this));
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _dial = Template.FindName("PART_Dial", this) as Dial;
            }

            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);
        }

        //---------------------------------------------------------------------
        protected virtual string GetGaugeName()
        {
            if (GetType().GetCustomAttributes(typeof(DisplayNameAttribute), true).FirstOrDefault() is DisplayNameAttribute dna)
            {
                return dna.DisplayName;
            }
            else
            {
                return GetType().Name;
            }
        }

        //---------------------------------------------------------------------
        protected void OnDirty()
        {
            Dirty?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private static void OnClassicStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge)?.OnClassicStyleChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnClassicStyleChanged(bool value)
        {
            if (_dial is RoundDial)
            {
                if (value)
                {
                    ApplyClassicStyle();
                }
                else
                {
                    ApplyDefaultStyle();
                }
                OnDirty();
            }
        }

        //---------------------------------------------------------------------
        private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnMaximumChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        protected virtual void OnMaximumChanged(double value)
        {
            if (Value > value)
            {
                Value = value;
            }
            else
            {
                NeedlePos = CalcNeedlePos(Value);
            }

            if (IndicatorValue > value)
            {
                IndicatorValue = value;
            }
            else
            {
                IndicatorPos = CalcNeedlePos(IndicatorValue);
            }
        }

        //---------------------------------------------------------------------
        private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnMinimumChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        protected virtual void OnMinimumChanged(double value)
        {
            if (Value < value)
            {
                Value = value;
            }
            else
            {
                NeedlePos = CalcNeedlePos(Value);
            }

            if (IndicatorValue < value)
            {
                IndicatorValue = value;
            }
            else
            {
                IndicatorPos = CalcNeedlePos(IndicatorValue);
            }
        }

        //---------------------------------------------------------------------
        private static void OnIndicatorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnIndicatorChanged((IndicatorType)e.NewValue);
        }

        //---------------------------------------------------------------------
        protected virtual void OnIndicatorChanged(IndicatorType value)
        { }

        //---------------------------------------------------------------------
        private static void OnIndicatorValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnIndicatorValueChanged((double)e.NewValue);
        }

        //---------------------------------------------------------------------
        protected void OnIndicatorValueChanged(double newValue)
        {
            IndicatorPos = CalcNeedlePos(newValue);
        }

        //---------------------------------------------------------------------
        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnValueChanged((double)e.OldValue, (double)e.NewValue);
        }

        //---------------------------------------------------------------------
        protected virtual void OnValueChanged(double oldValue, double newValue)
        {
            NeedlePos = CalcNeedlePos(newValue);
        }

        //---------------------------------------------------------------------
        private static void OnDialAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnDialAngleChanged();
        }

        //---------------------------------------------------------------------
        private void OnDialAngleChanged()
        {
            NeedlePos = CalcNeedlePos(Value);
            IndicatorPos = CalcNeedlePos(IndicatorValue);
        }

        //---------------------------------------------------------------------
        private static void OnIsSteuerwagenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge).OnIsSteuerwagenChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        protected virtual void OnIsSteuerwagenChanged(bool value)
        {
            OnDirty();
        }

        //---------------------------------------------------------------------
        private static void OnPropertyDirty(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge)?.OnDirty();
        }

        //---------------------------------------------------------------------
        private void ApplyClassicStyle()
        {
            if (_dial is RoundDial dial && !_designTemplateActive) // 8.0.4: Design-Vorlage bringt eigene Skala mit
            {
                dial.DrawDialRange = false;
                dial.LabelPosition = LabelPosition.Inside;

                GaugeThemeManager.ApplyTheme_(this, GaugeTheme.WhiteOnBlack);
                _bakHasDigitalDisplay = HasDigitalDisplay;
                HasDigitalDisplay = false;
                HasOverflowLED = false;
                NeedleColor = Application.Current.FindResource(GaugeColors.Needle_RedBrushKey) as Brush;
                NeedleFace = NeedleFaceType.VDO;
                Padding = new Thickness(2);
                SmallTickLength = 16;
                TickLength = 19;
                GaugeNameAlignment = VerticalAlignment.Bottom;
                GaugeNameMargin = new Thickness(0, 0, 0, 16);
                UnitDisplayMargin = new Thickness(0, 0, 0, 60);
            }
        }

        //---------------------------------------------------------------------
        private void ApplyDefaultStyle()
        {
            if (_dial is RoundDial dial && !_designTemplateActive) // 8.0.4: Design-Vorlage bringt eigene Skala mit
            {
                dial.DrawDialRange = true;
                dial.LabelPosition = LabelPosition.Outside;

                GaugeThemeManager.ApplyTheme_(this, GaugeThemeManager.GetDefaultTheme(this));
                HasDigitalDisplay = _bakHasDigitalDisplay;
                Padding = new Thickness(40);
                NeedleColor = Application.Current.FindResource(GaugeColors.Needle_YellowBrushKey) as Brush;
                NeedleFace = NeedleFaceType.Simple;
                SmallTickLength = 4;
                TickLength = 6;
                GaugeNameAlignment = VerticalAlignment.Top;
                GaugeNameMargin = new Thickness(0, 55, 0, 0);
                UnitDisplayMargin = new Thickness(0, 0, 0, 20);
            }
        }

        //---------------------------------------------------------------------
        protected virtual double CalcNeedlePos(double value)
        {
            double r = (value - Minimum) / (Maximum - Minimum);
            if (r < 0 || r > 1.0)
            {
                Overflow = true;
            }
            r = Math.Max(0.0, Math.Min(1.0, r));
            return DialStartAngle + (DialEndAngle - DialStartAngle) * r;
        }

        //---------------------------------------------------------------------
        private static void OnNeedleColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Gauge)?.OnNeedleColorChanged();
        }

        //---------------------------------------------------------------------
        private void OnNeedleColorChanged()
        {
            OnDirty();
        }
    }
}
