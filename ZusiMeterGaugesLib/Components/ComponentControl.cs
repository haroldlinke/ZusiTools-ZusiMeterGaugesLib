using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.Components
{
    public abstract class ComponentControl : Control, IGauge, IGaugeControl
    {
        //---------------------------------------------------------------------
        public abstract ZFtdID FtdID { get; set; }

        public IGauge Device => this;

        public string GaugeName => GetGaugeName();

        [DefaultValue(typeof(uint), "0")]
        public uint SelectedVariant
        {
            get => GetSelectedVariant();
            set => SetSelectedVariant(value);
        }

        //---------------------------------------------------------------------
        public event EventHandler Dirty;

        //---------------------------------------------------------------------
        public ComponentControl()
        {
            Loaded += (s, e) => DidLoad();
        }

        //---------------------------------------------------------------------
        public virtual void DidLoad()
        {
            RaiseEvent(new RoutedEventArgs(GaugeEventsManager.RegisterGaugeEvent, this));
        }

        //---------------------------------------------------------------------
        public virtual IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return new ZFtdID[0];
        }

        //---------------------------------------------------------------------
        public virtual IEnumerable<ZProgID> GetProgIDs()
        {
            return new ZProgID[0];
        }

        //---------------------------------------------------------------------
        public virtual void OnSelectedMaximumChanged(uint value)
        { }

        //---------------------------------------------------------------------
        public virtual void ResetValue()
        { }

        //---------------------------------------------------------------------
        public abstract bool SetFtdData(FtdDataReceivedEventArgs e);

        //---------------------------------------------------------------------
        public virtual void SetProgData(ProgDataReceivedEventArgs e)
        { }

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
        protected virtual uint GetSelectedVariant() => 0u;

        //---------------------------------------------------------------------
        protected virtual void SetSelectedVariant(uint value)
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
    }
}
