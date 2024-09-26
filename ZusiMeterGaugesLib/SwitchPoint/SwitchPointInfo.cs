using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.SwitchPoint
{
    public class SwitchPointInfo : OperatorControl
    {
        private readonly Weichen _weichen = new();

        public override ZFtdID FtdID
        {
            get => ZFtdID.StatusWeichen;
            set { }
        }

        private static readonly DependencyPropertyKey _weicheKey = DependencyProperty.RegisterReadOnly(
            "Weiche",
            typeof(Weiche),
            typeof(SwitchPointInfo),
            new PropertyMetadata(null));
        public static readonly DependencyProperty WeicheProperty = _weicheKey.DependencyProperty;
        public Weiche Weiche
        {
            get => (Weiche)GetValue(WeicheProperty);
            private set => SetValue(_weicheKey, value);
        }

        //---------------------------------------------------------------------
        static SwitchPointInfo()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SwitchPointInfo), new FrameworkPropertyMetadata(typeof(SwitchPointInfo)));
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            var pv = (from p in e.Values
                      where p.ID == FtdID
                      select p).FirstOrDefault();
            if (pv is not null)
            {
                _weichen.Update(pv.GetValue<Weichen>());
                Weiche = _weichen.Items.Count > 0 ? _weichen.Items[0] : null;
            }

            return base.SetFtdData(e);
        }
    }
}
