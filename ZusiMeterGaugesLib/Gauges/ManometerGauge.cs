using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Manometer")]
    public class ManometerGauge : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.DruckBremszylinder,
            ZFtdID.DruckHauptLuftBehaelter,
            ZFtdID.DruckHauptluftleitung,
            ZFtdID.DruckHilfsluftbehaelter,
            ZFtdID.Solldruck_Hauptluftleitung
        };

        //---------------------------------------------------------------------
        static ManometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ManometerGauge), new FrameworkPropertyMetadata(typeof(ManometerGauge)));
        }

        //---------------------------------------------------------------------
        public ManometerGauge()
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
