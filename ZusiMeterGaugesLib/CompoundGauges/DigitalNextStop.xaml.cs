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
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalNextStop.xaml
    /// </summary>
    public partial class DigitalNextStop : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalNextStop()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        private void PB_SetupVolume_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed)
            {
                device.SetupVolume = !device.SetupVolume;
            }
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            device.IsGegengleis = value > 0;
        }
    }
}
