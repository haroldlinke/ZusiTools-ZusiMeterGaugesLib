using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Components
{
    [DisplayName("Baugruppe Notbremssystem")]
    public class ComponentNotbremssystem : ComponentControl
    {
        private readonly Notbremssystem _notbremsSystem = new Notbremssystem();

        //---------------------------------------------------------------------
        public static DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentNotbremssystem),
            new PropertyMetadata(ZFtdID.StatusNotbremssystem));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get { return (ZFtdID)GetValue(FtdIDProperty); }
            set { }
        }

        //---------------------------------------------------------------------
        static ComponentNotbremssystem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentNotbremssystem), new FrameworkPropertyMetadata(typeof(ComponentNotbremssystem)));
        }

        //---------------------------------------------------------------------
        public ComponentNotbremssystem()
        {
            DataContext = _notbremsSystem;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID && p.Value is Notbremssystem n)
                {
                    _notbremsSystem.Update(n);
                }
            }

            return false;
        }
    }
}
