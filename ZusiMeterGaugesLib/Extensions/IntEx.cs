using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZusiMeterGaugesLib.Extensions
{
    public static class IntEx
    {
        public static int TicksToMilliseconds(this int ticks)
        {
            return ticks / 10000;
        }

        public static int MillisecondsToTicks(this int millseconds)
        {
            //     1 tick  = 100 ns
            //    10 ticks = 1 µs
            // 10000 ticks = 1 ms
            return millseconds * 10000;
        }
    }
}
