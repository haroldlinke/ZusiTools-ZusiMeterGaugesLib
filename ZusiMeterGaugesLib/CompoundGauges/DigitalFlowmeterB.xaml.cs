using System;
using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalFlowmeterB.xaml
    /// </summary>
    public partial class DigitalFlowmeterB : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalFlowmeterB()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            value >>= 1;
            uint sn = Math.Min(value, 1);
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
            switch (value)
            {
                case 0: // Luftstrom Fbv
                    device.GaugeName = "Luftstrom Fbv";
                    break;
                case 1: // Luftstrom Zbv
                    device.GaugeName = "Luftstrom Zbv";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
