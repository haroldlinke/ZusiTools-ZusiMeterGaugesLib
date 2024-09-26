using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ZusiMeterGaugesLib.Gauges
{
    public struct AdditionalLabel
    {
        public string Label { get; set; }
        public double Value { get; set; }
    }

    public class Dial : Control
    {
        //---------------------------------------------------------------------
        public static readonly DependencyProperty AdditionalLabelsProperty = DependencyProperty.Register(
            "AdditionalLabels",
            typeof(ObservableCollection<AdditionalLabel>),
            typeof(Dial),
            new FrameworkPropertyMetadata(/*new ObservableCollection<AdditionalLabel>()*/null/*, FrameworkPropertyMetadataOptions.AffectsRender*/));
        [Category("Dial")]
        public ObservableCollection<AdditionalLabel> AdditionalLabels
        {
            get { return (ObservableCollection<AdditionalLabel>)GetValue(AdditionalLabelsProperty); }
            set { SetValue(AdditionalLabelsProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty InscriptionOffsetProperty = DependencyProperty.Register(
            "InscriptionOffset",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double InscriptionOffset
        {
            get { return (double)GetValue(InscriptionOffsetProperty); }
            set { SetValue(InscriptionOffsetProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty LabelingFrequencyProperty = DependencyProperty.Register(
            "LabelingFrequency",
            typeof(uint),
            typeof(Dial),
            new FrameworkPropertyMetadata(1u, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public uint LabelingFrequency
        {
            get { return (uint)GetValue(LabelingFrequencyProperty); }
            set { SetValue(LabelingFrequencyProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(100.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            "Minimum",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty ScaleProperty = DependencyProperty.Register(
            "Scale",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double Scale
        {
            get { return (double)GetValue(ScaleProperty); }
            set { SetValue(ScaleProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SmallTickFrequencyProperty = DependencyProperty.Register(
            "SmallTickFrequency",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double SmallTickFrequency
        {
            get { return (double)GetValue(SmallTickFrequencyProperty); }
            set { SetValue(SmallTickFrequencyProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
            "StrokeThickness",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double StrokeThickness
        {
            get { return (double)GetValue(StrokeThicknessProperty); }
            set { SetValue(StrokeThicknessProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SmallTickLengthProperty = DependencyProperty.Register(
            "SmallTickLength",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double SmallTickLength
        {
            get { return (double)GetValue(SmallTickLengthProperty); }
            set { SetValue(SmallTickLengthProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty SuppressFirstTickLabelProperty = DependencyProperty.Register(
            "SuppressFirstTickLabel",
            typeof(bool),
            typeof(Dial),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public bool SuppressFirstTickLabel
        {
            get { return (bool)GetValue(SuppressFirstTickLabelProperty); }
            set { SetValue(SuppressFirstTickLabelProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TickFrequencyProperty = DependencyProperty.Register(
            "TickFrequency",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(10.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double TickFrequency
        {
            get { return (double)GetValue(TickFrequencyProperty); }
            set { SetValue(TickFrequencyProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty TickLengthProperty = DependencyProperty.Register(
            "TickLength",
            typeof(double),
            typeof(Dial),
            new FrameworkPropertyMetadata(6.0, FrameworkPropertyMetadataOptions.AffectsRender));
        [Browsable(true)]
        [Category("Dial")]
        public double TickLength
        {
            get { return (double)GetValue(TickLengthProperty); }
            set { SetValue(TickLengthProperty, value); }
        }

        //---------------------------------------------------------------------
        static Dial()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Dial), new FrameworkPropertyMetadata(typeof(Dial)));
        }

        //---------------------------------------------------------------------
        public Dial()
        {
            AdditionalLabels = new ObservableCollection<AdditionalLabel>();
        }
    }
}
