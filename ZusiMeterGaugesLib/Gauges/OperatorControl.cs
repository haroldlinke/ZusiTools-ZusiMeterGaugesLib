using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.Gauges
{
    public abstract class OperatorControl : Control, IGauge, IGaugeControl
    {
        //---------------------------------------------------------------------
        public abstract ZFtdID FtdID { get; set; }

        //---------------------------------------------------------------------
        public IGauge Device => this;

        //---------------------------------------------------------------------
        public string GaugeName { get => GetGaugeName(); }

        //---------------------------------------------------------------------
        public event EventHandler Dirty;

        //---------------------------------------------------------------------
        public OperatorControl()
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
        public virtual void ResetValue()
        { }

        //---------------------------------------------------------------------
        public virtual void OnSelectedMaximumChanged(uint value)
        { }

        //---------------------------------------------------------------------
        public virtual bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            return false;
        }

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
        protected void OnDirty()
        {
            Dirty?.Invoke(this, EventArgs.Empty);
        }
    }
}
