using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalTachometer.xaml
    /// </summary>
    public partial class DigitalTachometer : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalTachometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            switch (value >> 1)
            {
                case 0: // aus
                    device.GaugeName = "Geschwindigkeit";
                    device.ExtraSource = TachometerExtraSource.None;
                    break;
                case 1: // Kilometerzähler
                    device.GaugeName = "Geschw./Weg";
                    device.ExtraSource = TachometerExtraSource.KilometerCounter;
                    break;
                case 2: // Streckenhöchstgeschwindigkeit
                    device.GaugeName = "Geschw./max. Geschw.";
                    device.ExtraSource = TachometerExtraSource.TrackMaxSpeed;
                    break;
                case 3: // AFB-Sollgeschwindigkeit
                    device.GaugeName = "Geschw./AFB-Sollgeschw.";
                    device.ExtraSource = TachometerExtraSource.AFBTargetSpeed;
                    break;
            }
        }
    }
}
