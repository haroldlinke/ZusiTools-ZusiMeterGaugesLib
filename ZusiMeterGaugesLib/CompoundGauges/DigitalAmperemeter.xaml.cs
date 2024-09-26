using System;
using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalAmperemeter.xaml
    /// </summary>
    public partial class DigitalAmperemeter : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalAmperemeter()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id;

            uint sn = Math.Min(value, 3);
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
            switch (value >> 1)
            {
                case 0: // Oberstrom
                    device.GaugeName = "Oberstrom";
                    break;
                case 1: // Motorstrom
                    device.GaugeName = "Motorstrom";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
