using System;
using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalVoltmeter.xaml
    /// </summary>
    public partial class DigitalVoltmeter : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalVoltmeter()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            uint sn = Math.Min(value, 3);
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
            switch (value >> 1)
            {
                case 0: // Fahrleitungsspannung
                    device.GaugeName = "Fahrleitung";
                    break;
                case 1: // Motorspannung
                    device.GaugeName = "Motor";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
