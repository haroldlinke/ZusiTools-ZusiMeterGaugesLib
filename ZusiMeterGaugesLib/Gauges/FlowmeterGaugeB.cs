using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Flowmeter")]
    public class FlowmeterGaugeB : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.LuftstromFbv,
            ZFtdID.LuftstromZbv
        };

        //---------------------------------------------------------------------
        static FlowmeterGaugeB()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FlowmeterGaugeB), new FrameworkPropertyMetadata(typeof(FlowmeterGaugeB)));
        }

        //---------------------------------------------------------------------
        public FlowmeterGaugeB()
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
