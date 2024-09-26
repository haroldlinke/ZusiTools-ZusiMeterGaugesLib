using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Components
{
    [DisplayName("Baugruppe Stromabnehmer")]
    public class ComponentStromabnehmer : ComponentControl
    {
        private readonly Dictionary<ZFtdID, Stromabnehmer> _additionalIDs = new Dictionary<ZFtdID, Stromabnehmer>()
        {
            { ZFtdID.Stromabnehmer, new Stromabnehmer() },
            { ZFtdID.SteuerwagenStromabnehmer, new Stromabnehmer() }
        };

        private bool _lmbDown;
        private int _curValue;

        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyMiddleFrameLit = DependencyProperty.RegisterReadOnly(
            "MiddleFrameLit",
            typeof(bool),
            typeof(ComponentStromabnehmer),
            new PropertyMetadata(false));
        public static readonly DependencyProperty MiddleFrameLitProperty = _keyMiddleFrameLit.DependencyProperty;
        public bool MiddleFrameLit
        {
            get { return (bool)GetValue(MiddleFrameLitProperty); }
            private set { SetValue(_keyMiddleFrameLit, value); }
        }

        //---------------------------------------------------------------------
        [Browsable(false)]
        public override ZFtdID FtdID
        {
            get { return _additionalIDs.Keys.ElementAt(0); }
            set { }
        }

        //---------------------------------------------------------------------
        static ComponentStromabnehmer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ComponentStromabnehmer), new FrameworkPropertyMetadata(typeof(ComponentStromabnehmer)));
        }

        //---------------------------------------------------------------------
        public ComponentStromabnehmer()
        {
            MouseLeftButtonDown += ComponentStromabnehmer_MouseLeftButtonDown;
            MouseLeftButtonUp += (s, e) => _lmbDown = false;
            DataContext = _additionalIDs[ZFtdID.Stromabnehmer];
        }

        //---------------------------------------------------------------------
        public override IEnumerable<ZFtdID> GetAdditionalIDs()
        {
            return _additionalIDs.Keys;
        }

        //---------------------------------------------------------------------
        public override bool SetFtdData(FtdDataReceivedEventArgs e)
        {
            foreach (FtdIdValuePair p in e.Values)
            {
                if (_additionalIDs.ContainsKey(p.ID) && p.Value is Stromabnehmer sa)
                {
                    _additionalIDs[p.ID].Update(sa);
                }
            }

            return false;
        }

        //---------------------------------------------------------------------
        private void ComponentStromabnehmer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!_lmbDown)
            {
                _lmbDown = true;
                _curValue = (_curValue + 1) & 1;
                DataContext = _additionalIDs[_additionalIDs.Keys.ElementAt(_curValue)];
                MiddleFrameLit = _curValue == 1;
            }
        }
    }
}
