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
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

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
  //---------------------------------------------------------------------
  // ETCS-Entfernungsbalken: logarithmische Skala 0..32000 m (wie beim ETCS-DMI
  // logarithmisch, kurzer quasi-linearer Anfang). Liefert den Anteil 0..1.
  //   f(d) = ln(1 + d/100) / ln(1 + 32000/100)
  // Die Teilstriche in Generic.ComponentETCS(Text).xaml sind mit derselben
  // Formel berechnet (0/100/250/500/1000/2000/4000/8000/16000/32000 m).
  [ValueConversion(typeof(float), typeof(double))]
  public class ETCSDistanceLogConverter : IValueConverter
  {
    public const double MaxDistance = 32000.0;
    public const double LinearPart = 100.0;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (value is float d && d > 0)
      {
        double x = Math.Min(d, MaxDistance);
        return Math.Log(1.0 + x / LinearPart) / Math.Log(1.0 + MaxDistance / LinearPart);
      }
      return 0.0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  // ETCS-Symbole (Level, Betriebsart) gemaess ETCS-DMI.
  // Die PNGs liegen als WPF-Resource unter ZusiMeterGaugesLib/Themes/icons.
  // Wichtig: absolute Pack-URI verwenden. Ein relativer Pfad wie "Icons/Level1.png"
  // wird bei einer Binding-Quelle nicht relativ zum Theme aufgeloest und fuehrt dazu,
  // dass kein Symbol angezeigt wird.
  internal static class ETCSIcons
  {
    private const string BasePath = "pack://application:,,,/ZusiMeterGaugesLib;component/Themes/icons/";
    private static readonly Dictionary<string, ImageSource> _cache = new();

    public static ImageSource Get(string fileName)
    {
      if (string.IsNullOrEmpty(fileName))
      {
        return null;
      }
      if (_cache.TryGetValue(fileName, out ImageSource cached))
      {
        return cached;
      }

      ImageSource result = null;
      try
      {
        Uri uri = new(BasePath + fileName, UriKind.Absolute);
        if (Application.GetResourceStream(uri) != null)
        {
          BitmapImage bmp = new();
          bmp.BeginInit();
          bmp.UriSource = uri;
          bmp.CacheOption = BitmapCacheOption.OnLoad;
          bmp.EndInit();
          bmp.Freeze();
          result = bmp;
        }
      }
      catch (Exception)
      {
        // Symbol nicht vorhanden -> Textersatz wird angezeigt
        result = null;
      }

      _cache[fileName] = result;
      return result;
    }

    public static string LevelFile(ETCSLevel level) => level switch
    {
      ETCSLevel.STM => "LevelSTM.png",
      ETCSLevel.Level0 => "Level0.png",
      ETCSLevel.Level1 => "Level1.png",
      ETCSLevel.Level2 => "Level2.png",
      ETCSLevel.Level3 => "Level3.png",
      _ => null, // undefiniert -> Melder dunkel
    };

    public static string ModeFile(ETCSMode mode) =>
      mode == ETCSMode.Undefined ? null : "mode_" + mode.ToString() + ".png";
  }

  //---------------------------------------------------------------------
  [ValueConversion(typeof(ETCSLevel), typeof(ImageSource))]
  public class RunningDataLevelConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      return value is ETCSLevel level ? ETCSIcons.Get(ETCSIcons.LevelFile(level)) : null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  // Textersatz, falls fuer einen Level kein Symbol vorhanden ist.
  [ValueConversion(typeof(ETCSLevel), typeof(string))]
  public class RunningDataLevelTextConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      return value switch
      {
        ETCSLevel.STM => "STM",
        ETCSLevel.Level0 => "L0",
        ETCSLevel.Level1 => "L1",
        ETCSLevel.Level2 => "L2",
        ETCSLevel.Level3 => "L3",
        _ => string.Empty,
      };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  [ValueConversion(typeof(ETCSMode), typeof(ImageSource))]
  public class RunningDataModeConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      return value is ETCSMode mode ? ETCSIcons.Get(ETCSIcons.ModeFile(mode)) : null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  // Textersatz (Kuerzel der Betriebsart), falls kein Symbol vorhanden ist
  // (z.B. SL, IS, NP, SE, PS).
  [ValueConversion(typeof(ETCSMode), typeof(string))]
  public class RunningDataModeTextConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      return value is ETCSMode mode && mode != ETCSMode.Undefined ? mode.ToString() : string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  // ZBS (Zusi-Datenaustausch 00 65 -> 00 09)
  //---------------------------------------------------------------------
  // Ziel-/Freigabegeschwindigkeit in m/s -> km/h; Wert < 0 bedeutet "dunkel"
  [ValueConversion(typeof(float), typeof(string))]
  public class ZBSSpeedConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (value is float d && d >= 0)
      {
        return ((int)Math.Round(d * 3.6, 0)).ToString(culture);
      }
      return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  // Aktiver Betriebszustand (00 09 -> 00 01), Texte gemaess Zusi-Doku
  [ValueConversion(typeof(ZBSState), typeof(string))]
  public class ZBSStateTextConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      bool shortText = parameter is string p && p == "short";
      if (value is ZBSState s)
      {
        return s switch
        {
          ZBSState.ColdOff => "aus",
          ZBSState.WarmOff => "aus",
          ZBSState.Startup => shortText ? "Hochl." : "Hochlauf",
          ZBSState.TestRequest => shortText ? "Test?" : "Test-Aufford.",
          ZBSState.TestRunning => "Test",
          ZBSState.B => "B",
          ZBSState.X => "X",
          ZBSState.Z => "Z",
          ZBSState.R => "R",
          ZBSState.Malfunction => shortText ? "Stör" : "Störung",
          _ => string.Empty,
        };
      }
      return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }

  //---------------------------------------------------------------------
  // Grund der Zwangsbremsung (00 09 -> 00 02), Texte gemaess Zusi-Doku
  [ValueConversion(typeof(ZBSReasonForcedBraking), typeof(string))]
  public class ZBSReasonTextConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (value is ZBSReasonForcedBraking r)
      {
        return r switch
        {
          ZBSReasonForcedBraking.None => string.Empty,
          ZBSReasonForcedBraking.TopSpeedSupervision => "v-Max-Überwachung",
          ZBSReasonForcedBraking.FunctionCheck => "Funktionsprüfung",
          ZBSReasonForcedBraking.EDPFailure => "Rechnerausfall",
          ZBSReasonForcedBraking.StopOverriden => "Halt überfahren",
          ZBSReasonForcedBraking.BaliseMalfunction => "Balisenstörung",
          ZBSReasonForcedBraking.RollingSupervision => "Rollüberwachung",
          _ => $"Zwangsbremsung ({(int)r})",
        };
      }
      return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }
}
