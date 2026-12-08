using log4net;
using System.ComponentModel;
using System.Windows;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ATC;

namespace ZusiMeterGaugesLib.Components
{
  //---------------------------------------------------------------------
  // Baugruppe Zugbeeinflussung (ETCS)
  //
  // 1:1 von der LZB-Baugruppe abgeleitet: Weg, VZiel, VSoll und der
  // herunterlaufende Balken kommen aus den ETCS-Betriebsdaten
  // (Zusi-Datenaustausch 00 65 -> 00 05: 00 0A Zielweg, 00 09 Zielgeschwindigkeit,
  // 00 0D Sollgeschwindigkeit). Statt der LZB-Melder werden ein LM "Level"
  // (00 01) und ein Symbol fuer die Betriebsart (00 02) angezeigt.
  //---------------------------------------------------------------------
  [DisplayName("Baugruppe Zugbeeinflussung (ETCS)")]
  public class ComponentETCS : ComponentControl
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentETCS));

    private readonly AtcObject _atc = new(new AtcETCSSettings(), new AtcETCSRunningData());

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
        "FtdID",
        typeof(ZFtdID),
        typeof(ComponentETCS),
        new PropertyMetadata(ZFtdID.StatusZugbeeinflussung));
    [Category("Component")]
    public override ZFtdID FtdID
    {
      get => (ZFtdID)GetValue(FtdIDProperty);
      set => SetValue(FtdIDProperty, value);
    }

    //---------------------------------------------------------------------
    static ComponentETCS()
    {
      DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentETCS), new FrameworkPropertyMetadata(typeof(ComponentETCS)));
    }

    //---------------------------------------------------------------------
    public ComponentETCS()
    {
      DataContext = _atc;
    }

    //---------------------------------------------------------------------
    public override bool SetFtdData(FtdDataReceivedEventArgs e)
    {
      foreach (FtdIdValuePair p in e.Values)
      {
        if (p.ID == ZFtdID.StatusZugbeeinflussung && p.Value is AtcObject a)
        {
          // ETCS ist entweder die Haupt-Bauart oder als Zusatzsystem mitgeliefert
          AtcObject etcs = a.RunningData is AtcETCSRunningData ? a : a.ETCS;
          if (etcs is null)
          {
            // Fahrzeug liefert keine ETCS-Betriebsdaten (z.B. reine PZB/LZB-Bauart)
            _log.DebugFormat("No ETCS running data for atc '{0}'", a.Bauart);
          }
          else
          {
            _atc.Update(etcs);
          }
        }
      }

      return false;
    }
  }
}
