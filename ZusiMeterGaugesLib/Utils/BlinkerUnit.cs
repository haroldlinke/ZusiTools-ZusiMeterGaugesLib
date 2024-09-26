using Sovoma;
using Sovoma.WPF;
using System;
using System.Timers;

namespace ZusiMeterGaugesLib.Utils
{
    public class BlinkerUnit : ObservableObject, IDisposable
    {
        public const double DefaultInterval = 500;

        private static readonly string[] _properties = new string[] { "Status", "ReverseStatus" };

        private Timer _timer;
        private bool _status;

        public bool ReverseStatus => !_status;

        public bool Status
        {
            get => _status;
            private set
            {
                if (_status != value)
                {
                    _status = value;
                    RaisePropertyChanged(_properties);
                }
            }
        }

        public BlinkerUnit()
            : this(DefaultInterval)
        { }

        public BlinkerUnit(double interval)
        {
            _timer = new Timer(interval)
            {
                AutoReset = true
            };
            _timer.Elapsed += Timer_Elapsed;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void Start()
        {
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                Disposable.Dispose(ref _timer);
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            _status = !_status;
        }
    }
}
