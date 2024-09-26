using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ZusiFahrpultLib;

namespace ZusiMeterGaugesLib.Interfaces
{
    public interface IGauge
    {
        ZFtdID FtdID { get; set; }

        void DidLoad();
        IEnumerable<ZFtdID> GetAdditionalIDs();
        IEnumerable<ZProgID> GetProgIDs();
        void ResetValue();
        bool SetFtdData(FtdDataReceivedEventArgs e);
        void SetProgData(ProgDataReceivedEventArgs e);
    }
}
