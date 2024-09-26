using System.Windows;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Uhr.xaml
    /// </summary>
    public partial class Uhr : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Uhr()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            switch ((value >> 1) % 3)
            {
                case 0: // Digitalanzeige aus
                    device.HasDigitalDisplay = false;
                    break;
                case 1: // Digitalanzeige Datum
                    device.HasDigitalDisplay = true;
                    device.WatchDisplay = WatchDisplayType.Date;
                    break;
                case 2: // Digitalanzeige Uhrzeit
                    device.HasDigitalDisplay = true;
                    device.WatchDisplay = WatchDisplayType.Time;
                    break;
            }
        }
    }
}
