using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Torquemeter")]
    public class TorquemeterGauge : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.Motordrehmoment,
            ZFtdID.SteuerwagenMotordrehmoment
        };

        //---------------------------------------------------------------------
        static TorquemeterGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TorquemeterGauge), new FrameworkPropertyMetadata(typeof(TorquemeterGauge)));
        }

        //---------------------------------------------------------------------
        public TorquemeterGauge()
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
