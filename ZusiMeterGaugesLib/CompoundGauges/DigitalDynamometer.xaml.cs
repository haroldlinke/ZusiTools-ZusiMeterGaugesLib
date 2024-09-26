using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalDynamometer.xaml
    /// </summary>
    public partial class DigitalDynamometer : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalDynamometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint selectedNotch)
        {
            uint sn = Math.Min(selectedNotch, 8);
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
            switch (selectedNotch >> 1)
            {
                case 0: // Zugkraft gesamt
                    device.GaugeName = "Zugkraft Gesamt";
                    break;
                case 1: // Zugkraft pro Achse
                    device.GaugeName = "Zugkraft pro Achse";
                    break;
                case 2: // Zugkraft soll gesamt
                    device.GaugeName = "Zug-/Bremskraftsoll Gesamt";
                    break;
                case 3: // Zugkraft soll pro achse
                    device.GaugeName = "Zug-/Bremskraftsoll pro Achse";
                    break;
                case 4: // Zugkraftvorschlag Autopilot
                    device.GaugeName = "Zugkraftvorschlag Autopilot";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
