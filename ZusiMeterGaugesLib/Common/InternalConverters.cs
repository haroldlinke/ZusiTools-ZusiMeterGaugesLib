using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ZusiMeterGaugesLib.Common
{
    public class InternalConverters
    {
        // Bool2UIntConverter
        public static ComponentResourceKey Bool2UIntConverterKey => new ComponentResourceKey(typeof(InternalConverters), "Bool2UIntConverter");

        // ControlLampColor2BrushConverter
        public static ComponentResourceKey ControlLampColor2BrushConverterKey => new ComponentResourceKey(typeof(InternalConverters), "ControlLampColor2BrushConverter");

        // CornerRadiusConverter
        public static ComponentResourceKey CornerRadiusConverterKey => new ComponentResourceKey(typeof(InternalConverters), "CornerRadiusConverter");

        // DigitalGaugeValueConverter
        //public static ComponentResourceKey DigitalGaugeValueConverterKey => new ComponentResourceKey(typeof(InternalConverters), "DigitalGaugeValueConverter");

        // DriveLeverState2TextConverter
        public static ComponentResourceKey DriveLeverState2TextConverterKey => new ComponentResourceKey(typeof(InternalConverters), "DriveLeverState2TextConverter");

        // Indicator2UIntConverter
        public static ComponentResourceKey Indicator2UIntConverterKey => new ComponentResourceKey(typeof(InternalConverters), "Indicator2UIntConverter");

        // IndicatorToVisibilityConverterKey
        public static ComponentResourceKey IndicatorToVisibilityConverterKey => new ComponentResourceKey(typeof(InternalConverters), "IndicatorToVisibilityConverter");

        // MeasuringUnitConverter
        public static ComponentResourceKey MeasuringUnit2StringKey => new ComponentResourceKey(typeof(InternalConverters), "MeasuringUnit2String");

        // NeedleFaceTypeConverter
        public static ComponentResourceKey NeedleFaceType2VisibilityConverterKey => new ComponentResourceKey(typeof(InternalConverters), "NeedleFaceType2VisibilityConverter");
        public static ComponentResourceKey NeedleFaceTypeConverterKey => new ComponentResourceKey(typeof(InternalConverters), "NeedleFaceTypeConverter");
        public static ComponentResourceKey NeedleFaceTypeToGeometryKey => new ComponentResourceKey(typeof(InternalConverters), "NeedleFaceTypeToGeometry");
        public static ComponentResourceKey NeedleFaceTypeToIntConverterKey => new ComponentResourceKey(typeof(InternalConverters), "NeedleFaceTypeToIntConverter");
        public static ComponentResourceKey NeedleFaceTypeToListConverterKey => new ComponentResourceKey(typeof(InternalConverters), "NeedleFaceTypeToListConverter");

        // NumToIndicatorColorConverter
        public static ComponentResourceKey NumToIndicatorColorConverterKey => new ComponentResourceKey(typeof(InternalConverters), "NumToIndicatorColorConverter");

        // NumToIndicatorConverter
        public static ComponentResourceKey NumToIndicatorConverterKey => new ComponentResourceKey(typeof(InternalConverters), "NumToIndicatorConverter");

        // Orientation2AngleConverter
        public static ComponentResourceKey Orientation2AngleConverterKey => new ComponentResourceKey(typeof(InternalConverters), "Orientation2AngleConverter");

        // StatusNotbremssystem2Uint
        public static ComponentResourceKey StatusNotbremssystem2UintKey => new ComponentResourceKey(typeof(InternalConverters), "StatusNotbremssystem2Uint");

        // StatusSeitenwahlschalter2Uint
        public static ComponentResourceKey StatusSeitenwahlschalter2UintKey => new ComponentResourceKey(typeof(InternalConverters), "StatusSeitenwahlschalter2Uint");

        // StatusSifaHupe2Uint
        public static ComponentResourceKey StatusSifaHupe2UintKey => new ComponentResourceKey(typeof(InternalConverters), "StatusSifaHupe2Uint");

        // StatusTuer2String
        public static ComponentResourceKey StatusTuer2StringKey => new ComponentResourceKey(typeof(InternalConverters), "StatusTuer2String");

        // String2GeometryConverter
        public static ComponentResourceKey String2GeometryConverterKey => new ComponentResourceKey(typeof(InternalConverters), "String2GeometryConverter");
    }
}
