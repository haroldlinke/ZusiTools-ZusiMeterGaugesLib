using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Flowmeter.xaml
    /// </summary>
    public partial class FlowmeterA : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public FlowmeterA()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id = ZFtdID.None;

            device.ClearOverflow();

            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)value);
#if false
                GaugeThemeManager.SetTheme(device, (value & 1) != 0 ? GaugeTheme.Steuerwagen : GaugeThemeManager.GetDefaultTheme(device));
#endif
            switch (value >> 1)
            {
                case 0: // Motorlast
                    device.GaugeName = "Motorlast";
                    break;
                case 1: // Bremskraftsoll
                    device.GaugeName = "Zug/Brems- kraftsoll";
                    break;
                case 2: // Bremskraftsoll absolut
                    device.GaugeName = "Zug/Brems- kraftsoll abs.";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
