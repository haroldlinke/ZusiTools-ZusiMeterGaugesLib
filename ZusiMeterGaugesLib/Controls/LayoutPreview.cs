using Sovoma;
using Sovoma.WPF;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using ZusiMeterGaugesLib.Common;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.Controls
{
    public struct Coordinate
    {
        public int R;
        public int C;

        public Coordinate(int r, int c)
        {
            R = r;
            C = c;
        }
    }

    public class LayoutPreview : Grid
    {
        private readonly LayoutBackground _background = new();
        private double _colWidth;
        private double _rowHeight;

        //---------------------------------------------------------------------
        private static readonly DependencyProperty InsertPositionProperty = DependencyProperty.RegisterAttached(
            "InsertPosition",
            typeof(Coordinate?),
            typeof(LayoutPreview),
            new PropertyMetadata(null));
        private static Coordinate? GetInsertPosition(DependencyObject d)
        {
            return (Coordinate?)d.GetValue(InsertPositionProperty);
        }
        private static void SetInsertPosition(DependencyObject d, Coordinate? value)
        {
            d.SetValue(InsertPositionProperty, value);
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(
            "IsReadOnly",
            typeof(bool),
            typeof(LayoutPreview),
            new PropertyMetadata(false));
        public bool IsReadOnly
        {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set { SetValue(IsReadOnlyProperty, value); }
        }

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _zoomKey = DependencyProperty.RegisterReadOnly(
            "Zoom",
            typeof(double),
            typeof(LayoutPreview),
            new PropertyMetadata(1.0));
        public static readonly DependencyProperty ZoomProperty = _zoomKey.DependencyProperty;
        public double Zoom
        {
            get => (double)GetValue(ZoomProperty);
            private set => SetValue(_zoomKey, value);
        }

        //---------------------------------------------------------------------
        public LayoutBackground LayoutBackground { get => _background; }

        //---------------------------------------------------------------------
        static LayoutPreview()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LayoutPreview), new FrameworkPropertyMetadata(typeof(LayoutPreview)));
        }

        //---------------------------------------------------------------------
        public LayoutPreview()
        {
            SizeChanged += (s, e) => CalcZoom();
        }

        //---------------------------------------------------------------------
        public void ShowPreview(string layoutFile)
        {
            Children.Clear();
            RowDefinitions.Clear();
            ColumnDefinitions.Clear();

            ZMLFile zmlFile = new(layoutFile);
            zmlFile.ParseDocument += ZmlFile_ParseDocument;
            zmlFile.Parse();
        }

        //---------------------------------------------------------------------
        private void InsertGauge(IGaugeTemplate gt)
        {
            Coordinate? coord = GetInsertPosition((DependencyObject)gt);
            if (coord is not null)
            {
                if (gt.GetGauge() is Control c)
                {
                    c.IsEnabled = IsReadOnly;

                    SetColumn(c, coord.Value.C);
                    SetColumnSpan(c, gt.SizeX);

                    SetRow(c, coord.Value.R);
                    SetRowSpan(c, gt.SizeY);

                    Children.Add(c);
                }
            }
        }

        //---------------------------------------------------------------------
        private void ZmlFile_ParseDocument(object sender, ZMLReadDocumentEventArgs e)
        {
            float version = e.Layout.GetAttrValue("version", 0f);

            XElement xb = e.Layout.Element("Background");
            if (xb is not null)
            {
                _background.Initialize(xb);
            }
            else
            {
                string displayMode = e.Layout.GetAttrValue("displayMode", "").ToLower();
                if (displayMode == "text")
                {
                    _background.Initialize(BackgroundSettings.DefaultTextBackground);
                }
                else
                {
                    _background.Initialize(BackgroundSettings.DefaultDialBackground);
                }
            }
            Managers.DesignManager.SetDesign(this, _background.Design); // 8.0.4: Design der Instrumente

            if (_background.BackgroundMode == BackgroundMode.Text)
            {
                _colWidth = 75;
                _rowHeight = 20;
                version = 1.1f;
            }
            else
            {
                _colWidth = 50;
                _rowHeight = 50;
            }

            List<IGaugeTemplate> templates = new();

            int nCols = -1;
            int nRows = -1;
            foreach (XElement x in e.Layout.Elements())
            {
                if (x.Name.LocalName == "Background")
                {
                    continue;
                }

                IGaugeTemplate gt = GaugeTemplateFactory.CreateTemplate(e.Namespace, x, version);
                if (gt is not null)
                {
                    int w = gt.Column + gt.SizeX;
                    if (w > nCols) nCols = w;
                    int h = gt.Row + gt.SizeY;
                    if (h > nRows) nRows = h;
                    Coordinate coord = new(gt.Row, gt.Column);
                    SetInsertPosition((DependencyObject)gt, coord);
                    templates.Add(gt);
                }
            }

            GridLength height = new(_rowHeight);
            while (RowDefinitions.Count < nRows)
            {
                RowDefinitions.Add(new RowDefinition() { Height = height });
            }

            GridLength width = new(_colWidth);
            while (ColumnDefinitions.Count < nCols)
            {
                ColumnDefinitions.Add(new ColumnDefinition() { Width = width });
            }

            templates.ForEach(t => InsertGauge(t));

            CalcZoom();
        }

        private void CalcZoom()
        {
            Border brd = this.GetVisualAncestor<Border>();
            if (brd is not null)
            {
                Thickness padding = brd.Padding;
                Thickness border = brd.BorderThickness;
                double width = brd.ActualWidth - padding.Left - padding.Right - border.Left - border.Right;
                double height = brd.ActualHeight - padding.Top - padding.Bottom - border.Top - border.Bottom;
                Zoom = Math.Min(
                    Math.Min(width / (ColumnDefinitions.Count * _colWidth), 1.0),
                    Math.Min(height / (RowDefinitions.Count * _rowHeight), 1.0));
            }
        }
    }
}
