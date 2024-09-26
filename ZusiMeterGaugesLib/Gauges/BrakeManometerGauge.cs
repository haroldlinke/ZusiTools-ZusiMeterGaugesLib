using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    [DisplayName("Druck HBL/HLL")]
    public class BrakeManometerGauge : ManometerGauge
    {
        private static readonly ZFtdID[] _ids =
        {
            ZFtdID.DruckHauptluftleitung
        };

        //---------------------------------------------------------------------
        static BrakeManometerGauge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(BrakeManometerGauge), new FrameworkPropertyMetadata(typeof(BrakeManometerGauge)));
        }

        //---------------------------------------------------------------------
        public BrakeManometerGauge()
        {
            SetAdditionalIDs(_ids);

            FtdID = ZFtdID.DruckHauptLuftBehaelter;
            ClassicStyle = true;
            HasOverflowLED = false;
            Unit = MeasuringUnit.Pressure;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            bool res = base.SetFtdData(e);

            foreach (FtdIdValuePair p in e.Values)
            {
                if (p.ID == ZFtdID.DruckHauptluftleitung)
                {
                    IndicatorValue = _additionalIDs[p.ID];
                }
            }

            return res;
        }

        //---------------------------------------------------------------------
        public override void DidLoad()
        {
            base.DidLoad();
            IndicatorPos = CalcNeedlePos(IndicatorValue);
        }
    }
}
