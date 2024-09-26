using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Fahrstufe")]
    public class FahrstufenGauge : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.Fahrstufe,
            ZFtdID.SteuerwagenFahrstufe
        };

        //---------------------------------------------------------------------
        static FahrstufenGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FahrstufenGauge), new FrameworkPropertyMetadata(typeof(FahrstufenGauge)));
        }

        //---------------------------------------------------------------------
        public FahrstufenGauge()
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
