using System.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Gyrometer.xaml
    /// </summary>
    public partial class Gyrometer : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Gyrometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id = ZFtdID.None;

            device.ClearOverflow();

            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)value & 1);
#if false
                GaugeThemeManager.SetTheme(device, (value & 1) != 0 ? GaugeTheme.Steuerwagen : GaugeThemeManager.GetDefaultTheme(device));
#endif
            switch (value >> 1)
            {
                case 0: // Dieselmotor
                    device.DialScale = 100;
                    device.Maximum = 2600;
                    //device.LabelingFrequency = 2;
                    device.TickFrequency = 200;
                    device.SmallTickFrequency = 100;
                    device.Unit = MeasuringUnit.Drehzahlx100;
                    break;
                case 1: // E-Motor
                    device.DialScale = 1;
                    device.Maximum = 50;
                    //device.LabelingFrequency = 1;
                    device.TickFrequency = 10;
                    device.SmallTickFrequency = 1;
                    device.Unit = MeasuringUnit.Drehzahl;
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
