using System;
using System.Linq;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalFlowmeter.xaml
    /// </summary>
    public partial class DigitalFlowmeterA : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalFlowmeterA()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            uint sn = Math.Min(value, 5);
            ZFtdID id;
            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)sn);
            switch (value >> 1)
            {
                case 0: // Motorlast
                    device.GaugeName = "Motorlast";
                    break;
                case 1: // Zug-/Bremskraftsoll
                    device.GaugeName = "Zug-/Bremskraftsoll";
                    break;
                case 2: // Zug-/Bremskraftsoll absolut
                    device.GaugeName = "Zug-/Bremskraftsoll absolut";
                    break;
            }
            if (id != ZFtdID.None)
            {
                device.UpdateValue(id);
            }
        }
    }
}
