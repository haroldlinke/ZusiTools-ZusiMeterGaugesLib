using Sovoma.WPF;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
using ZusiMeterGaugesLib.Common;

namespace ZusiMeterGaugesLib.Editors
{
    /// <summary>
    /// Interaktionslogik für BrushEditor.xaml
    /// </summary>
    public partial class BrushEditor : UserControl, ITypeEditor
    {
        private LayoutBackground _instance;

        public static readonly DependencyProperty IsDialogOpenProperty = DependencyProperty.Register(
            "IsDialogOpen",
            typeof(bool),
            typeof(BrushEditor),
            new PropertyMetadata(false, OnIsDialogOpenChanged));
        public bool IsDialogOpen
        {
            get => (bool)GetValue(IsDialogOpenProperty);
            set => SetValue(IsDialogOpenProperty, value);
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(Brush),
            typeof(BrushEditor),
            new PropertyMetadata(null));
        public Brush Value
        {
            get => (Brush)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly RoutedEvent DefaultDialBackgroundSettingsChangedEvent = EventManager.RegisterRoutedEvent(
            "DefaultDialBackgroundSettingsChanged",
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(BrushEditor));

        public static readonly RoutedEvent DefaultTextBackgroundSettingsChangedEvent = EventManager.RegisterRoutedEvent(
            "DefaultTextBackgroundSettingsChanged",
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(BrushEditor));

        public BrushEditor()
        {
            InitializeComponent();
        }

        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            _instance = propertyItem.Instance as LayoutBackground;
            if (_instance is not null)
            {
                Binding b = new("Background")
                {
                    Source = _instance,
                    Mode = BindingMode.OneWay
                };
                BindingOperations.SetBinding(this, ValueProperty, b);
            }
            return this;
        }

        private static void OnIsDialogOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as BrushEditor)?.OnIsDialogOpenChanged((bool)e.NewValue);
        }

        private void OnIsDialogOpenChanged(bool value)
        {
            if (value)
            {
                BrushEditorDialog dlg = new()
                {
                    Owner = this.GetVisualAncestor<Window>()
                };
                switch (_instance.BackgroundMode)
                {
                    case BackgroundMode.Burlwood:
                    case BackgroundMode.Carbon: // 8.0.4
                    case BackgroundMode.NightBlue:
                    case BackgroundMode.BrushedMetal:
                    case BackgroundMode.Desk:
                        dlg.TextureMode = _instance.BackgroundMode;
                        dlg.UseDefaultTexture = true;
                        dlg.UseTexture = true;
                        dlg.UseDefaultColor = false;
                        break;
                    case BackgroundMode.UserImage:
                        dlg.TextureMode = BackgroundMode.UserImage; // 8.0.4
                        dlg.UseDefaultTexture = false;
                        dlg.UseTexture = true;
                        dlg.Filename = _instance.Filename;
                        dlg.UseDefaultColor = false;
                        break;
                    case BackgroundMode.Color:
                        dlg.UseDefaultTexture = true; // 8.0.4: Texturauswahl steht auf Wurzelholz
                        dlg.UseTexture = false;
                        dlg.UseDefaultColor = _instance.Color is not null;
                        dlg.Color = _instance.Color;
                        break;
                    case BackgroundMode.Text:
                        dlg.IsTextMode = true;
                        dlg.UseDefaultTexture = true; // 8.0.4
                        dlg.UseDefaultColor = true;
                        dlg.UseTexture = false;
                        break;
                }
                if (dlg.ShowDialog() == true)
                {
                    if (dlg.IsTextMode)
                    {
                        _instance.Color = dlg.Color.Value;
                    }
                    else if (dlg.UseTexture)
                    {
                        if (dlg.UseDefaultTexture)
                        {
                            _instance.BackgroundMode = dlg.TextureMode; // 8.0.4: Wurzelholz oder moderner Hintergrund
                        }
                        else
                        {
                            _instance.Filename = dlg.Filename;
                            _instance.BackgroundMode = BackgroundMode.UserImage;
                        }
                    }
                    else
                    {
                        if (dlg.UseDefaultColor)
                        {
                            _instance.Color = ((SolidColorBrush)BackgroundSetting.DefaultTextBackground).Color;
                        }
                        else
                        {
                            _instance.Color = dlg.Color.Value;
                        }
                        _instance.BackgroundMode = BackgroundMode.Color;
                    }

                    if (dlg.DefaultSettingOptions)
                    {
                        DefaultSettingTypeOptions opt = DefaultSettingTypeOptions.None;
                        if (dlg.DefaultSettingOptionsDial) opt |= DefaultSettingTypeOptions.Dial;
                        if (dlg.DefaultSettingOptionsText) opt |= DefaultSettingTypeOptions.Text;
                        int dirty = BackgroundSettings.SetSettings(opt, _instance.BackgroundMode,
                            dlg.UseTexture ? dlg.Filename : null,
                            dlg.UseTexture ? null : dlg.Color);
                        if ((dirty & 1) != 0)
                        {
                            RaiseEvent(new RoutedEventArgs(DefaultDialBackgroundSettingsChangedEvent));
                        }
                        if ((dirty & 2) != 0)
                        {
                            RaiseEvent(new RoutedEventArgs(DefaultTextBackgroundSettingsChangedEvent));
                        }
                    }
                }
                dlg.Close();

                IsDialogOpen = false;
            }
        }
    }
}
