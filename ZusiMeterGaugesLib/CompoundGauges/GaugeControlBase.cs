using Sovoma.WPF;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    public class GaugeControlBase : UserControl, IGaugeControl
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty CountVariantsProperty = DependencyProperty.Register(
            "CountVariants",
            typeof(uint),
            typeof(GaugeControlBase),
            new PropertyMetadata(0u, (d, e) => (d as GaugeControlBase).HasVariants = (uint)e.NewValue > 0u));
        [Category("Instrument")]
        public uint CountVariants
        {
            get { return (uint)GetValue(CountVariantsProperty); }
            set { SetValue(CountVariantsProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasSteuerwagenButtonProperty = DependencyProperty.Register(
            "HasSteuerwagenButton",
            typeof(bool),
            typeof(GaugeControlBase),
            new PropertyMetadata(true));
        [Category("Instrument")]
        public bool HasSteuerwagenButton
        {
            get { return (bool)GetValue(HasSteuerwagenButtonProperty); }
            set { SetValue(HasSteuerwagenButtonProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyHasVariants = DependencyProperty.RegisterReadOnly(
            "HasVariants",
            typeof(bool),
            typeof(GaugeControlBase),
            new PropertyMetadata(false));
        public static readonly DependencyProperty HasVariantsProperty = _keyHasVariants.DependencyProperty;
        public bool HasVariants
        {
            get { return (bool)GetValue(HasVariantsProperty); }
            private set { SetValue(_keyHasVariants, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsSteuerwagenProperty = DependencyProperty.Register(
            "IsSteuerwagen",
            typeof(bool),
            typeof(GaugeControlBase),
            new PropertyMetadata(false, OnIsSteuerwagenChanged));
        [Category("Instrument")]
        public bool IsSteuerwagen
        {
            get { return (bool)GetValue(IsSteuerwagenProperty); }
            set { SetValue(IsSteuerwagenProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SelectedVariantProperty = DependencyProperty.Register(
            "SelectedVariant",
            typeof(uint),
            typeof(GaugeControlBase),
            new PropertyMetadata(0u, OnSelectedVariantChanged));
        [Category("Instrument")]
        public uint SelectedVariant
        {
            get { return (uint)GetValue(SelectedVariantProperty); }
            set { SetValue(SelectedVariantProperty, value); }
        }

        public IGauge Device { get; private set; }

        public string GaugeName { get => GetGaugeName(); }

        public event EventHandler Dirty;

        //---------------------------------------------------------------------
        public GaugeControlBase()
        {
            Loaded += (s, e) => DidLoad();
        }

        //---------------------------------------------------------------------
        protected virtual void DidLoad()
        {
            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);

            IGauge g = this.FindNamedChild("device") as IGauge;
            if (g is not null)
            {
                gt?.ApplyTemplate(g);
            }
            Device = g;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            IGauge g = null;

            base.OnApplyTemplate();
            if (Template is not null)
            {
                IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
                gt?.ApplyTemplate(this);

                g = Template.FindName("device", this) as IGauge;
                if (g is not null)
                {
                    gt?.ApplyTemplate(g);
                }
            }
            Device = g;
        }

        //---------------------------------------------------------------------
        protected virtual string GetGaugeName()
        {
            if (Device is not null)
            {
                if (Device.GetType().GetCustomAttributes(typeof(DisplayNameAttribute), true).FirstOrDefault() is DisplayNameAttribute dna)
                {
                    return dna.DisplayName;
                }
            }

            return GetType().Name;
        }

        //---------------------------------------------------------------------
        protected void OnDirty()
        {
            Dirty?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        protected virtual void UpdateDevice(uint value)
        { }

        //---------------------------------------------------------------------
        private static void OnIsSteuerwagenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as GaugeControlBase).OnIsSteuerwagenChanged((bool)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnIsSteuerwagenChanged(bool value)
        {
            OnDirty();
            UpdateDevice((SelectedVariant << 1) | (value ? 1u : 0u));
        }

        //---------------------------------------------------------------------
        private static void OnSelectedVariantChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as GaugeControlBase).OnSelectedVariantChanged((uint)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnSelectedVariantChanged(uint value)
        {
            OnDirty();
            UpdateDevice((value << 1) | (IsSteuerwagen ? 1u : 0u));
        }
    }
}
