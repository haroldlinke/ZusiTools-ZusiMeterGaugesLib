using System.Linq;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Amperemeter.xaml
    /// </summary>
    public partial class Amperemeter : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Amperemeter()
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
                if (!device.ClassicStyle)
                {
                    GaugeThemeManager.SetTheme(device, (value & 1) != 0 ? GaugeTheme.Steuerwagen : GaugeThemeManager.GetDefaultTheme(device));
                }
#endif
            switch (value >> 1)
            {
                case 0: // Oberstrom
                    device.GaugeName = "Oberstrom";
                    device.DialScale = 1;
                    device.Minimum = -10;
                    device.Maximum = 600;
                    device.TickFrequency = 100;
                    device.SmallTickFrequency = 10;
                    device.Unit = MeasuringUnit.Current;
                    break;
                case 1: // Motorstrom
                    device.GaugeName = "Motorstrom";
                    device.DialScale = 1000;
                    device.Minimum = 0;
                    device.Maximum = 14000;
                    device.TickFrequency = 1000;
                    device.SmallTickFrequency = 500;
                    device.Unit = MeasuringUnit.Currentx1000;
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
