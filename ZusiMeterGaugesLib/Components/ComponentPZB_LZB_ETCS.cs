using log4net;
using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ATC;

namespace ZusiMeterGaugesLib.Components
{
  //---------------------------------------------------------------------
  // Kombibaugruppe PZB/LZB/ETCS
  //
  // Verhaelt sich wie die Baugruppe PZB/LZB (automatische Umschaltung PZB <-> LZB
  // ueber den Ue-Melder). Liefert Zusi zusaetzlich ETCS-Betriebsdaten
  // (00 65 -> 00 05) und ist ein ETCS-Level 0, 1, 2 oder 3 aktiv, wird auf die
  // ETCS-Anzeige (wie Baugruppe ETCS) umgeschaltet. Bei Level STM (PZB/LZB als
  // STM aktiv) oder undefiniertem Level bleibt die PZB/LZB-Anzeige.
  //---------------------------------------------------------------------
  [DisplayName("Baugruppe Zugbeeinflussung PZB_LZB_ETCS")]
  public class ComponentPZB_LZB_ETCS : ComponentPZB_LZB
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentPZB_LZB_ETCS));

    private readonly AtcObject _etcs = new(new AtcETCSSettings(), new AtcETCSRunningData());

    //---------------------------------------------------------------------
    public AtcObject ETCSData => _etcs;

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _etcsActiveKey = DependencyProperty.RegisterReadOnly(
        "ETCSActive",
        typeof(bool),
        typeof(ComponentPZB_LZB_ETCS),
        new PropertyMetadata(false));
    public static readonly DependencyProperty ETCSActiveProperty = _etcsActiveKey.DependencyProperty;
    public bool ETCSActive
    {
      get { return (bool)GetValue(ETCSActiveProperty); }
      private set { SetValue(_etcsActiveKey, value); }
    }

    //---------------------------------------------------------------------
    static ComponentPZB_LZB_ETCS()
    {
      DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentPZB_LZB_ETCS), new FrameworkPropertyMetadata(typeof(ComponentPZB_LZB_ETCS)));
    }

    //---------------------------------------------------------------------
    public override bool SetFtdData(FtdDataReceivedEventArgs e)
    {
      bool result = base.SetFtdData(e);

      foreach (FtdIdValuePair p in e.Values)
      {
        if (p.ID == ZFtdID.StatusZugbeeinflussung)
        {
          AtcObject src = null;
          if (p.Value is AtcObject a)
          {
            // ETCS ist entweder die Haupt-Bauart oder als Zusatzsystem mitgeliefert
            src = a.RunningData is AtcETCSRunningData ? a : a.ETCS;
          }

          if (src is not null)
          {
            _etcs.Update(src);
          }
          UpdateETCSActive(src is not null);
        }
      }

      return result;
    }

    //---------------------------------------------------------------------
    private void UpdateETCSActive(bool hasETCS)
    {
      bool active = hasETCS
          && _etcs.RunningData is AtcETCSRunningData r
          && (r.Level == ETCSLevel.Level0 || r.Level == ETCSLevel.Level1
              || r.Level == ETCSLevel.Level2 || r.Level == ETCSLevel.Level3);
      if (active != ETCSActive)
      {
        _log.InfoFormat("ETCS display {0}", active ? "on" : "off");
        ETCSActive = active;
      }
    }
  }
}
