using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalMeter.xaml
    /// </summary>
    public partial class DigitalManometer : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalManometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id = ZFtdID.None;

            switch (value >> 1)
            {
                case 0: // Druck Hauptluftleitung
                    device.FtdID = id = ZFtdID.DruckHauptluftleitung;
                    device.GaugeName = "HLL";
                    break;
                case 1: // Druck Hauptluftbehaelter
                    device.FtdID = id = ZFtdID.DruckHauptLuftBehaelter;
                    device.GaugeName = "HBL";
                    break;
                case 2: // Druck Hilfsluftbehaelter
                    device.FtdID = id = ZFtdID.DruckHilfsluftbehaelter;
                    device.GaugeName = "Hilfsluftbehälter";
                    break;
                case 3: // Druck Bremszylinder
                    device.FtdID = id = ZFtdID.DruckBremszylinder;
                    device.GaugeName = "Bremszylinder";
                    break;
                case 4: // Druck Zeitbehälter
                    device.FtdID = id = ZFtdID.DruckZeitbehaelter;
                    device.GaugeName = "Zeitbehälter";
                    break;
                case 5: // SollDruck_Hauptluftleitung
                    device.FtdID = id = ZFtdID.Solldruck_Hauptluftleitung;
                    device.GaugeName = "Soll HLL";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
