using log4net;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ATC;

namespace ZusiMeterGaugesLib.Components
{
  //---------------------------------------------------------------------
  // Baugruppe Zugbeeinflussung (ZBS)
  //
  // Zeigt die ZBS-Betriebsdaten aus dem Zusi-Datenaustausch
  // (00 65 -> 00 09) an:
  //   00 01 aktiver Betriebszustand (B, X, Z, R, ...)
  //   00 02 Grund der Zwangsbremsung
  //   00 05..00 08 Melder Ue, G, S, A (G und A koennen blinken)
  //   00 09 Zielgeschwindigkeit, 00 0A Freigabegeschwindigkeit (< 0 -> dunkel)
  //   00 0B Befehlsfahrt aktiv
  // ZBS liefert keinen Zielweg, deshalb gibt es keinen Entfernungsbalken.
  //---------------------------------------------------------------------
  [DisplayName("Baugruppe Zugbeeinflussung (ZBS)")]
  public class ComponentZBS : ComponentControl
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentZBS));

    private readonly AtcObject _atc = new(new AtcZBSSettings(), new AtcZBSRunningData());
    private readonly DispatcherTimer _blinkTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private bool _blinkPhase = true;

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
        "FtdID",
        typeof(ZFtdID),
        typeof(ComponentZBS),
        new PropertyMetadata(ZFtdID.StatusZugbeeinflussung));
    [Category("Component")]
    public override ZFtdID FtdID
    {
      get => (ZFtdID)GetValue(FtdIDProperty);
      set => SetValue(FtdIDProperty, value);
    }

    //---------------------------------------------------------------------
    // Melder G (an/blinkend) inkl. Blinktakt
    private static readonly DependencyPropertyKey _lmGOnKey = DependencyProperty.RegisterReadOnly(
        "LMGOn", typeof(bool), typeof(ComponentZBS), new PropertyMetadata(false));
    public static readonly DependencyProperty LMGOnProperty = _lmGOnKey.DependencyProperty;
    public bool LMGOn
    {
      get => (bool)GetValue(LMGOnProperty);
      private set => SetValue(_lmGOnKey, value);
    }

    //---------------------------------------------------------------------
    // Melder A (an/blinkend) inkl. Blinktakt
    private static readonly DependencyPropertyKey _lmAOnKey = DependencyProperty.RegisterReadOnly(
        "LMAOn", typeof(bool), typeof(ComponentZBS), new PropertyMetadata(false));
    public static readonly DependencyProperty LMAOnProperty = _lmAOnKey.DependencyProperty;
    public bool LMAOn
    {
      get => (bool)GetValue(LMAOnProperty);
      private set => SetValue(_lmAOnKey, value);
    }

    //---------------------------------------------------------------------
    static ComponentZBS()
    {
      DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentZBS), new FrameworkPropertyMetadata(typeof(ComponentZBS)));
    }

    //---------------------------------------------------------------------
    public ComponentZBS()
    {
      DataContext = _atc;
      _blinkTimer.Tick += BlinkTimer_Tick;
      if (_atc.RunningData is AtcZBSRunningData r)
      {
        r.PropertyChanged += RunningData_PropertyChanged;
      }
      Unloaded += (s, e) => _blinkTimer.Stop();
      Loaded += (s, e) => UpdateMelder();
    }

    //---------------------------------------------------------------------
    public override bool SetFtdData(FtdDataReceivedEventArgs e)
    {
      foreach (FtdIdValuePair p in e.Values)
      {
        if (p.ID == ZFtdID.StatusZugbeeinflussung && p.Value is AtcObject a)
        {
          // ZBS ist entweder die Haupt-Bauart oder als Zusatzsystem mitgeliefert
          AtcObject zbs = a.RunningData is AtcZBSRunningData ? a : a.ZBS;
          if (zbs is not null)
          {
            _atc.Update(zbs);
          }
          else
          {
            // Fahrzeug liefert keine ZBS-Betriebsdaten
            _log.DebugFormat("No ZBS running data for atc '{0}'", a.Bauart);
          }
        }
      }

      return false;
    }

    //---------------------------------------------------------------------
    private void RunningData_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
      if (e.PropertyName == nameof(AtcZBSRunningData.MelderG) || e.PropertyName == nameof(AtcZBSRunningData.MelderA))
      {
        UpdateMelder();
      }
    }

    //---------------------------------------------------------------------
    private void BlinkTimer_Tick(object sender, EventArgs e)
    {
      _blinkPhase = !_blinkPhase;
      UpdateMelder();
    }

    //---------------------------------------------------------------------
    private void UpdateMelder()
    {
      if (_atc.RunningData is not AtcZBSRunningData r)
      {
        return;
      }

      bool flashing = r.MelderG == StatusMelder.Flashing || r.MelderA == StatusMelder.Flashing;
      if (flashing && !_blinkTimer.IsEnabled)
      {
        _blinkPhase = true;
        _blinkTimer.Start();
      }
      else if (!flashing && _blinkTimer.IsEnabled)
      {
        _blinkTimer.Stop();
      }

      LMGOn = IsLit(r.MelderG);
      LMAOn = IsLit(r.MelderA);
    }

    //---------------------------------------------------------------------
    private bool IsLit(StatusMelder s) => s switch
    {
      StatusMelder.On => true,
      StatusMelder.Flashing => _blinkPhase,
      _ => false,
    };
  }
}
