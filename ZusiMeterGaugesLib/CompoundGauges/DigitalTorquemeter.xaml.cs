using System;
using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalTorquemeter.xaml
    /// </summary>
    public partial class DigitalTorquemeter : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalTorquemeter()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            uint sn = Math.Min(value, 1);
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
            device.UpdateValue(id);
        }
    }
}
