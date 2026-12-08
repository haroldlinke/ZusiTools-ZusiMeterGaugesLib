using System.Windows;

namespace ZusiMeterGaugesLib.Common
{
  // public static ComponentResourceKey 
  // Key => new ComponentResourceKey(typeof(Styles), "

  public class Styles
  {
    public static ComponentResourceKey ChronometerTextStyleKey => new(typeof(Styles), "ChronometerTextStyle");
    public static ComponentResourceKey DateTextStyleKey => new(typeof(Styles), "DateTextStyle");
    public static ComponentResourceKey DigitalChronometerStyleKey => new(typeof(Styles), "DigitalChronometerStyle");

    public static ComponentResourceKey ComponentFahrtrichtungTextStyleKey => new(typeof(Styles), "ComponentFahrtrichtungTextStyle");
    public static ComponentResourceKey ComponentFahrsperreTextStyleKey => new(typeof(Styles), "ComponentFahrsperreTextStyle");
    public static ComponentResourceKey ComponentLZBTextStyleKey => new(typeof(Styles), "ComponentLZBTextStyle");
    public static ComponentResourceKey ComponentETCSTextStyleKey => new(typeof(Styles), "ComponentETCSTextStyle");
    public static ComponentResourceKey ComponentNotbremssystemTextStyleKey => new(typeof(Styles), "ComponentNotbremssystemTextStyle");
    public static ComponentResourceKey ComponentSifaTextStyleKey => new(typeof(Styles), "ComponentSifaTextStyle");
    public static ComponentResourceKey ComponentStromabnehmerTextStyleKey => new(typeof(Styles), "ComponentStromabnehmerTextStyle");
    public static ComponentResourceKey ComponentTrackingTextStyleKey => new(typeof(Styles), "ComponentTrackingTextStyle");
    public static ComponentResourceKey ComponentTuerenFreigabeTextStyleKey => new(typeof(Styles), "ComponentTuerenFreigabeTextStyle");
    public static ComponentResourceKey ComponentTuerenTextStyleKey => new(typeof(Styles), "ComponentTuerenTextStyle");
    public static ComponentResourceKey ComponentZugbeeinflussungTextStyleKey => new(typeof(Styles), "ComponentZugbeeinflussungTextStyle");
    public static ComponentResourceKey ComponentPZB_LZBTextStyleKey => new(typeof(Styles), "ComponentPZB_LZBTextStyle");
    public static ComponentResourceKey ComponentPZB_LZB_ETCSTextStyleKey => new(typeof(Styles), "ComponentPZB_LZB_ETCSTextStyle");
    public static ComponentResourceKey ComponentZBSTextStyleKey => new(typeof(Styles), "ComponentZBSTextStyle");

    public static ComponentResourceKey ControlLampRoundStyleKey => new(typeof(Styles), "ControlLampRoundStyle");
    public static ComponentResourceKey ControlLampELRoundStyleKey => new(typeof(Styles), "ControlLampELRoundStyle");
    public static ComponentResourceKey ControlLampTextStyleKey => new(typeof(Styles), "ControlLampTextStyle");
    public static ComponentResourceKey MultiColorControlLampTextStyleKey => new(typeof(Styles), "MultiColorControlLampTextStyle");

    public static ComponentResourceKey DigitalGaugeStyleKey => new(typeof(Styles), "DigitalGaugeStyle");
    public static ComponentResourceKey DigitalTextGaugeStyleKey => new(typeof(Styles), "DigitalTextGaugeStyle");

    public static ComponentResourceKey EditorDialogToggleButtonStyleKey => new(typeof(Styles), "EditorDialogToggleButtonStyle");

    public static ComponentResourceKey LeftRightStyleKey => new(typeof(Styles), "LeftRightStyle");
    public static ComponentResourceKey UpDownStyleKey => new(typeof(Styles), "UpDownStyle");

    public static ComponentResourceKey VehicleInternStyleKey => new(typeof(Styles), "VehicleInternStyle");

    public static ComponentResourceKey ZugInfoTextGaugeStyleKey => new(typeof(Styles), "ZugInfoTextGaugeStyle");
  }
}
