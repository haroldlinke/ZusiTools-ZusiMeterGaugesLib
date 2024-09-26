using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalFahrstufe.xaml
    /// </summary>
    public partial class DigitalFahrstufe : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalFahrstufe()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            device.FtdID = device.GetAdditionalIDs().ElementAt((int)value);
            device.UpdateValue(device.FtdID);
        }
    }
}
