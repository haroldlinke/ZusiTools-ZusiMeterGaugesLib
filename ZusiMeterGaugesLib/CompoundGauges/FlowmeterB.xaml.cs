using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Flowmeter.xaml
    /// </summary>
    public partial class FlowmeterB : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public FlowmeterB()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id = ZFtdID.None;

            device.ClearOverflow();

            value >>= 1;
            switch (value)
            {
                case 0: // Luftstrom Fbv
                    device.FtdID = id = ZFtdID.LuftstromFbv;
                    device.GaugeName = "Luftstrom Fbv";
                    break;
                case 1: // Luftstrom Zbv
                    device.FtdID = id = ZFtdID.LuftstromZbv;
                    device.GaugeName = "Luftstrom Zbv";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
