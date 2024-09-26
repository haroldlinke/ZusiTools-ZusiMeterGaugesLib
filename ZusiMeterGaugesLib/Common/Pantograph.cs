using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ZusiMeterGaugesLib.Common
{
    public class Pantograph
    {
        public static ComponentResourceKey DataPath_DownKey => new ComponentResourceKey(typeof(Pantograph), "DataPath_Down");
        public static ComponentResourceKey SA_SymbolKey => new ComponentResourceKey(typeof(Pantograph), "SA_Symbol");
        public static ComponentResourceKey DataPath_UpKey => new ComponentResourceKey(typeof(Pantograph), "DataPath_Up");
    }
}
