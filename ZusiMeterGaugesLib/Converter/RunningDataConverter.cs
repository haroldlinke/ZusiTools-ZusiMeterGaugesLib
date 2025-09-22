using log4net.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using ZusiFahrpultLib.ATC;
using ZusiKlassenLib.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ZusiMeterGaugesLib.Converter
{
    [ValueConversion(typeof(float), typeof(int))]
    public class RunningDataDistanceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is float d)
            {
                if (d < 0)
                {
                    return 0;
                }
                else if (d > 4000)
                {
                    int i = (int)(d - 4000);
                    return (i + 99) / 200 * 200 + 4000;
                }
                else
                {
                    return (int)Math.Round(d, 0);
                }
            }

            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    [ValueConversion(typeof(float), typeof(int))]
    public class RunningDataSpeedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is float d ? (int)Math.Round(Math.Max(d * 3.6, 0), 0) : 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
  [ValueConversion(typeof(ETCSLevel), typeof(string))]
  public class RunningDataLevelConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      string result="";
      switch ((ETCSLevel)value)
      {
        case ETCSLevel.Undefined:
          result = "Icons/Levelundefined.png";
          break;
        case ETCSLevel.STM:
          result = "Icons/LevelSTM.png";
          break;
        case ETCSLevel.Level0:
          
          result="Icons/Level0.png";
          break;
        case ETCSLevel.Level1:
          result = "Icons/Level1.png";
          break;
        case ETCSLevel.Level2:
          result = "Icons/Level2.png";
          break;
        case ETCSLevel.Level3:
          result = "Icons/Level3.png";
          break;
        default:
          result = "Icons/Levelundefined.png";
          break;
      }

     return result;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  [ValueConversion(typeof(ETCSLevel), typeof(string))]
  public class RunningDataModeConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      ETCSMode eTCSMode = (ETCSMode)value;
      string result = "Icons/mode_"+eTCSMode.ToString()+".png";
      
      return result;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  
}
