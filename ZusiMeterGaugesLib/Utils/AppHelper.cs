using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;
using static ZusiMeterGaugesLib.Utils.NativeMethods;

namespace ZusiMeterGaugesLib.Utils
{
    public static class AppHelper
    {
        private static readonly string _zusiProcess = "ZusiSim";

        private static bool _canBringZusiToFront = true;

        //---------------------------------------------------------------------
        public static bool CanBringZusiToFront
        {
            get { return _canBringZusiToFront; }
            set { _canBringZusiToFront = value; }
        }

        //---------------------------------------------------------------------
        public static void BringZusiToFront()
        {
            if (!_canBringZusiToFront)
                return;

            Process p = Process.GetProcessesByName(_zusiProcess).FirstOrDefault();
            if (p is not null)
            {
                IntPtr hWnd = p.MainWindowHandle;
                if (hWnd == IntPtr.Zero)
                {
                    ShowWindow(hWnd, ShowWindowEnum.Restore);
                }

                _ = SetForegroundWindow(hWnd);
            }
        }
    }
}
