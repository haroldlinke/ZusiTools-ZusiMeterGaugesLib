using Sovoma;
using Sovoma.WPF;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace ZusiMeterGaugesLib.Common
{
    //=========================================================================
    [Flags]
    public enum DefaultSettingTypeOptions
    {
        None = 0,
        Dial = 1 << 0,
        Text = 1 << 1
    }

    //=========================================================================
    [TypeConverter(typeof(BackgroundSettingConverter))]
    [SettingsSerializeAs(SettingsSerializeAs.String)]
    public sealed class BackgroundSetting : ObservableObject
    {
        private static Brush _theBackground = (Brush)Application.Current.FindResource(GaugeColors.TileBrushKey);  // Brushes.Transparent;// **HLI

        public static readonly Brush BurlwoodBackground = (Brush)Application.Current.FindResource(GaugeColors.BurlwoodBrushKey);

        //---------------------------------------------------------------------
        /// <summary>8.0.4: Pinsel der eingebauten Texturen (Wurzelholz und moderne Hintergruende), sonst null.</summary>
        public static Brush TextureBackground(BackgroundMode mode)
        {
            return mode switch
            {
                BackgroundMode.Burlwood => BurlwoodBackground,
                BackgroundMode.Carbon => (Brush)Application.Current.TryFindResource(GaugeColors.CarbonBrushKey),
                BackgroundMode.NightBlue => (Brush)Application.Current.TryFindResource(GaugeColors.NightBlueBrushKey),
                BackgroundMode.BrushedMetal => (Brush)Application.Current.TryFindResource(GaugeColors.BrushedMetalBrushKey),
                BackgroundMode.Desk => (Brush)Application.Current.TryFindResource(GaugeColors.DeskBrushKey),
                _ => null
            };
        }

        /// <summary>8.0.4: true fuer eingebaute Texturen (kein Dateiname, keine Farbe).</summary>
        public static bool IsBuiltinTexture(BackgroundMode mode) => TextureBackground(mode) is not null;
        public static Brush DefaultDialBackground => _theBackground;
        public static readonly Brush DefaultTextBackground = (Brush)Application.Current.FindResource(GaugeColors.DigitalDisplay_BackgroundBrushKey);

        private BackgroundMode _defaultBackgroundMode;
        private string _value;
        private Color? _color;

        //---------------------------------------------------------------------
        public BackgroundMode BackgroundMode
        {
            get => _defaultBackgroundMode;
            internal set
            {
                if (_defaultBackgroundMode != value)
                {
                    _defaultBackgroundMode = value;
                    RaisePropertyChanged(nameof(BackgroundMode));
                }
            }
        }

        //---------------------------------------------------------------------
        public Color? Color
        {
            get => _color;
            internal set
            {
                if (_color != value)
                {
                    _color = value;
                    RaisePropertyChanged(nameof(Color));
                }
            }
        }

        //---------------------------------------------------------------------
        public string Filename
        {
            get => _value;
            internal set
            {
                if (string.Compare(_value, value, true) != 0)
                {
                    _value = value;
                    RaisePropertyChanged(nameof(Filename));
                }
            }
        }

        //---------------------------------------------------------------------
        internal BackgroundSetting(BackgroundMode mode)
        {
            _defaultBackgroundMode = mode;
        }

        //---------------------------------------------------------------------
        internal BackgroundSetting(string serialized)
        {
            string[] ss = serialized.Split(new char[] { ',' });
            _defaultBackgroundMode = (BackgroundMode)Enum.Parse(typeof(BackgroundMode), ss[0], true);
            _value = ss[1];
            if (_value.StartsWith("#"))
            {
                _color = (Color)ColorConverter.ConvertFromString(_value);
            }
        }

        //---------------------------------------------------------------------
        public static void SetVintageBackground()
        {
            _theBackground = (Brush)Application.Current.FindResource(GaugeColors.BurlwoodBrushKey);
        }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            return string.Format("{0},{1}", _defaultBackgroundMode, _color is not null ? _color.ToString() : _value);
        }
    }

    //=========================================================================
    public sealed class BackgroundSettings : Singleton<BackgroundSettings>, ISingletonBase
    {
        private BackgroundSetting _dial = new(BackgroundMode.Burlwood);
        private BackgroundSetting _text = new(BackgroundMode.Text);
        private int _dirty;

        public static BackgroundSetting DefaultDialBackground { get => Instance._dial; }
        public static BackgroundSetting DefaultTextBackground { get => Instance._text; }

        //---------------------------------------------------------------------
        public void Initialize()
        {
            _dial.PropertyChanged += (s, e) => _dirty |= 1;
            _text.PropertyChanged += (s, e) => _dirty |= 2;
        }

        //---------------------------------------------------------------------
        private void ApplyUserSettings_impl(BackgroundSetting dial, BackgroundSetting text)
        {
            if (dial is not null)
            {
                _dial = dial;
                _dial.PropertyChanged += (s, e) => _dirty |= 1;
            }

            if (text is not null)
            {
                _text = text;
                _text.PropertyChanged += (s, e) => _dirty |= 2;
            }
        }

        //---------------------------------------------------------------------
        private int SetSettings_impl(DefaultSettingTypeOptions flags, BackgroundMode mode, string filename, Color? color)
        {
            _dirty &= ~1;
            if (flags.HasFlag(DefaultSettingTypeOptions.Dial))
            {
                _dial.BackgroundMode = mode;
                switch (mode)
                {
                    default:
                        _dial.Filename = null;
                        _dial.Color = null;
                        break;

                    case BackgroundMode.UserImage:
                        _dial.Filename = filename;
                        _dial.Color = null;
                        break;

                    case BackgroundMode.Color:
                        _dial.Filename = null;
                        _dial.Color = color;
                        break;
                }
            }

            _dirty &= ~2;
            if (flags.HasFlag(DefaultSettingTypeOptions.Text))
            {
                _text.BackgroundMode = mode;
                switch (mode)
                {
                    default:
                        _text.Filename = null;
                        _text.Color = null;
                        break;

                    case BackgroundMode.Color:
                        _text.Filename = null;
                        _text.Color = color;
                        break;
                }
            }

            return _dirty;
        }

        //---------------------------------------------------------------------
        public static void ApplyUserSettings(BackgroundSetting dial, BackgroundSetting text)
        {
            Instance.ApplyUserSettings_impl(dial, text);
        }

        //---------------------------------------------------------------------
        public static int SetSettings(DefaultSettingTypeOptions flags, BackgroundMode mode, string filename, Color? color)
        {
            return Instance.SetSettings_impl(flags, mode, filename, color);
        }
    }

    //=========================================================================
    public sealed class BackgroundSettingConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return sourceType == typeof(string);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            return value is string s ? new BackgroundSetting(s) : base.ConvertFrom(context, culture, value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            return destinationType == typeof(string) ? ((BackgroundSetting)value).ToString() : base.ConvertTo(context, culture, value, destinationType);
        }
    }
}