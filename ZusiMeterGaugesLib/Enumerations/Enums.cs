namespace ZusiMeterGaugesLib.Enumerations
{
    public enum DigitalDisplayMode
    {
        Normal,
        Tachometer
    }

    // 8.0.4: Design der Instrumente (pro Layout waehlbar, Standard = bisheriges Aussehen)
    // (weitere Designs B und C folgen)
    public enum GaugeDesign
    {
        Standard,
        A,
        B,
        C
    }

    public enum GaugeTheme
    {
        Unset,
        WhiteOnBlack,
        BlackOnWhite,
        Digital,
        Steuerwagen,
        Tachometer,
        Manometer,
        Dynamometer,
        Amperemeter,
        Voltmeter,
        Gyrometer,
        Torquemeter,
        Accelerometer,
        Flowmeter
    }

    public enum IndicatorType
    {
        Off,
        TrackMaxSpeed,
        AFBTargetSpeed
    }

    public enum LabelPosition
    {
        Outside,
        Inside
    }

    public enum LEDColor
    {
        Red,
        Yellow,
        Green,
        Blue
    }

    public enum ControlLampColor
    {
        Red,
        Yellow,
        Green,
        Blue,
        White
    }

    public enum DriveLeverState
    {
        Neutral,
        Drive,
        Brake,
        EmergencyBrake,
        SettingMaximum,
        SettingNeutral
    }

    public enum LabelPlacement
    {
        Top,
        Bottom
    }

    public enum MeasuringUnit
    {
        None,
        Copyright,
        Pressure,
        Speed_ms,
        Speed_kmh,
        Speed_mph,
        Voltage,
        Voltagex1000,
        Current,
        Currentx100,
        Currentx1000,
        Drehzahl,
        Drehzahlx100,
        Drehzahlx1000,
        Kraft,
        Kraftx100,
        Kraftx1000,
        Kraftx10000,
        Beschleunigung,
        Drehbeschleunigung,
        Drehmoment,
        Percent,
        Length,
        Lengthx1000,
        Mass,
        Mass_kg,
        Mass_t
    }

    public enum NeedleFaceType
    {
        Simple,
        VDO,
        Deuta
    }

    public enum TachometerExtraSource
    {
        None,
        KilometerCounter,
        TrackMaxSpeed,
        AFBTargetSpeed
    }

    public enum ExtraGaugeStyle
    {
        Default,
        DigitalTextGauge,
        ControlLampText,
        ChronometerText,
        DateText,
        ZugInfoTextGauge,
        // component styles
        ComponentFahrtrichtungText,
        ComponentStromabnehmerText,
        ComponentNotbremssystemText,
        ComponentSifaText,
        ComponentTuerenText,
        ComponentTuerenFreigabeText,
        ComponentZugbeeinflussungText,
        ComponentPZB_LZBText,
        ComponentFahrsperreText,
        ComponentLZBText,
        ComponentETCSText,
        ComponentTrackingText,
        ComponentPZB_LZB_ETCSText,
        ComponentZBSText,
  }

    public enum WatchDisplayType
    {
        Time,
        Date
    }
}