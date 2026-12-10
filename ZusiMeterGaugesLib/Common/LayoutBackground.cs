using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Editors;
using ZusiMeterGaugesLib.Enumerations;
using ZusiMeterGaugesLib.Managers;

namespace ZusiMeterGaugesLib.Common
{
    //=========================================================================
    public enum BackgroundMode
    {
        Burlwood,
        UserImage,
        Color,
        Text,
        // 8.0.4: moderne Hintergruende (hinten angehaengt, Zahlenwerte der bisherigen bleiben gleich)
        Carbon,
        NightBlue,
        BrushedMetal,
        Desk
    }

    //=========================================================================
    [DisplayName("Fenster-Hintergrund")]
    public class LayoutBackground : DependencyObject
    {
        #region private fields

        private BackgroundMode _backgroundMode;
        private Color? _color;
        private string _filename;
        private bool _locked;

        #endregion

        #region public properties

        //---------------------------------------------------------------------
        public BackgroundMode BackgroundMode
        {
            get => _backgroundMode;
            set
            {
                if (_backgroundMode != value)
                {
                    _backgroundMode = value;
                    if (!_locked)
                    {
                        UpdateBrush();
                    }
                    OnBackgroundModeChanged();
                }
            }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _backgroundKey = DependencyProperty.RegisterReadOnly(
            "Background",
            typeof(Brush),
            typeof(LayoutBackground),
            new PropertyMetadata(null, OnBackgroundChanged));
        public static readonly DependencyProperty BackgroundProperty = _backgroundKey.DependencyProperty;
        [DisplayName("Textur/Farbe")]
        [Description("Ändert den Hintergrund des Fensters")]
        [Editor(typeof(BrushEditor), typeof(BrushEditor))]
        public Brush Background
        {
            get => (Brush)GetValue(BackgroundProperty);
            private set { SetValue(_backgroundKey, value); }
        }

        //---------------------------------------------------------------------
        // 8.0.4: Design der Instrumente (Standard, A, B, C), wird im Element Background als Attribut "design" gespeichert
        public static readonly DependencyProperty DesignProperty = DependencyProperty.Register(
            "Design",
            typeof(GaugeDesign),
            typeof(LayoutBackground),
            new PropertyMetadata(GaugeDesign.Standard, (d, e) => (d as LayoutBackground).DesignChanged?.Invoke(d, EventArgs.Empty)));
        [DisplayName("Design")]
        [Description("Aussehen der Instrumente: Standard (bisher), A (Führerstand, flach und dunkel), B (Glas, dunkelblau mit leuchtendem Zeiger) oder C (Hell, helles Zifferblatt mit rotem Zeiger)")]
        public GaugeDesign Design
        {
            get => (GaugeDesign)GetValue(DesignProperty);
            set => SetValue(DesignProperty, value);
        }

        //---------------------------------------------------------------------
        public Color? Color
        {
            get => _color;
            set
            {
                if (_color != value)
                {
                    _color = value;
                    UpdateBrush();
                }
            }
        }

        //---------------------------------------------------------------------
        public string Filename
        {
            get => _filename;
            set
            {
                if (string.Compare(_filename, value, true) != 0)
                {
                    _filename = value;
                    UpdateBrush();
                }
            }
        }

        #endregion

        #region public event's

        public event EventHandler BackgroundChanged;
        public event EventHandler BackgroundModeChanged;
        public event EventHandler DesignChanged; // 8.0.4

        #endregion

        #region public static method's

        //---------------------------------------------------------------------
        public static Brush GetUserImage(string filename)
        {
            if (!string.IsNullOrEmpty(filename) && File.Exists(filename))
            {
                BitmapImage bi = new();
                using (FileStream fs = new(filename, FileMode.Open, FileAccess.Read))
                {
                    bi.BeginInit();
                    bi.CacheOption = BitmapCacheOption.OnLoad;
                    bi.StreamSource = fs;
                    bi.EndInit();
                }
                ImageBrush ib = new(bi)
                {
                    Stretch = Stretch.None,
                    TileMode = TileMode.Tile,
                    Viewport = new Rect(0, 0, bi.Width, bi.Height),
                    ViewportUnits = BrushMappingMode.Absolute
                };
                return ib;
            }

            return null;
        }

        #endregion

        #region ctor/dtor

        //---------------------------------------------------------------------
        public LayoutBackground()
        {
            UpdateBrush();
        }

        //---------------------------------------------------------------------
        public LayoutBackground(XElement x)
        {
            Initialize(x);
        }

        //---------------------------------------------------------------------
        public LayoutBackground(BackgroundMode mode, string value)
        {
            string v;

            BackgroundMode = mode;

            switch (mode)
            {
                case BackgroundMode.UserImage:
                    _filename = value;
                    break;
                case BackgroundMode.Color:
                    v = value.StartsWith("#") ? value : "#" + value;
                    _color = (Color)ColorConverter.ConvertFromString(v);
                    break;
            }
        }

        //---------------------------------------------------------------------
        public LayoutBackground(Color color)
        {
            _color = color;
            BackgroundMode = BackgroundMode.Color;
        }

        #endregion

        #region public method's

        //---------------------------------------------------------------------
        public void Initialize(BackgroundSetting bs)
        {
            Design = GaugeDesign.Standard; // 8.0.4
            _color = bs.Color;
            _filename = bs.Filename;
            BackgroundMode = bs.BackgroundMode;
        }

        //---------------------------------------------------------------------
        public void Initialize(XElement x)
        {
            _locked = true;
            try
            {
                Design = DesignManager.Parse(x.Attribute("design")?.Value); // 8.0.4
                string mode = x.Attribute("mode").Value;
                if (mode == "userimage")
                {
                    BackgroundMode = BackgroundMode.UserImage;
                }
                else if (mode == "color")
                {
                    BackgroundMode = BackgroundMode.Color;
                }
                else if (mode == "text")
                {
                    BackgroundMode = BackgroundMode.Text;
                }
                else if (mode == "carbon") // 8.0.4
                {
                    BackgroundMode = BackgroundMode.Carbon;
                }
                else if (mode == "nightblue") // 8.0.4
                {
                    BackgroundMode = BackgroundMode.NightBlue;
                }
                else if (mode == "brushedmetal") // 8.0.4
                {
                    BackgroundMode = BackgroundMode.BrushedMetal;
                }
                else if (mode == "desk") // 8.0.4
                {
                    BackgroundMode = BackgroundMode.Desk;
                }
                else // if (mode == "burlwood")
                {
                    BackgroundMode = BackgroundMode.Burlwood;
                }

                if (_backgroundMode == BackgroundMode.UserImage || _backgroundMode == BackgroundMode.Color || _backgroundMode == BackgroundMode.Text)
                {
                    XElement xv = x.Element("Value");
                    if (xv is not null)
                    {
                        string s = xv.Value;
                        if (!string.IsNullOrEmpty(s))
                        {
                            if (_backgroundMode == BackgroundMode.UserImage)
                            {
                                _filename = s;
                            }
                            else
                            {
                                if (!s.StartsWith("#"))
                                {
                                    s = "#" + s;
                                }
                                _color = (Color)ColorConverter.ConvertFromString(s);
                            }
                        }
                    }
                }
            }
            finally
            {
                _locked = false;
            }
            UpdateBrush();
        }

        //---------------------------------------------------------------------
        public void Save(XmlWriter writer)
        {
            writer.WriteStartElement("Background");
            writer.WriteAttributeString("mode", _backgroundMode.ToString().ToLower());
            if (Design != GaugeDesign.Standard) // 8.0.4
            {
                writer.WriteAttributeString("design", Design.ToString());
            }
            if (_backgroundMode == BackgroundMode.UserImage || _backgroundMode == BackgroundMode.Color || _backgroundMode == BackgroundMode.Text) // 8.0.4: eingebaute Texturen ohne Value
            {
                writer.WriteStartElement("Value");
                if (_backgroundMode == BackgroundMode.UserImage)
                {
                    writer.WriteString(_filename);
                }
                else
                {
                    writer.WriteString(_color.ToString());
                }
                writer.WriteEndElement();
            }
            writer.WriteEndElement();
        }

        #endregion

        #region private method's

        //---------------------------------------------------------------------
        private static void OnBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as LayoutBackground).OnBackgroundChanged();
        }

        //---------------------------------------------------------------------
        private void OnBackgroundChanged()
        {
            BackgroundChanged?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void OnBackgroundModeChanged()
        {
            BackgroundModeChanged?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void UpdateBrush()
        {
            switch (_backgroundMode)
            {
                case BackgroundMode.Burlwood:
                case BackgroundMode.Carbon: // 8.0.4
                case BackgroundMode.NightBlue:
                case BackgroundMode.BrushedMetal:
                case BackgroundMode.Desk:
                    Background = BackgroundSetting.TextureBackground(_backgroundMode);
                    break;

                case BackgroundMode.UserImage:
                    Background = GetUserImage(_filename);
                    break;

                case BackgroundMode.Color:
                    Background = new SolidColorBrush(_color is not null ? _color.Value : Colors.Transparent);
                    break;

                case BackgroundMode.Text:
                    if (_color is not null)
                    {
                        Background = new SolidColorBrush(_color.Value);
                    }
                    else
                    {
                        Background = BackgroundSetting.DefaultTextBackground;
                    }
                    break;
            }
        }

        #endregion
    }
}
