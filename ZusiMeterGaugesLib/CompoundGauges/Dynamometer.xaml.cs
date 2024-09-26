using System;
using System.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Dynamometer.xaml
    /// </summary>
    public partial class Dynamometer : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Dynamometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id = ZFtdID.None;

            device.ClearOverflow();

            uint sn = Math.Min(value, 8);
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
#if false
                GaugeThemeManager.SetTheme(device, (value & 1) != 0 ? GaugeTheme.Steuerwagen : GaugeThemeManager.GetDefaultTheme(device));
#endif
            switch (value >> 1)
            {
                case 0: // Zugkraft gesamt
                    device.GaugeName = "Zugkraft Gesamt";
                    device.DialScale = 1000;
                    device.Maximum = 300000;
                    device.SmallTickFrequency = 10000;
                    device.TickFrequency = 50000;
                    device.Unit = MeasuringUnit.Kraftx1000;
                    break;
                case 1: // Zugkraft pro Achse
                    device.GaugeName = "Zugkraft pro Achse";
                    device.DialScale = 100;
                    device.Maximum = 10000;
                    device.SmallTickFrequency = 500;
                    device.TickFrequency = 1000;
                    device.Unit = MeasuringUnit.Kraftx100;
                    break;
                case 2: // Zugkraft soll gesamt
                    device.GaugeName = "Zugkraftsoll Gesamt";
                    device.DialScale = 1000;
                    device.Maximum = 300000;
                    device.SmallTickFrequency = 10000;
                    device.TickFrequency = 50000;
                    device.Unit = MeasuringUnit.Kraftx1000;
                    break;
                case 3: // Zugkraft soll pro achse
                    device.GaugeName = "Zugkraftsoll pro Achse";
                    device.DialScale = 100;
                    device.Maximum = 10000;
                    device.SmallTickFrequency = 500;
                    device.TickFrequency = 1000;
                    device.Unit = MeasuringUnit.Kraftx100;
                    break;
                case 4: // Zugkraftvorschlag Autopilot
                    device.GaugeName = "Zugkraftvor. Autopilot";
                    device.DialScale = 1000;
                    device.Maximum = 300000;
                    device.SmallTickFrequency = 10000;
                    device.TickFrequency = 50000;
                    device.Unit = MeasuringUnit.Kraftx1000;
                    break;
                case 5: // E-Bremskraft
                    device.GaugeName = "E-Bremskraft";
                    device.DialScale = -1000;
                    device.Maximum = -100000;
                    device.SmallTickFrequency = -5000;
                    device.TickFrequency = -10000;
                    device.Unit = MeasuringUnit.Kraftx1000;
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
