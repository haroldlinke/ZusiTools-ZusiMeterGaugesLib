using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(NeedleFaceType), typeof(Visibility))]
    public class NeedleFaceType2VisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is NeedleFaceType nf && nf == NeedleFaceType.Deuta ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class NeedleFaceTypeConverter : EnumConverter
    {
        public NeedleFaceTypeConverter()
            : base(typeof(NeedleFaceType))
        { }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return true;// sourceType == typeof(NeedleFaceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            List<string> result = new List<string>();

            if (value is Type t)
            {
                Array values = Enum.GetValues(t);
                foreach (var v in values)
                {
                    switch (v)
                    {
                        case NeedleFaceType.Simple:
                            result.Add("einfach");
                            break;
                        case NeedleFaceType.VDO:
                            result.Add("VDO");
                            break;
                        case NeedleFaceType.Deuta:
                            result.Add("Deuta");
                            break;
                    }
                }
            }

            return result;
        }

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            return destinationType == typeof(IEnumerable<string>);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }

    public class NeedleFaceTypeToListConverter : IValueConverter
    {
        private static readonly NeedleFaceTypeConverter _nftc = new NeedleFaceTypeConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return _nftc.CanConvertFrom(value?.GetType()) ? _nftc.ConvertFrom(value) : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    [ValueConversion(typeof(NeedleFaceType), typeof(int))]
    public class NeedleFaceTypeToIntConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is NeedleFaceType nft ? (int)nft : 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is int i ? (NeedleFaceType)i : 0;
        }
    }

    [ValueConversion(typeof(NeedleFaceType), typeof(Geometry))]
    public class NeedleFaceTypeToGeometry : IValueConverter
    {
        private static readonly Geometry _simpleNeedle = Geometry.Parse("M10.5,119.5 L13,30.5 L16.5,119.5 Z");
        private static readonly Geometry _vdoNeedle = Geometry.Parse("M13.06305,2.25225 L13.96395,2.25225 L16.66665,94.14405 A16.2162,9.009,0,0,1,17.56755,103.15305 L18.46845,112.16205 L26.57655,120.27015 A12.6126,2.7027,0,0,1,0.45045,120.27015 L8.55855,112.16205 L9.45945,103.15305 A16.2162,9.009,0,0,1,10.36035,94.14405 z");
        private static readonly Geometry _deutaNeedle = Geometry.Parse("M12.5,16.5 H14.5 V37.5 L17.5,50.5 V111.5 H9.5 V50.5 L12.5,37.5 Z");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is NeedleFaceType nft)
            {
                switch (nft)
                {
                    case NeedleFaceType.Simple:
                        return _simpleNeedle;
                    case NeedleFaceType.VDO:
                        return _vdoNeedle;
                    case NeedleFaceType.Deuta:
                        return _deutaNeedle;
                }
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
