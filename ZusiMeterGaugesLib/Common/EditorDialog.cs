using System.Windows;

namespace ZusiMeterGaugesLib.Common
{
    public class EditorDialog
    {
        public static ComponentResourceKey StaticBorderBrushKey => new ComponentResourceKey(typeof(EditorDialog), "StaticBorderBrush");
        public static ComponentResourceKey StaticBackgroundBrushKey => new ComponentResourceKey(typeof(EditorDialog), "StaticBackgroundBrush");
        public static ComponentResourceKey SplitBorderBorderBrushKey => new ComponentResourceKey(typeof(EditorDialog), "SplitBorderBorderBrush");
        public static ComponentResourceKey MouseOverBackgroundBrushKey => new ComponentResourceKey(typeof(EditorDialog), "MouseOverBackgroundBrush");
        public static ComponentResourceKey MouseOverBorderBrushKey => new ComponentResourceKey(typeof(EditorDialog), "MouseOverBorderBrush");
        public static ComponentResourceKey PressedBackgroundBrushKey => new ComponentResourceKey(typeof(EditorDialog), "PressedBackgroundBrush");
        public static ComponentResourceKey PressedBorderBrushKey => new ComponentResourceKey(typeof(EditorDialog), "PressedBorderBrush");
        public static ComponentResourceKey DisabledBackgroundBrushKey => new ComponentResourceKey(typeof(EditorDialog), "DisabledBackgroundBrush");
        public static ComponentResourceKey DisabledBorderBrushKey => new ComponentResourceKey(typeof(EditorDialog), "DisabledBorderBrush");
    }
}
