using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für Fahrstufe.xaml
    /// </summary>
    public partial class Fahrstufe : GaugeControlBase
    {
        //---------------------------------------------------------------------
        public Fahrstufe()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        private void PlusMinusKnob_Tick(object sender, PlusMinusKnobEventArgs e)
        {
            device.ClearOverflow();

            double max = device.Maximum;
            if (e.Upwards)
            {
                if ((max + 2) <= 100)
                {
                    max += 2;
                    device.Maximum = max;
                }
            }
            else
            {
                if ((max - 2) >= 2)
                {
                    max -= 2;
                    device.Maximum = max;
                }
            }
            if (max > 50)
            {
                //device.LabelingFrequency = 4;
                device.TickFrequency = 2;
                device.SmallTickFrequency = 1;
            }
            else
            {
                //device.LabelingFrequency = 2;
                device.TickFrequency = 1;
                device.SmallTickFrequency = 0;
            }
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            ZFtdID id = ZFtdID.None;

            device.ClearOverflow();

            device.FtdID = id = device.GetAdditionalIDs().ElementAt((int)value);
#if false
                GaugeThemeManager.SetTheme(device, (value & 1) != 0 ? GaugeTheme.Steuerwagen : GaugeThemeManager.GetDefaultTheme(device));
#endif
            device.UpdateValue(id);
        }
    }
}
