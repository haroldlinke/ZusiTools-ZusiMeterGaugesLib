using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Extensions;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Managers;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.Gauges
{
    public class ControlLamp : ContentControl, IGauge, IGaugeControl
    {
        private ControlLamp _dependentLamp;
        private readonly bool[] _status = new bool[] { false, false };
        private readonly Sifa _sifa = new();
        private int _curOn = 0;

        protected bool _lmbDown;

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyCanOn = DependencyProperty.RegisterReadOnly(
            "CanOn",
            typeof(bool),
            typeof(ControlLamp),
            new PropertyMetadata(true));
        public static readonly DependencyProperty CanOnProperty = _keyCanOn.DependencyProperty;
        public bool CanOn
        {
            get => (bool)GetValue(CanOnProperty);
            protected set => SetValue(_keyCanOn, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            "Color",
            typeof(ControlLampColor),
            typeof(ControlLamp),
            new PropertyMetadata(ControlLampColor.White, (d, e) => (d as ControlLamp).OnDirty()));
        [Category("ControlLamp")]
        public ControlLampColor Color
        {
            get => (ControlLampColor)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            "CornerRadius",
            typeof(CornerRadius),
            typeof(ControlLamp),
            new PropertyMetadata(new CornerRadius(6)));
        [Category("ControlLamp")]
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ControlLamp),
            new PropertyMetadata(ZFtdID.None));
        [Category("ControlLamp")]
        public ZFtdID FtdID
        {
            get => (ZFtdID)GetValue(FtdIDProperty);
            set => SetValue(FtdIDProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty InnerFrameThicknessProperty = DependencyProperty.Register(
            "InnerFrameThickness",
            typeof(Thickness),
            typeof(ControlLamp),
            new PropertyMetadata(new Thickness(1)));
        [Category("ControlLamp")]
        public Thickness InnerFrameThickness
        {
            get => (Thickness)GetValue(InnerFrameThicknessProperty);
            set => SetValue(InnerFrameThicknessProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty InnerFrameCornerRadiusProperty = DependencyProperty.Register(
            "InnerFrameCornerRadius",
            typeof(CornerRadius),
            typeof(ControlLamp),
            new PropertyMetadata(new CornerRadius(2)));
        [Category("ControlLamp")]
        public CornerRadius InnerFrameCornerRadius
        {
            get => (CornerRadius)GetValue(InnerFrameCornerRadiusProperty);
            set => SetValue(InnerFrameCornerRadiusProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MiddleFrameThicknessProperty = DependencyProperty.Register(
            "MiddleFrameThickness",
            typeof(Thickness),
            typeof(ControlLamp),
            new PropertyMetadata(new Thickness(1)));
        [Category("ControlLamp")]
        public Thickness MiddleFrameThickness
        {
            get => (Thickness)GetValue(MiddleFrameThicknessProperty);
            set => SetValue(MiddleFrameThicknessProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MiddleFrameCornerRadiusProperty = DependencyProperty.Register(
            "MiddleFrameCornerRadius",
            typeof(CornerRadius),
            typeof(ControlLamp),
            new PropertyMetadata(new CornerRadius(3)));
        [Category("ControlLamp")]
        public CornerRadius MiddleFrameCornerRadius
        {
            get => (CornerRadius)GetValue(MiddleFrameCornerRadiusProperty);
            set => SetValue(MiddleFrameCornerRadiusProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MiddleFrameLitProperty = DependencyProperty.Register(
            "MiddleFrameLit",
            typeof(bool),
            typeof(ControlLamp),
            new PropertyMetadata(false));
        [Category("ControlLamp")]
        public bool MiddleFrameLit
        {
            get => (bool)GetValue(MiddleFrameLitProperty);
            set => SetValue(MiddleFrameLitProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty OffBrushProperty = DependencyProperty.Register(
            "OffBrush",
            typeof(Brush),
            typeof(ControlLamp),
            new PropertyMetadata(null));
        public Brush OffBrush
        {
            get => (Brush)GetValue(OffBrushProperty);
            set => SetValue(OffBrushProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty OffBackgroundBrushProperty = DependencyProperty.Register(
            "OffBackgroundBrush",
            typeof(Brush),
            typeof(ControlLamp),
            new PropertyMetadata(null));
        public Brush OffBackgroundBrush
        {
            get => (Brush)GetValue(OffBackgroundBrushProperty);
            set => SetValue(OffBackgroundBrushProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty OnProperty = DependencyProperty.Register(
            "On",
            typeof(bool?),
            typeof(ControlLamp),
            new PropertyMetadata(false));
        [Category("ControlLamp")]
        public bool? On
        {
            get => (bool?)GetValue(OnProperty);
            set => SetValue(OnProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            "Status",
            typeof(StatusMelder),
            typeof(ControlLamp),
            new PropertyMetadata(StatusMelder.Unknown, OnStatusChanged));
        [Category("ControlLamp")]
        public StatusMelder Status
        {
            get => (StatusMelder)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StatusMelderFtdIDProperty = DependencyProperty.Register(
            "StatusMelderFtdID",
            typeof(ZFtdID),
            typeof(ControlLamp),
            new PropertyMetadata(ZFtdID.None));
        [Category("ControlLamp")]
        public ZFtdID StatusMelderFtdID
        {
            get => (ZFtdID)GetValue(StatusMelderFtdIDProperty);
            set => SetValue(StatusMelderFtdIDProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SteuerwagenIDProperty = DependencyProperty.Register(
            "SteuerwagenID",
            typeof(ZFtdID),
            typeof(ControlLamp),
            new PropertyMetadata(ZFtdID.None));
        [Category("ControlLamp")]
        public ZFtdID SteuerwagenID
        {
            get => (ZFtdID)GetValue(SteuerwagenIDProperty);
            set => SetValue(SteuerwagenIDProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TextModeProperty = DependencyProperty.Register(
            "TextMode",
            typeof(bool),
            typeof(ControlLamp),
            new PropertyMetadata(false));
        [Category("ControlLamp")]
        public bool TextMode
        {
            get => (bool)GetValue(TextModeProperty);
            set => SetValue(TextModeProperty, value);
        }

        //---------------------------------------------------------------------
        public string GaugeName => $"Melder {Content}";

        //---------------------------------------------------------------------
        public event EventHandler Dirty;

        //---------------------------------------------------------------------
        public ControlLamp DependentLamp
        {
            get => _dependentLamp;
            set => _dependentLamp = value;
        }

        //---------------------------------------------------------------------
        public IGauge Device => this;

        //---------------------------------------------------------------------
        static ControlLamp()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ControlLamp), new FrameworkPropertyMetadata(typeof(ControlLamp)));
        }

        //---------------------------------------------------------------------
        public ControlLamp()
        {
            Loaded += (s, e) => DidLoad();
            MouseLeftButtonDown += ControlLamp_MouseLeftButtonDown;
            MouseLeftButtonUp += ControlLamp_MouseLeftButtonUp;
        }

        //---------------------------------------------------------------------
        public virtual IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return SteuerwagenID != ZFtdID.None ? new ZFtdID[] { SteuerwagenID } : Array.Empty<ZFtdID>();
        }

        //---------------------------------------------------------------------
        public IEnumerable<ZProgID> GetProgIDs() => Array.Empty<ZProgID>();

        //---------------------------------------------------------------------
        public virtual void DidLoad()
        {
            RaiseEvent(new RoutedEventArgs(GaugeEventsManager.RegisterGaugeEvent, this));
        }

        //---------------------------------------------------------------------
        public virtual void ResetValue()
        {
            Binding b = BindingOperations.GetBinding(this, OnProperty);
            if (b is not null)
            {

            }
            else
            {
                On = _status[0] = _status[1] = false;
            }
        }

        //---------------------------------------------------------------------
        public virtual bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                // Spezialbehandlung: Sifa als Melder
                if (FtdID == ZFtdID.StatusSifa && p.ID == FtdID)
                {
                    _sifa.Update(p.Value as Sifa);
                    On = _status[0] = _status[1] = _sifa.LMSifa;
                }
                else
                {
                    int ix = p.ID == FtdID ? 0 : p.ID == SteuerwagenID ? 1 : -1;
                    if (ix >= 0)
                    {
                        bool b = p.GetValue<bool>();
                        _status[ix] = b;
                        if (_curOn == ix)
                        {
                            On = b;
                        }
                    }
                }
            }

            return false;
        }

        //---------------------------------------------------------------------
        public void SetProgData(ProgDataReceivedEventArgs e)
        { }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);
        }

        //---------------------------------------------------------------------
        protected void OnDirty()
        {
            Dirty?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ControlLamp).OnStatusChanged((StatusMelder)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnStatusChanged(StatusMelder status)
        {
            switch (status)
            {
                case StatusMelder.Unknown:
                case StatusMelder.On:
                    CanOn = true;
                    break;
                case StatusMelder.Off:
                    CanOn = false;
                    break;
                case StatusMelder.Flashing:
                    CanOn = true;
                    break;
            }
        }

        //---------------------------------------------------------------------
        private void ControlLamp_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!_lmbDown)
            {
                _lmbDown = true;
                if (SteuerwagenID != ZFtdID.None)
                {
                    _curOn = (_curOn + 1) & 1;
                    On = _status[_curOn];
                    MiddleFrameLit = _curOn == 1;
                    OnDirty();
                    e.Handled = true;
                }
            }
            AppHelper.BringZusiToFront();
        }

        //---------------------------------------------------------------------
        private void ControlLamp_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _lmbDown = false;
        }
    }
}
