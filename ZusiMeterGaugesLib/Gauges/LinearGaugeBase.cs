using Sovoma.WPF;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shapes;
using ZusiFahrpultLib;
using ZusiMeterGaugesLib.GaugeTemplates;
using ZusiMeterGaugesLib.Interfaces;
using ZusiMeterGaugesLib.Utils;

namespace ZusiMeterGaugesLib.Gauges
{
    [TemplatePart(Name = "PART_Trench", Type = typeof(Rectangle))]
    [TemplatePart(Name = "PART_PlusMinusKnob", Type = typeof(PlusMinusKnob))]
    public class LinearGaugeBase : Gauge
    {
        private uint _curIndex;

        protected PlusMinusKnob _plusMinusKnob;
        protected Rectangle _rect;

        //---------------------------------------------------------------------
        public static readonly DependencyProperty AltIDsProperty = DependencyProperty.Register(
            "AltIDs",
            typeof(ObservableCollection<ZFtdID>),
            typeof(LinearGaugeBase),
            new PropertyMetadata(null));
        [Category("Instrument")]
        public ObservableCollection<ZFtdID> AltIDs
        {
            get { return (ObservableCollection<ZFtdID>)GetValue(AltIDsProperty); }
            set { SetValue(AltIDsProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty HasUpDownProperty = DependencyProperty.Register(
            "HasUpDown",
            typeof(bool),
            typeof(LinearGaugeBase),
            new PropertyMetadata(false));
        [Category("Instrument")]
        public bool HasUpDown
        {
            get { return (bool)GetValue(HasUpDownProperty); }
            set { SetValue(HasUpDownProperty, value); }
        }

        //---------------------------------------------------------------------
        public LinearGaugeBase()
        {
            ObservableCollection<ZFtdID> altIDs = new();
            altIDs.CollectionChanged += (s, e) =>
            {
                SetAdditionalIDs(AltIDs);
            };
            SetValue(AltIDsProperty, altIDs);

            MouseLeftButtonDown += LinearGaugeBase_MouseLeftButtonDown;
        }

        //---------------------------------------------------------------------
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template is not null)
            {
                _plusMinusKnob = Template.FindName("PART_PlusMinusKnob", this) as PlusMinusKnob;
                if (_plusMinusKnob is not null)
                {
                    _plusMinusKnob.Tick += PlusMinusKnob_Tick;
                }

                _rect = Template.FindMandatoryTemplatePart<Rectangle>("PART_Trench", this);
            }

            IGaugeTemplate gt = GaugeTemplateBase.GetGaugeTemplate(this);
            gt?.ApplyTemplate(this);
        }

        //---------------------------------------------------------------------
        protected virtual void MaximumChanged(bool upwards)
        { }

        //---------------------------------------------------------------------
        private void LinearGaugeBase_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_additionalIDs.Count == 2)
            {
                _curIndex = (_curIndex + 1) & 1;
                FtdID = _additionalIDs.Keys.ElementAt((int)_curIndex);
                Value = _additionalIDs[_additionalIDs.Keys.ElementAt((int)_curIndex)];
                IsSteuerwagen = _curIndex == 1;
                AppHelper.BringZusiToFront();
            }
        }

        //---------------------------------------------------------------------
        private void PlusMinusKnob_Tick(object sender, PlusMinusKnobEventArgs e)
        {
            MaximumChanged(e.Upwards);
        }
    }
}

