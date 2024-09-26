using System.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Accelerometer.xaml
    /// </summary>
    public partial class Accelerometer : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Accelerometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            device.ClearOverflow();

            value >>= 1;
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)value);
            switch (value)
            {
                case 0: // Fahren/Bremsen
                    device.GaugeName = "Fahren Bremsen";
                    device.Unit = MeasuringUnit.Beschleunigung;
                    break;
                case 1: // Seitenbeschleunigung
                    device.GaugeName = "Seitenbeschl.";
                    device.Unit = MeasuringUnit.Beschleunigung;
                    break;
                case 2: // Vertiaklbeschleunigung
                    device.GaugeName = "Vertikal- beschl.";
                    device.Unit = MeasuringUnit.Beschleunigung;
                    break;
                case 3: // Drehbeschleunigung X-Achse
                    device.GaugeName = "Drehbeschl. X-Achse";
                    device.Unit = MeasuringUnit.Drehbeschleunigung;
                    break;
                case 4: // Drehbeschleunigung Y-Achse
                    device.GaugeName = "Drehbeschl. Y-Achse";
                    device.Unit = MeasuringUnit.Drehbeschleunigung;
                    break;
                case 5: // Drehbeschleunigung Z-Achse
                    device.GaugeName = "Drehbeschl. Z-Achse";
                    device.Unit = MeasuringUnit.Drehbeschleunigung;
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
