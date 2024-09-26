using System;
using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Gauges
{
    // Kraftmesser
    [DisplayName("Dynamometer")]
    public class DynamometerGauge : Gauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.ZugkraftGesamt,
            ZFtdID.SteuerwagenZugkraftGesamt,
            ZFtdID.ZugkraftProAchse,
            ZFtdID.SteuerwagenZugkraftProAchse,
            ZFtdID.ZugkraftSollGesamt,
            ZFtdID.SteuerwagenZugkraftSollGesamt,
            ZFtdID.ZugkraftSollProAchse,
            ZFtdID.SteuerwagenZugkraftSollProAchse,
            ZFtdID.ZugkraftvorschlagAutopilot
        };

        //---------------------------------------------------------------------
        static DynamometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DynamometerGauge), new FrameworkPropertyMetadata(typeof(DynamometerGauge)));
        }

        //---------------------------------------------------------------------
        public DynamometerGauge()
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
