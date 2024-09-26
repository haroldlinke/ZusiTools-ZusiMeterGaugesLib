using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Manometer.xaml
    /// </summary>
    public partial class Manometer : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Manometer()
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
                case 0: // Druck Hauptluftleitung
                    device.FtdID = id = ZFtdID.DruckHauptluftleitung;
                    device.DialStartAngle = -135;
                    device.DialEndAngle = 135;
                    device.GaugeName = "HLL";
                    device.LabelingFrequency = 1;
                    device.Maximum = 12;
                    device.SmallTickFrequency = 0.2;
                    device.TickFrequency = 1;
                    device.HasPassepartout = false;
                    break;
                case 1: // Druck Hauptluftbehaelter
                    device.FtdID = id = ZFtdID.DruckHauptLuftBehaelter;
                    device.DialStartAngle = -135;
                    device.DialEndAngle = 135;
                    device.GaugeName = "HBL";
                    device.LabelingFrequency = 1;
                    device.Maximum = 12;
                    device.SmallTickFrequency = 0.2;
                    device.TickFrequency = 1;
                    device.HasPassepartout = false;
                    break;
                case 2: // Druck Hilfsluftbehaelter
                    device.FtdID = id = ZFtdID.DruckHilfsluftbehaelter;
                    device.DialStartAngle = -135;
                    device.DialEndAngle = 135;
                    device.GaugeName = "Hilfsluft behälter";
                    device.LabelingFrequency = 1;
                    device.Maximum = 12;
                    device.SmallTickFrequency = 0.2;
                    device.TickFrequency = 1;
                    device.HasPassepartout = false;
                    break;
                case 3: // Druck Bremszylinder mit Passepartout
                    device.FtdID = id = ZFtdID.DruckBremszylinder;
                    device.DialStartAngle = -78;
                    device.DialEndAngle = 78;
                    device.GaugeName = "Bremszylinder";
                    device.LabelingFrequency = 1;
                    device.Maximum = 4;
                    device.SmallTickFrequency = 0.1;
                    device.TickFrequency = 1;
                    device.HasPassepartout = true;
                    break;
                case 4: // Druck Bremszylinder als Vollinstrument
                    device.FtdID = id = ZFtdID.DruckBremszylinder;
                    device.DialStartAngle = -135;
                    device.DialEndAngle = 135;
                    device.GaugeName = "Bremszylinder";
                    device.LabelingFrequency = 1;
                    device.Maximum = 12;
                    device.SmallTickFrequency = 0.2;
                    device.TickFrequency = 1;
                    device.HasPassepartout = false;
                    break;
                case 5: // Soll Druck Hauptluftleitung
                    device.FtdID = id = ZFtdID.Solldruck_Hauptluftleitung;
                    device.DialStartAngle = -135;
                    device.DialEndAngle = 135;
                    device.GaugeName = "Solldruck HLL";
                    device.LabelingFrequency = 1;
                    device.Maximum = 12;
                    device.SmallTickFrequency = 0.2;
                    device.TickFrequency = 1;
                    device.HasPassepartout = false;
                    break;
                case 6: // Druck Zeitbehälter
                    device.FtdID = id = ZFtdID.DruckZeitbehaelter;
                    device.DialStartAngle = -78;
                    device.DialEndAngle = 78;
                    device.GaugeName = "Zeitbehälter";
                    device.LabelingFrequency = 2;
                    device.Maximum = 2;
                    device.SmallTickFrequency = 0.1;
                    device.TickFrequency = 0.2;
                    device.HasPassepartout = true;
                    break;

            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
