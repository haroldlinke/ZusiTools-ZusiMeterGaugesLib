using System.Windows;
using System.Windows.Controls;

namespace ZusiMeterGaugesLib.Common
{
    public class ControlLampDataSelector : DataTemplateSelector
    {
        public DataTemplate InscriptionTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container) => item is string ? InscriptionTemplate : base.SelectTemplate(item, container);
    }
}
