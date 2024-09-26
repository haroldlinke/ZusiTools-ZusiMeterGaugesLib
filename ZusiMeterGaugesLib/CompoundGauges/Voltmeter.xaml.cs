using System.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Voltmeter.xaml
    /// </summary>
    public partial class Voltmeter : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Voltmeter()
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
                case 0: // Fahrleitungsspannung
                    device.GaugeName = "Fahrleitung";
                    device.DialScale = 1000;
                    device.Maximum = 18000;
                    device.LabelingFrequency = 2;
                    device.TickFrequency = 1000;
                    device.SmallTickFrequency = 500;
                    device.Unit = MeasuringUnit.Voltagex1000;
                    break;
                case 1: // Motorspannung
                    device.GaugeName = "Motor";
                    device.DialScale = 1;
                    device.Maximum = 600;
                    device.LabelingFrequency = 1;
                    device.TickFrequency = 100;
                    device.SmallTickFrequency = 20;
                    device.Unit = MeasuringUnit.Voltage;
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
