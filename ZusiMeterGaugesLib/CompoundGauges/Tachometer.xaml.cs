using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für UserControl3.xaml
    /// </summary>
    public partial class Tachometer : UserControl, IGaugeControl, IDialRange
    {
        private static readonly double[] _maxima =
        {
            100, 120, 140, 160, 200, 250, 300
        };

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasKilometerCounterProperty = DependencyProperty.Register(
            "HasKilometerCounter",
            typeof(bool),
            typeof(Tachometer),
            new PropertyMetadata(false));
        [Category("Tachometer")]
        public bool HasKilometerCounter
        {
            get { return (bool)GetValue(HasKilometerCounterProperty); }
            set { SetValue(HasKilometerCounterProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IndicatorProperty = DependencyProperty.Register(
            "Indicator",
            typeof(IndicatorType),
            typeof(Tachometer),
            new PropertyMetadata(IndicatorType.Off));
        [Category("Tachometer")]
        public IndicatorType Indicator
        {
            get { return (IndicatorType)GetValue(IndicatorProperty); }
            set { SetValue(IndicatorProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MaximaProperty = DependencyProperty.Register(
            "Maxima",
            typeof(List<double>),
            typeof(Tachometer),
            new PropertyMetadata(_maxima.ToList(), OnMaximaChanged, OnCoerceMaxima));
        [Category("Tachometer")]
        public List<double> Maxima
        {
            get { return (List<double>)GetValue(MaximaProperty); }
            set { SetValue(MaximaProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedMaximumProperty = DependencyProperty.Register(
            "SelectedMaximum",
            typeof(uint),
            typeof(Tachometer),
            new PropertyMetadata(0u, OnSelectedMaximumChanged, OnCoerceSelectedMaximum));
        [Category("Tachometer")]
        public uint SelectedMaximum
        {
            get { return (uint)GetValue(SelectedMaximumProperty); }
            set { SetValue(SelectedMaximumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedVariantProperty = DependencyProperty.Register(
            "SelectedVariant",
            typeof(uint),
            typeof(Tachometer),
            new PropertyMetadata(0u, (d, e) => (d as Tachometer).OnDirty()));
        public uint SelectedVariant
        {
            get { return (uint)GetValue(SelectedVariantProperty); }
            set { SetValue(SelectedVariantProperty, value); }
        }

        public IGauge Device { get => device; }

        //---------------------------------------------------------------------
        public string GaugeName { get => "Tachometer"; }

        public bool IsSelected { get; set; }

        public event EventHandler Dirty;

        //---------------------------------------------------------------------
        public Tachometer()
        {
            InitializeComponent();
            Loaded += (s, e) => DidLoad();
        }

        //---------------------------------------------------------------------
        protected void OnDirty()
        {
            Dirty?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void KnobVariants_SelectedNotchChanged(object sender, SelectedNotchEventArgs e)
        {
            device.HasKilometerCounter = e.SelectedNotch == 0;
        }

        //---------------------------------------------------------------------
        private void PlusMinusKnob_Tick(object sender, PlusMinusKnobEventArgs e)
        {
            device.ClearOverflow();

            if (e.Upwards)
            {
                if ((int)SelectedMaximum < (_maxima.Length - 1))
                {
                    device.Maximum = _maxima[++SelectedMaximum];
                }
            }
            else
            {
                if (SelectedMaximum > 0)
                {
                    device.Maximum = _maxima[--SelectedMaximum];
                }
            }
        }

        //---------------------------------------------------------------------
        private void DidLoad()
        {
            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);

            gt?.ApplyTemplate(device);

            double m = device.Maximum;
            if (m != _maxima[SelectedMaximum])
            {
                bool done = false;
                for (int i = 0; i < _maxima.Length; i++)
                {
                    if (_maxima[i] == m)
                    {
                        SelectedMaximum = (uint)i;
                        done = true;
                        break;
                    }
                }
                if (!done)
                {
                    device.Maximum = _maxima[0];
                }
            }
        }

        //---------------------------------------------------------------------
        private static void OnMaximaChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Tachometer).OnMaximaChanged((List<double>)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnMaximaChanged(List<double> value)
        {
            if (SelectedMaximum >= value.Count)
                SelectedMaximum = (uint)Math.Max(0, value.Count - 1);
        }

        //---------------------------------------------------------------------
        private static object OnCoerceMaxima(DependencyObject d, object baseValue)
        {
            return OnCoerceMaxima((List<double>)baseValue);
        }

        //---------------------------------------------------------------------
        private static List<double> OnCoerceMaxima(List<double> baseValue)
        {
            return baseValue is null || baseValue.Count < 1 ? _maxima.ToList() : baseValue;
        }

        //---------------------------------------------------------------------
        private static object OnCoerceSelectedMaximum(DependencyObject d, object baseValue)
        {
            return (d as Tachometer).OnCoerceSelectedMaximum((uint)baseValue);
        }

        //---------------------------------------------------------------------
        private uint OnCoerceSelectedMaximum(uint baseValue)
        {
            return (uint)Math.Max(0, Math.Min(Maxima.Count - 1, (int)baseValue));
        }

        //---------------------------------------------------------------------
        private static void OnSelectedMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as Tachometer).OnSelectedMaximumChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnSelectedMaximumChanged(uint value)
        {
            OnDirty();
            device.Maximum = _maxima[value];
        }
    }
}
