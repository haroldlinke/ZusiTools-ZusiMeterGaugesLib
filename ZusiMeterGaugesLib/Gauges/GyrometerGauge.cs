using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Gyrometer")]
    public class GyrometerGauge : Gauge
    {
        private static readonly ZFtdID[] ids =
        {
             ZFtdID.Motordrehzahl,
             ZFtdID.SteuerwagenMotordrehzahl
        };

        //---------------------------------------------------------------------
        static GyrometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(GyrometerGauge), new FrameworkPropertyMetadata(typeof(GyrometerGauge)));
        }

        //---------------------------------------------------------------------
        public GyrometerGauge()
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
