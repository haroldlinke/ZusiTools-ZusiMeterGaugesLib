using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalGyrometer.xaml
    /// </summary>
    public partial class DigitalGyrometer : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalGyrometer()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)value & 1);
            device.UpdateValue(id);
        }
    }
}
