// ComponentTracking.cs - Version: 8.0.3 (2026-12-08) - aus ZusiMeter uebernommen; Karte, Streckenplan und Tracking-Fenster ueber ITrackingHost statt direktem Zugriff auf ZusiMeter
using Sovoma;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ZusiFahrpultLib;
using ZusiFahrpultLib.ZusiRemote;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;

namespace ZusiMeterGaugesLib.Components
{
  public class Tracking : ObservableObject, IUpdateable
  {

    private uint _value;

    public Tracking()
    {
    }

    internal Tracking(ZusiRemoteControlCommonAttribute attr)
    {
      _value = (uint)attr.GetValue<float>();
    }

    public void Update(IUpdateable source)
    {
      if (source is Tracking tracking)
      {
        _value = tracking._value;
        //RaisePropertyChanged(_allProperties);
      }
    }
  }

  [DisplayName("Baugruppe Tracking")]
  public class ComponentTracking : ComponentControl //Gauge
  {
    private readonly Dictionary<ZFtdID, Tracking> _additionalIDs = new Dictionary<ZFtdID, Tracking>()
        {
            { ZFtdID.UTM_Zone, new Tracking() },
            { ZFtdID.UTM_RefX, new Tracking() },
            { ZFtdID.UTM_RefY, new Tracking() },
            { ZFtdID.xKoordinate, new Tracking() },
            { ZFtdID.yKoordinate, new Tracking() }
        };

    //UTM Daten
    public int _utmX = 0;
    public int _utmY = 0;
    public int _zone = 0;
    public char _zoneField = ' ';
    public string _zone2 = "";
    public int _xkoordinate = 0;
    public int _ykoordinate = 0;
    public double _drehwinkel_z = 0;
    public string _zugDatei = "";


    //---------------------------------------------------------------------
    //public override IEnumerable<ZFtdID> GetAdditionalIDs()
    //{
    //  return new ZFtdID[] { ZFtdID.UTM_Zone, ZFtdID.UTM_RefX, ZFtdID.UTM_RefY };
    //}

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FtdIDProperty = DependencyProperty.Register(
            "FtdID",
            typeof(ZFtdID),
            typeof(ComponentTracking),
            new PropertyMetadata(ZFtdID.UTM_Zone));
    [Category("Component")]
    public override ZFtdID FtdID
    {
      get => (ZFtdID)GetValue(FtdIDProperty);
      set => SetValue(FtdIDProperty, value);
    }


    //---------------------------------------------------------------------
    public override IEnumerable<ZProgID> GetProgIDs()
    {
      return new ZProgID[] { ZProgID.Zugdatei };
    }

    //---------------------------------------------------------------------
    public override bool SetFtdData(FtdDataReceivedEventArgs f)
    {
      
      bool koordinates_changed = false;
      if (TrackingHost.Current == null || !TrackingHost.Current.IsTrackingAvailable) // 8.0.3: statt direktem Zugriff auf ZusiMeter
        return false; 
      //DataManager.Instance.zusiMeterControl.ZusiMeter_DataProcessor(result);
      //FtdDataReceivedEventArgs f = result as FtdDataReceivedEventArgs;
      if (f != null)
      {
        //this._gauges.ForEach((Action<IGauge>)(g => g.SetFtdData(f)));
        foreach (FtdIdValuePair p in f.Values)
        {
          switch (p.ID)
          {
            case ZFtdID.UTM_RefX:
              _utmX = p.GetValue<int>();
              break;
            case ZFtdID.UTM_RefY:
              _utmY = p.GetValue<int>();
              break;
            case ZFtdID.UTM_Zone:
              _zone = p.GetValue<int>();
              break;
            case ZFtdID.UTM_Zone2:
              _zone2 = "U"; // p.GetValue<string>();
              break;
            case ZFtdID.xKoordinate:
              _xkoordinate = p.GetValue<int>();
              koordinates_changed = true;
              break;
            case ZFtdID.yKoordinate:
              _ykoordinate = p.GetValue<int>();
              break;
            case ZFtdID.Drehwinkel_z_Achse:
              _drehwinkel_z = p.GetValue<double>();
              break;
          }
        }

        if (koordinates_changed)
        {
          //Log.Debug("Fahrpult_DataProcessor - UTM" + _utmX.ToString() + "," + _utmY.ToString() + "," + _zone.ToString() + "," + _zone2 + "," + _xkoordinate.ToString() + "," + _ykoordinate.ToString());
          double utmX = _utmX + _xkoordinate / 1000.0;
          double utmY = _utmY + _ykoordinate / 1000.0;
          TrackingHost.Current.UpdatePosition(utmX, utmY, _zone, _drehwinkel_z); // 8.0.3: Karte/Streckenplan aktualisiert die Anwendung
          //FahrschuleConnect();
        }
      }

      return false;
    }

    //---------------------------------------------------------------------
    public override void SetProgData(ProgDataReceivedEventArgs e)
    {
      if ((from ProgIdValuePair p in e.Values
           where p.ID == ZProgID.Zugdatei
           select p.Value).FirstOrDefault() is string _zugDatei)
      {
        //Log.Debug("Fahrpult_DataProcessor zugDatei" + _zugDatei);

        TrackingHost.Current?.ZugdateiChanged(_zugDatei); // 8.0.3: Pfad aufloesen und Streckenplan laden macht die Anwendung
      }
    }




    private bool _lmbDown;
    private int _curValue;

    //---------------------------------------------------------------------
    //private static readonly DependencyPropertyKey _keyMiddleFrameLit = DependencyProperty.RegisterReadOnly(
    //    "MiddleFrameLit",
    //    typeof(bool),
    //    typeof(ComponentTracking),
    //    new PropertyMetadata(false));
    //public static readonly DependencyProperty MiddleFrameLitProperty = _keyMiddleFrameLit.DependencyProperty;
    //public bool MiddleFrameLit
    //{
    //  get { return (bool)GetValue(MiddleFrameLitProperty); }
    //  private set { SetValue(_keyMiddleFrameLit, value); }
    //}

    ////---------------------------------------------------------------------
    //[Browsable(false)]
    //public override ZFtdID FtdID
    //{
    //  get { return _additionalIDs.Keys.ElementAt(0); }
    //  set { }
    //}

    //---------------------------------------------------------------------
    static ComponentTracking()
    {
      DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentTracking), new FrameworkPropertyMetadata(typeof(ComponentTracking)));
    }

    //---------------------------------------------------------------------
    public ComponentTracking()
    {
      MouseLeftButtonDown += ComponentTracking_MouseLeftButtonDown;
      MouseLeftButtonUp += (s, e) => _lmbDown = false;
      //DataContext = _additionalIDs[ZFtdID.UTM_Zone];
    }

    //---------------------------------------------------------------------
    public override IEnumerable<ZFtdID> GetAdditionalIDs()
    {
      return _additionalIDs.Keys;
    }

    //---------------------------------------------------------------------
    //public override bool SetFtdData(FtdDataReceivedEventArgs e)
    //{
    //  foreach (FtdIdValuePair p in e.Values)
    //  {
    //    if (_additionalIDs.ContainsKey(p.ID))
    //    {

    //    }
    //  }

    //  return false;
    //}




    //---------------------------------------------------------------------
    private void ComponentTracking_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {

      if (!_lmbDown)
      {
        _lmbDown = true;


        TrackingHost.Current?.OpenTrackingWindow(); // 8.0.3: ueber die Anwendung

        //_curValue = (_curValue + 1) & 1;
        ////DataContext = _additionalIDs[_additionalIDs.Keys.ElementAt(_curValue)];
        //MiddleFrameLit = _curValue == 1;
      }
    }
  }
}
