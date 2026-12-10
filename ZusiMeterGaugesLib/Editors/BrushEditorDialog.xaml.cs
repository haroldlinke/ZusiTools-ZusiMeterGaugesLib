using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using ZusiMeterGaugesLib.Common;

namespace ZusiMeterGaugesLib.Editors
{
    //=========================================================================
    /// <summary>
    /// Interaktionslogik für BrushEditorDialog.xaml
    /// </summary>
    public partial class BrushEditorDialog : Window
    {
        private Brush _initialBrush = null;

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _brushKey = DependencyProperty.RegisterReadOnly(
            "Brush",
            typeof(Brush),
            typeof(BrushEditorDialog),
            new PropertyMetadata(Brushes.Transparent, OnBrushChanged));
        public static readonly DependencyProperty BrushProperty = _brushKey.DependencyProperty;
        public Brush Brush
        {
            get => (Brush)GetValue(BrushProperty);
            private set => SetValue(_brushKey, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            "Color",
            typeof(Color?),
            typeof(BrushEditorDialog),
            new PropertyMetadata(Colors.Transparent, (d, e) => (d as BrushEditorDialog).UpdateBrush()));
        public Color? Color
        {
            get => (Color?)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DefaultSettingOptionsProperty = DependencyProperty.Register(
            "DefaultSettingOptions",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(false));
        public bool DefaultSettingOptions
        {
            get => (bool)GetValue(DefaultSettingOptionsProperty);
            set => SetValue(DefaultSettingOptionsProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DefaultSettingOptionsDialProperty = DependencyProperty.Register(
            "DefaultSettingOptionsDial",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(true));
        public bool DefaultSettingOptionsDial
        {
            get => (bool)GetValue(DefaultSettingOptionsDialProperty);
            set => SetValue(DefaultSettingOptionsDialProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty DefaultSettingOptionsTextProperty = DependencyProperty.Register(
            "DefaultSettingOptionsText",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(false));
        public bool DefaultSettingOptionsText
        {
            get => (bool)GetValue(DefaultSettingOptionsTextProperty);
            set => SetValue(DefaultSettingOptionsTextProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty FilenameProperty = DependencyProperty.Register(
            "Filename",
            typeof(string),
            typeof(BrushEditorDialog),
            new PropertyMetadata(null, (d, e) => (d as BrushEditorDialog).UpdateBrush()));
        public string Filename
        {
            get => (string)GetValue(FilenameProperty);
            set => SetValue(FilenameProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsTextModeProperty = DependencyProperty.Register(
            "IsTextMode",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(false));
        public bool IsTextMode
        {
            get => (bool)GetValue(IsTextModeProperty);
            set => SetValue(IsTextModeProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty UseDefaultColorProperty = DependencyProperty.Register(
            "UseDefaultColor",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(true, (d, e) => (d as BrushEditorDialog).UpdateBrush()));
        public bool UseDefaultColor
        {
            get => (bool)GetValue(UseDefaultColorProperty);
            set => SetValue(UseDefaultColorProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty UseDefaultTextureProperty = DependencyProperty.Register(
            "UseDefaultTexture",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(true, (d, e) => (d as BrushEditorDialog).UpdateBrush()));
        public bool UseDefaultTexture
        {
            get => (bool)GetValue(UseDefaultTextureProperty);
            set => SetValue(UseDefaultTextureProperty, value);
        }

        //---------------------------------------------------------------------
        // 8.0.4: Auswahl der Textur; Reihenfolge wie in der Auswahlliste, letzter Eintrag = eigenes Bild
        public static readonly BackgroundMode[] TextureModes =
        {
            BackgroundMode.Burlwood,
            BackgroundMode.Carbon,
            BackgroundMode.NightBlue,
            BackgroundMode.BrushedMetal,
            BackgroundMode.Desk,
            BackgroundMode.UserImage
        };

        public static readonly DependencyProperty TextureIndexProperty = DependencyProperty.Register(
            "TextureIndex",
            typeof(int),
            typeof(BrushEditorDialog),
            new PropertyMetadata(0, (d, e) =>
            {
                BrushEditorDialog dlg = (BrushEditorDialog)d;
                dlg.UseDefaultTexture = dlg.TextureMode != BackgroundMode.UserImage;
                dlg.UpdateBrush();
            }));
        public int TextureIndex
        {
            get => (int)GetValue(TextureIndexProperty);
            set => SetValue(TextureIndexProperty, value);
        }

        /// <summary>8.0.4: gewaehlte Textur als Hintergrundmodus (eingebaute Textur oder UserImage).</summary>
        public BackgroundMode TextureMode
        {
            get => TextureIndex >= 0 && TextureIndex < TextureModes.Length ? TextureModes[TextureIndex] : BackgroundMode.Burlwood;
            set
            {
                int i = Array.IndexOf(TextureModes, value);
                TextureIndex = i >= 0 ? i : 0;
            }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty UseTextureProperty = DependencyProperty.Register(
            "UseTexture",
            typeof(bool),
            typeof(BrushEditorDialog),
            new PropertyMetadata(true, (d, e) => (d as BrushEditorDialog).UpdateBrush()));
        public bool UseTexture
        {
            get => (bool)GetValue(UseTextureProperty);
            set => SetValue(UseTextureProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly RoutedUICommand CommandAccept = new("Ü_bernehmen", "CommandAccept", typeof(BrushEditorDialog));

        //---------------------------------------------------------------------
        public BrushEditorDialog()
        {
            InitializeComponent();

            CommandBindings.Add(new CommandBinding(CommandAccept, (s, e) => DialogResult = true, OnCanAccept));
        }

        //---------------------------------------------------------------------
        private void OnCanAccept(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Brush is not null;// && Brush != _initialBrush;
        }

        //---------------------------------------------------------------------
        private static void OnBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as BrushEditorDialog).OnBrushChanged((Brush)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnBrushChanged(Brush value)
        {
            if (_initialBrush is null)
            {
                _initialBrush = value;
            }
        }

        //---------------------------------------------------------------------
        private void UpdateBrush()
        {
            if (UseTexture)
            {
                Brush = UseDefaultTexture ? (BackgroundSetting.TextureBackground(TextureMode) ?? BackgroundSetting.BurlwoodBackground) : LayoutBackground.GetUserImage(Filename); // 8.0.4
            }
            else
            {
                if (UseDefaultColor)
                {
                    Color = ((SolidColorBrush)BackgroundSetting.DefaultTextBackground).Color;
                }
                Brush = (Color is not null ? new SolidColorBrush(Color.Value) : null);
            }
        }
    }

    //=========================================================================
    [ValueConversion(typeof(BackgroundMode), typeof(Visibility))]
    public class BackgroundMode2VisibilityConverter : IValueConverter
    {
        //---------------------------------------------------------------------
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is BackgroundMode mode && mode != BackgroundMode.Text ? Visibility.Visible : Visibility.Collapsed;
        }

        //---------------------------------------------------------------------
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
