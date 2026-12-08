// ITrackingHost.cs - Version: 8.0.3 (2026-12-08) - neu: Schnittstelle zur Anwendung fuer die Baugruppe Tracking
namespace ZusiMeterGaugesLib.Interfaces
{
    /// <summary>
    /// Wird von der Anwendung (ZusiMeter, ZusiStart) implementiert, die die Position des Zuges
    /// in einer Karte oder einem Streckenplan anzeigt. Die Baugruppe Tracking liefert nur die Daten.
    /// </summary>
    public interface ITrackingHost
    {
        /// <summary>false: keine Anzeige vorhanden, die Baugruppe verarbeitet dann keine Positionsdaten.</summary>
        bool IsTrackingAvailable { get; }

        /// <summary>Neue Zugposition in UTM-Koordinaten (km) mit UTM-Zone und Drehwinkel um die z-Achse.</summary>
        void UpdatePosition(double utmX, double utmY, int utmZone, double drehwinkelZ);

        /// <summary>Zusi meldet eine neue Zugdatei (Pfad relativ zum Zusi-Datenverzeichnis, wie von Zusi geliefert).</summary>
        void ZugdateiChanged(string zugDatei);

        /// <summary>Der Benutzer hat auf die Baugruppe geklickt.</summary>
        void OpenTrackingWindow();
    }

    /// <summary>Hier meldet die Anwendung ihre <see cref="ITrackingHost"/>-Implementierung an.</summary>
    public static class TrackingHost
    {
        public static ITrackingHost Current { get; set; }
    }
}
