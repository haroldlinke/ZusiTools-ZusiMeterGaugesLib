using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZusiMeterGaugesLib.Interfaces
{
    // common interface for all gauge types
    public interface IGaugeControl
    {
        IGauge Device { get; }
        string GaugeName { get; }

        event EventHandler Dirty;
    }
}
