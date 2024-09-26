using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(string), typeof(string))]
    public class ExtractFilenameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !string.IsNullOrEmpty(value as string) ? Path.GetFileNameWithoutExtension(value as string) : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
