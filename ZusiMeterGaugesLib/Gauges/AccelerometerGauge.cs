using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Accelerometer")]
    public class AccelerometerGauge : Gauge
    {
        private static readonly ZFtdID[] ids =
        {
            ZFtdID.BeschleunigungX,
            ZFtdID.BeschleunigungY,
            ZFtdID.BeschleunigungZ,
            ZFtdID.DrehBeschleunigungX,
            ZFtdID.DrehBeschleunigungY,
            ZFtdID.DrehBeschleunigungZ
        };

        //---------------------------------------------------------------------
        static AccelerometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AccelerometerGauge), new FrameworkPropertyMetadata(typeof(AccelerometerGauge)));
        }

        //---------------------------------------------------------------------
        public AccelerometerGauge()
        {
            SetAdditionalIDs(ids);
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
