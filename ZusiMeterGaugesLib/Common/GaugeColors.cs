using System.Windows;

namespace ZusiMeterGaugesLib.Common
{
    public class GaugeColors
    {
        public static ComponentResourceKey BurlwoodBrushKey => new ComponentResourceKey(typeof(GaugeColors), "BurlwoodBrush");
        // 8.0.4: moderne Hintergruende
        // 8.0.6: in den Baugruppen-Vorlagen statt fester Farben, damit Design A sie ersetzen kann
        public static ComponentResourceKey DesignFrameBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DesignFrameBrush");
        public static ComponentResourceKey DesignSymbolBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DesignSymbolBrush");
        public static ComponentResourceKey DesignPanelBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DesignPanelBrush");
        public static ComponentResourceKey DesignPanelTextBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DesignPanelTextBrush");
        public static ComponentResourceKey CarbonBrushKey => new ComponentResourceKey(typeof(GaugeColors), "CarbonBrush");
        public static ComponentResourceKey NightBlueBrushKey => new ComponentResourceKey(typeof(GaugeColors), "NightBlueBrush");
        public static ComponentResourceKey BrushedMetalBrushKey => new ComponentResourceKey(typeof(GaugeColors), "BrushedMetalBrush");
        public static ComponentResourceKey DeskBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DeskBrush");
        public static ComponentResourceKey TileBrushKey => new ComponentResourceKey(typeof(GaugeColors), "TileBrush");

        public static ComponentResourceKey BorderBrushKey => new ComponentResourceKey(typeof(GaugeColors), "BorderBrush");

        public static ComponentResourceKey InnerBorderBrushKey => new ComponentResourceKey(typeof(GaugeColors), "InnerBorderBrush");
        public static ComponentResourceKey MiddleBorderBrushKey => new ComponentResourceKey(typeof(GaugeColors), "MiddleBorderBrush");
        public static ComponentResourceKey MiddleBorderOnBrushKey => new ComponentResourceKey(typeof(GaugeColors), "MiddleBorderOnBrush");

        // ControlLamp
        public static ComponentResourceKey ControlLamp_BkgndOffBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_BkgndOffBrush");
        public static ComponentResourceKey ControlLamp_BkgndOnBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_BkgndOnBrush");
        public static ComponentResourceKey ControlLamp_RedBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_RedBrush");
        public static ComponentResourceKey ControlLamp_YellowBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_YellowBrush");
        public static ComponentResourceKey ControlLamp_GreenBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_GreenBrush");
        public static ComponentResourceKey ControlLamp_BlueBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_BlueBrush");
        public static ComponentResourceKey ControlLamp_WhiteBrushKey => new ComponentResourceKey(typeof(GaugeColors), "ControlLamp_WhiteBrush");

        // DigitalDisplay
        public static ComponentResourceKey DigitalDisplay_BackgroundBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DigitalDisplay_BackgroundBrush");
        public static ComponentResourceKey DigitalDisplay_BorderBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DigitalDisplay_BorderBrush");
        public static ComponentResourceKey DigitalDisplay_ForegroundNightBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DigitalDisplay_ForegroundNightBrush");

        // DigitalGauge
        public static ComponentResourceKey DigitalGauge_BackgroundBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DigitalGauge_BackgroundBrush");
        public static ComponentResourceKey DigitalGauge_ForegroundBrushKey => new ComponentResourceKey(typeof(GaugeColors), "DigitalGauge_ForegroundBrush");

        // Needle
        public static ComponentResourceKey Needle_RedBrushKey => new ComponentResourceKey(typeof(GaugeColors), "Needle_RedBrush");
        public static ComponentResourceKey Needle_YellowBrushKey => new ComponentResourceKey(typeof(GaugeColors), "Needle_YellowBrush");

        // IndicatorSwitch
        public static ComponentResourceKey IndicatorSwitch_BackgroundBrushKey => new ComponentResourceKey(typeof(GaugeColors), "IndicatorSwitch_BackgroundBrush");
        public static ComponentResourceKey IndicatorSwitch_BorderBrushKey => new ComponentResourceKey(typeof(GaugeColors), "IndicatorSwitch_BorderBrush");
        public static ComponentResourceKey IndicatorSwitch_ForegroundHintBrushKey => new ComponentResourceKey(typeof(GaugeColors), "IndicatorSwitch_ForegroundHintBrush");

        // SlideSwitch
        public static ComponentResourceKey SlideSwitch_BackgroundBrushKey => new ComponentResourceKey(typeof(GaugeColors), "SlideSwitch_Background");
        public static ComponentResourceKey SlideSwitch_BackgroundHandleBrushKey => new ComponentResourceKey(typeof(GaugeColors), "SlideSwitch_BackgroundHandle");
        public static ComponentResourceKey SlideSwitch_BorderBrushKey => new ComponentResourceKey(typeof(GaugeColors), "SlideSwitch_Border");
        public static ComponentResourceKey SlideSwitch_ForegroundHintBrushKey => new ComponentResourceKey(typeof(GaugeColors), "SlideSwitch_ForegroundHint");

        // Knob
        public static ComponentResourceKey Knob_DefaultColorKey => new ComponentResourceKey(typeof(GaugeColors), "Knob_DefaultColor");
        public static ComponentResourceKey Knob_DefaultBrushKey => new ComponentResourceKey(typeof(GaugeColors), "Knob_DefaultBrush");
        public static ComponentResourceKey Knob_LitOffBrushKey => new ComponentResourceKey(typeof(GaugeColors), "Knob_LitOffBrush");
        public static ComponentResourceKey Knob_LitOnBrushKey => new ComponentResourceKey(typeof(GaugeColors), "Knob_LitOnBrush");
        public static ComponentResourceKey Knob_HandleBrushKey => new ComponentResourceKey(typeof(GaugeColors), "Knob_HandleBrush");

        // LED
        public static ComponentResourceKey LED_ColorOffBrushKey => new ComponentResourceKey(typeof(GaugeColors), "LED_ColorOffBrush");
        public static ComponentResourceKey LED_ColorRedBrushKey => new ComponentResourceKey(typeof(GaugeColors), "LED_ColorRedBrush");
        public static ComponentResourceKey LED_ColorYellowBrushKey => new ComponentResourceKey(typeof(GaugeColors), "LED_ColorYellowBrush");
        public static ComponentResourceKey LED_ColorGreenBrushKey => new ComponentResourceKey(typeof(GaugeColors), "LED_ColorGreenBrush");
        public static ComponentResourceKey LED_ColorBlueBrushKey => new ComponentResourceKey(typeof(GaugeColors), "LED_ColorBlueBrush");

        // PushButton
        public static ComponentResourceKey PushButton_BackgroundWhiteKey => new ComponentResourceKey(typeof(GaugeColors), "PushButton_BackgroundWhite");
        public static ComponentResourceKey PushButton_BackgroundWhiteOffKey => new ComponentResourceKey(typeof(GaugeColors), "PushButton_BackgroundWhiteOff");
        public static ComponentResourceKey PushButton_BackgroundWhitePushedKey => new ComponentResourceKey(typeof(GaugeColors), "PushButton_BackgroundWhitePushed");
        public static ComponentResourceKey PushButton_BackgroundRedKey => new ComponentResourceKey(typeof(GaugeColors), "PushButton_BackgroundRed");
        public static ComponentResourceKey PushButton_BackgroundRedOffKey => new ComponentResourceKey(typeof(GaugeColors), "PushButton_BackgroundRedOff");
        public static ComponentResourceKey PushButton_BackgroundRedPushedKey => new ComponentResourceKey(typeof(GaugeColors), "PushButton_BackgroundRedPushed");

        // VolumeDial
        public static ComponentResourceKey VolumeDial_Dial_InnerKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Dial_Inner");
        public static ComponentResourceKey VolumeDial_Dial_OuterFrameOnKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Dial_OuterFrameOn");
        public static ComponentResourceKey VolumeDial_Button_OnKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Button_On");
        public static ComponentResourceKey VolumeDial_Button_OnDownKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Button_OnDown");
        public static ComponentResourceKey VolumeDial_Button_OffKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Button_Off");
        public static ComponentResourceKey VolumeDial_Button_OffDownKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Button_OffDown");
        public static ComponentResourceKey VolumeDial_MarkerKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Marker");
        public static ComponentResourceKey VolumeDial_TicksKey => new ComponentResourceKey(typeof(GaugeColors), "VolumeDial_Ticks");
    }

    public class GaugeThemeColors
    {
        public static ComponentResourceKey WhiteOnBlackBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "WhiteOnBlackBackgroundBrush");
        public static ComponentResourceKey WhiteOnBlackForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "WhiteOnBlackForegroundBrush");

        public static ComponentResourceKey BlackOnWhiteBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "BlackOnWhiteBackgroundBrush");
        public static ComponentResourceKey BlackOnWhiteForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "BlackOnWhiteForegroundBrush");

        public static ComponentResourceKey DigitalBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "DigitalBackgroundBrush");
        public static ComponentResourceKey DigitalForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "DigitalForegroundBrush");

        public static ComponentResourceKey SteuerwagenBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "SteuerwagenBackgroundBrush");
        public static ComponentResourceKey SteuerwagenForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "SteuerwagenForegroundBrush");

        public static ComponentResourceKey TachometerBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "TachometerBackgroundBrush");
        public static ComponentResourceKey TachometerForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "TachometerForegroundBrush");

        public static ComponentResourceKey ManometerBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "ManometerBackgroundBrush");
        public static ComponentResourceKey ManometerForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "ManometerForegroundBrush");

        public static ComponentResourceKey DynamometerBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "DynamometerBackgroundBrush");
        public static ComponentResourceKey DynamometerForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "DynamometerForegroundBrush");

        public static ComponentResourceKey AmperemeterBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "AmperemeterBackgroundBrush");
        public static ComponentResourceKey AmperemeterForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "AmperemeterForegroundBrush");

        public static ComponentResourceKey VoltmeterBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "VoltmeterBackgroundBrush");
        public static ComponentResourceKey VoltmeterForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "VoltmeterForegroundBrush");

        public static ComponentResourceKey GyrometerBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "GyrometerBackgroundBrush");
        public static ComponentResourceKey GyrometerForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "GyrometerForegroundBrush");

        public static ComponentResourceKey TorquemeterBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "TorquemeterBackgroundBrush");
        public static ComponentResourceKey TorquemeterForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "TorquemeterForegroundBrush");

        public static ComponentResourceKey AccelerometerBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "AccelerometerBackgroundBrush");
        public static ComponentResourceKey AccelerometerForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "AccelerometerForegroundBrush");

        public static ComponentResourceKey FlowmeterBackgroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "FlowmeterBackgroundBrush");
        public static ComponentResourceKey FlowmeterForegroundBrushKey => new ComponentResourceKey(typeof(GaugeThemeColors), "FlowmeterForegroundBrush");
    }
}
