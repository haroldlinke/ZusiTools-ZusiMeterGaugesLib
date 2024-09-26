using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalChronometer.xaml
    /// </summary>
    public partial class DigitalChronometer : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalChronometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            switch ((value >> 1) & 1)
            {
                case 0: // Datumsanzeige
                    device.WatchDisplay = WatchDisplayType.Date;
                    break;
                case 1: // keine Datumsanzeige
                    device.WatchDisplay = WatchDisplayType.Time;
                    break;
            }
        }
    }
}
