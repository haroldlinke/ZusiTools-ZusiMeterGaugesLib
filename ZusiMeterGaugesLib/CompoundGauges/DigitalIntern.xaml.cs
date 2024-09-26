using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaktionslogik für DigitalIntern.xaml
    /// </summary>
    public partial class DigitalIntern : DigitalGaugeControlBase
    {
        private bool _upwards = true;

        //---------------------------------------------------------------------
        public DigitalIntern()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        public void PB_NumDecimals_PushedChanged(object sender, PushedChangedEventArgs e)
        {
            if (e.Pushed)
            {
                uint n = device.NumDecimals;
                while (true)
                {
                    if (_upwards)
                    {
                        if (n < 4)
                        {
                            n++;
                            break;
                        }
                        else
                        {
                            _upwards = false;
                        }
                    }
                    if (!_upwards)
                    {
                        if (n > 0)
                        {
                            n--;
                            break;
                        }
                        else
                        {
                            _upwards = true;
                        }
                    }
                }
                device.NumDecimals = n;
            }
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            device.SetupInternalID(value >>= 1);
        }
    }
}
