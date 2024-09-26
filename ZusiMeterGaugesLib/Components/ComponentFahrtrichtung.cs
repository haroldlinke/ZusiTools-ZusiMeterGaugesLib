using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Components
{
    [DisplayName("Baugruppe Fahrtrichtung")]
    public class ComponentFahrtrichtung : ComponentControl
    {
        //---------------------------------------------------------------------
        public static DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentFahrtrichtung),
            new PropertyMetadata(ZFtdID.LM_FahrtrichtungM));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get { return (ZFtdID)GetValue(FtdIDProperty); }
            set { SetValue(FtdIDProperty, value); }
        }

        //---------------------------------------------------------------------
        public static DependencyProperty MProperty = DependencyProperty.Register(
            "M",
            typeof(bool),
            typeof(ComponentFahrtrichtung),
            new PropertyMetadata(false));
        [Category("Component")]
        public bool M
        {
            get { return (bool)GetValue(MProperty); }
            set { SetValue(MProperty, value); }
        }

        //---------------------------------------------------------------------
        public static DependencyProperty VProperty = DependencyProperty.Register(
            "V",
            typeof(bool),
            typeof(ComponentFahrtrichtung),
            new PropertyMetadata(false));
        [Category("Component")]
        public bool V
        {
            get { return (bool)GetValue(VProperty); }
            set { SetValue(VProperty, value); }
        }

        //---------------------------------------------------------------------
        public static DependencyProperty ZProperty = DependencyProperty.Register(
            "Z",
            typeof(bool),
            typeof(ComponentFahrtrichtung),
            new PropertyMetadata(false));
        [Category("Component")]
        public bool Z
        {
            get { return (bool)GetValue(ZProperty); }
            set { SetValue(ZProperty, value); }
        }

        //---------------------------------------------------------------------
        static ComponentFahrtrichtung()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentFahrtrichtung), new FrameworkPropertyMetadata(typeof(ComponentFahrtrichtung)));
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return new ZFtdID[] { ZFtdID.LM_FahrtrichtungVor, ZFtdID.LM_FahrtrichtungZurueck };
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                switch (p.ID)
                {
                    case ZFtdID.LM_FahrtrichtungM:
                        M = p.GetValue<bool>();
                        break;
                    case ZFtdID.LM_FahrtrichtungVor:
                        V = p.GetValue<bool>();
                        break;
                    case ZFtdID.LM_FahrtrichtungZurueck:
                        Z = p.GetValue<bool>();
                        break;
                }
            }

            return false;
        }
    }
}
