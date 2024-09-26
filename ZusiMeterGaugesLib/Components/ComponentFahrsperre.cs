using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ATC;

namespace ZusiMeterGaugesLib.Components
{
    [DisplayName("Baugruppe Zugbeeinflussung")]
    public class ComponentFahrsperre : ComponentControl
    {
        private readonly AtcFahrsperre _atc = new AtcFahrsperre();

        //---------------------------------------------------------------------
        public static DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentFahrsperre),
            new PropertyMetadata(ZFtdID.StatusZugbeeinflussung));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get => (ZFtdID)GetValue(FtdIDProperty);
            set => SetValue(FtdIDProperty, value);
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _counterIntentionalPassingKey = DependencyProperty.RegisterReadOnly(
            "CounterIntentionalPassing",
            typeof(uint),
            typeof(ComponentFahrsperre),
            new PropertyMetadata(0u));
        public static DependencyProperty CounterIntentionalPassingProperty = _counterIntentionalPassingKey.DependencyProperty;
        public uint CounterIntentionalPassing
        {
            get { return (uint)GetValue(CounterIntentionalPassingProperty); }
            private set { SetValue(_counterIntentionalPassingKey, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _counterUnintentionalPassingKey = DependencyProperty.RegisterReadOnly(
            "CounterUnintentionalPassing",
            typeof(uint),
            typeof(ComponentFahrsperre),
            new PropertyMetadata(0u));
        public static DependencyProperty CounterUnintentionalPassingProperty = _counterUnintentionalPassingKey.DependencyProperty;
        public uint CounterUnintentionalPassing
        {
            get { return (uint)GetValue(CounterUnintentionalPassingProperty); }
            private set { SetValue(_counterUnintentionalPassingKey, value); }
        }

        //---------------------------------------------------------------------
        static ComponentFahrsperre()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentFahrsperre), new FrameworkPropertyMetadata(typeof(ComponentFahrsperre)));
        }

        //---------------------------------------------------------------------
        public ComponentFahrsperre()
        {
            DataContext = _atc;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == ZFtdID.StatusZugbeeinflussung && p.Value is AtcFahrsperre f)
                {
                    _atc.Update(f);
                }
            }

            return false;
        }
    }
}
