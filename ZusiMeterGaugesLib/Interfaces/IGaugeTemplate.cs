using System.Xml;

namespace ZusiMeterGaugesLib.Interfaces
{
    public interface IGaugeTemplate
    {
        int Column { get; }
        string DisplayName { get; }
        int Row { get; }
        int SizeX { get; }
        int SizeY { get; }

        void ApplyTemplate(object obj);
        object GetGauge();
        void Save(XmlWriter writer, IGaugeControl gc, int column, int row);
    }
}
