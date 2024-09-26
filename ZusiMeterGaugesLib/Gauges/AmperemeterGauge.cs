using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Amperemeter")]
    public class AmperemeterGauge : Gauge
    {
        private static readonly ZFtdID[] ids =
        {
            ZFtdID.Oberstrom,
            ZFtdID.SteuerwagenOberstrom,
            ZFtdID.Motorstrom,
            ZFtdID.SteuerwagenMotorstrom
        };

        //---------------------------------------------------------------------
        static AmperemeterGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AmperemeterGauge), new FrameworkPropertyMetadata(typeof(AmperemeterGauge)));
        }

        //---------------------------------------------------------------------
        public AmperemeterGauge()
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
