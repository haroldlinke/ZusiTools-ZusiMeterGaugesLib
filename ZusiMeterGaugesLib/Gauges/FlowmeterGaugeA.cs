using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Flowmeter")]
    public class FlowmeterGaugeA : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.MotorlastNormiert,
            ZFtdID.SteuerwagenMotorlastNormiert,
            ZFtdID.ZugBremskraftSollNormiert,
            ZFtdID.SteuerwagenZugBremskraftSollNormiert,
            ZFtdID.ZugBremskraftSollAbsolutNormiert,
            ZFtdID.SteuerwagenZugBremskraftSollAbsolutNormiert
        };

        //---------------------------------------------------------------------
        static FlowmeterGaugeA()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FlowmeterGaugeA), new FrameworkPropertyMetadata(typeof(FlowmeterGaugeA)));
        }

        //---------------------------------------------------------------------
        public FlowmeterGaugeA()
        {
            SetAdditionalIDs(_ids);
        }

        //---------------------------------------------------------------------
        public void UpdateValue(ZFtdID id)
        {
            if (_additionalIDs.ContainsKey(id))
            {
                Value = _additionalIDs[id];
            }
        }
    }
}
