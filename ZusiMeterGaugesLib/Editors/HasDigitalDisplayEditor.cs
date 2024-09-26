using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
using ZusiMeterGaugesLib.Gauges;

namespace ZusiMeterGaugesLib.Editors
{
    public class HasDigitalDisplayEditor : ITypeEditor
    {
        private static readonly Bool2StrConverter _bsc = new Bool2StrConverter();

        //---------------------------------------------------------------------
        private class Bool2StrConverter : IValueConverter
        {
            //.................................................................
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                return (bool)value ? "vorhanden" : "nicht vorhanden";
            }

            //.................................................................
            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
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
            Binding b = new Binding("Value")
            {
                Source = propertyItem
            };

            if (g.ClassicStyle)
            {
                fe = new TextBlock
                {
                    IsEnabled = false
                };
                b.Mode = BindingMode.OneWay;
                b.Converter = _bsc;
                BindingOperations.SetBinding(fe, TextBlock.TextProperty, b);
            }
            else
            {
                fe = new CheckBox();
                b.Mode = BindingMode.TwoWay;
                BindingOperations.SetBinding(fe, ToggleButton.IsCheckedProperty, b);
            }

            fe.Margin = new Thickness(5, 0, 0, 0);

            return fe;
        }
    }
}
