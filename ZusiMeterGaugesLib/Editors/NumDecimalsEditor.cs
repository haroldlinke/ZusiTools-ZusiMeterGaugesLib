using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Xceed.Wpf.Toolkit;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.Editors
{
    public class NumDecimalsEditor : ITypeEditor
    {
        private static readonly UInt2IntConverter _uic = new UInt2IntConverter();

        //---------------------------------------------------------------------
        private class UInt2IntConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                return (int)(uint)value;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                return (uint)(int)value;
            }
        }

        //---------------------------------------------------------------------
        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            if (propertyItem.Instance is not Gauge g)
            {
                throw new InvalidOperationException("This editor can be used on objects of type Gauge only");
            }

            FrameworkElement fe;
            if (g.HasDigitalDisplay)
            {
                Binding b = new Binding("Value")
                {
                    Source = propertyItem,
                    Converter = _uic,
                    Mode = BindingMode.TwoWay
                };

                fe = new IntegerUpDown();
                BindingOperations.SetBinding(fe, IntegerUpDown.ValueProperty, b);
            }
            else
            {
                fe = new TextBlock
                {
                    IsEnabled = false,
                    Text = "nicht verfügbar"
                };
            }

            fe.Margin = new Thickness(5, 0, 0, 0);

            return fe;
        }
    }
}
