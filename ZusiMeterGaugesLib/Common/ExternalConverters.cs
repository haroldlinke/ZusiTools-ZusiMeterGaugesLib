using System.Windows;

namespace ZusiMeterGaugesLib.Common
{
    public class ExternalConverters
    {
        public static ComponentResourceKey BoolToVisibilityConverterKey => new ComponentResourceKey(typeof(ExternalConverters), "BoolToVisibilityConverter");
        public static ComponentResourceKey ReverseBoolToVisibilityConverterKey => new ComponentResourceKey(typeof(ExternalConverters), "ReverseBoolToVisibilityConverter");
    }
}
