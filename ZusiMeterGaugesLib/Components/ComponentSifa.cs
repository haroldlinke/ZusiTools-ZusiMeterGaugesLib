using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Components
{
    [DisplayName("Baugruppe Sifa")]
    public class ComponentSifa : ComponentControl
    {
        private readonly Sifa _sifa = new();

        //---------------------------------------------------------------------
        public static DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentSifa),
            new PropertyMetadata(ZFtdID.StatusSifa));
        [Category("Component")]
        public override ZFtdID FtdID
        {
            get { return (ZFtdID)GetValue(FtdIDProperty); }
            set { SetValue(FtdIDProperty, value); }
        }

        //---------------------------------------------------------------------
        static ComponentSifa()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentSifa), new FrameworkPropertyMetadata(typeof(ComponentSifa)));
        }

        //---------------------------------------------------------------------
        public ComponentSifa()
        {
            DataContext = _sifa;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == FtdID && p.Value is Sifa s)
                {
                    _sifa.Update(s);
                }
            }

            return false;
        }
    }
}
