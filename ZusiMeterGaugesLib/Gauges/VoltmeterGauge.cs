using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Voltmeter")]
    public class VoltmeterGauge : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.Fahrleitungsspannung,
            ZFtdID.SteuerwagenFahrleitungsspannung,
            ZFtdID.Motorspannung,
            ZFtdID.SteuerwagenMotorspannung
        };

        //---------------------------------------------------------------------
        static VoltmeterGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VoltmeterGauge), new FrameworkPropertyMetadata(typeof(VoltmeterGauge)));
        }

        //---------------------------------------------------------------------
        public VoltmeterGauge()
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
