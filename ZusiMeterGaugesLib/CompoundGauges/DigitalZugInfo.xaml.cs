namespace ZusiMeterGaugesLib.CompoundGauges
{
    /// <summary>
    /// Interaktionslogik für DigitalZugInfo.xaml
    /// </summary>
    public partial class DigitalZugInfo : DigitalGaugeControlBase
    {
        //---------------------------------------------------------------------
        public DigitalZugInfo()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------
        protected override void UpdateDevice(uint value)
        {
            device.UpdateDisplay(value >> 1);
        }
    }
}
