using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using ZusiMeterGaugesLib.Converter;
using ZusiMeterGaugesLib.Enumerations;

namespace ZusiMeterGaugesLib.Gauges
{
    [TemplatePart(Name = "PART_Content", Type = typeof(TextBlock))]
    public class UnitDisplay : Control
    {
        private static readonly MeasuringUnit2String _mu2s = new();

        private TextBlock _content;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            "Orientation",
            typeof(Orientation),
            typeof(UnitDisplay),
            new PropertyMetadata(Orientation.Horizontal));
        [Category("Darstellung")]
        public Orientation Orientation
        {
            get { return (Orientation)GetValue(OrientationProperty); }
            set { SetValue(OrientationProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
            "Unit",
            typeof(MeasuringUnit),
            typeof(UnitDisplay),
            new PropertyMetadata(MeasuringUnit.None, OnUnitChanged));
        [Category("Instrument")]
        public MeasuringUnit Unit
        {
            get { return (MeasuringUnit)GetValue(UnitProperty); }
            set { SetValue(UnitProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TextAlignmentProperty = DependencyProperty.Register(
            "TextAlignment",
            typeof(TextAlignment),
            typeof(UnitDisplay),
            new FrameworkPropertyMetadata(TextAlignment.Right));
        public TextAlignment TextAlignment
        {
            get { return (TextAlignment)GetValue(TextAlignmentProperty); }
            set { SetValue(TextAlignmentProperty, value); }
        }

        //---------------------------------------------------------------------
        static UnitDisplay()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(UnitDisplay), new FrameworkPropertyMetadata(typeof(UnitDisplay)));
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _content = Template.FindName("PART_Content", this) as TextBlock;
                UpdateContent(Unit);
            }
        }

        //---------------------------------------------------------------------
        private static void OnUnitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as UnitDisplay).OnUnitChanged((MeasuringUnit)e.NewValue);
        }

        //---------------------------------------------------------------------
        private void OnUnitChanged(MeasuringUnit value)
        {
            UpdateContent(value);
        }

        //---------------------------------------------------------------------
        private void UpdateContent(MeasuringUnit value)
        {
            if (_content is null)
                return;

            string s = (string)_mu2s.Convert(value, typeof(string), null, CultureInfo.CurrentCulture);

            List<Run> runs = new();

            StringBuilder sb = new();
            bool super = false;
            bool sub = false;
            foreach (char c in s)
            {
                if (c == '^' || c == '\'')
                {
                    if (sb.Length > 0)
                    {
                        Run r = new(sb.ToString());
                        if (super)
                        {
                            r.Typography.Variants = FontVariants.Superscript;
                        }
                        else if (sub)
                        {
                            r.Typography.Variants = FontVariants.Subscript;
                        }
                        runs.Add(r);
                        sb.Clear();
                    }
                    if (c == '^')
                        super = !super;
                    if (c == '\'')
                        sub = !sub;
                }
                else
                {
                    sb.Append(c);
                }
            }
            if (sb.Length > 0)
            {
                Run r = new(sb.ToString());
                if (super)
                {
                    r.Typography.Variants = FontVariants.Superscript;
                }
                else if (sub)
                {
                    r.Typography.Variants = FontVariants.Subscript;
                }
                runs.Add(r);
            }

            _content.Inlines.Clear();
            if (runs.Count > 0)
                _content.Inlines.AddRange(runs);
        }
    }
}
