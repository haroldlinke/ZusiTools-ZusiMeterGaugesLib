using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZusiMeterGaugesLib
{
    // 2.6 - 14.08.2018
    // Baugruppe Türen (Text) Anzeige für voreingestelltes Türsystem
    // automatisches Ausblenden des Türsystemschalters

    // 2.7 - 17.08.2018
    // Zeigeraussehen einstellbar (einfach, VDO, DEUTA)
    // Türsystem-Voreinstellung wieder ausgebaut
    // Zeigerfarbe einstellbar
    // Aussehen Melder verändert (flaches Design)
    // Zugbeeinflussung A umschaltbar "U/M/O" <-> "55/70/85"

    // 2.8 - 25.08.2018
    // Bugfix: RailRunner bei Programmstart nicht hörbar

    // 2.8.0.1 - 10.09.2018
    // MessageBox "Beschädigte Layout-Datei" um Error-Icon ergänzt

    // 2.8.2 - 16.10.2018
    // Bibliotheken erneuert

    // 2.8.2 - 16.10.2018
    // Knob: LabelBrush hinzugefügt

    // 2.8.2.1 - 16.10.2018
    // winapicp entfernt, ersetzt durch Microsoft.WinAPICodePack

    // 2.8.2.2 - 16.10.2018
    // Bibliotheken erneuert

    // 2.8.2.3 - 17.10.2018
    // Bibliotheken erneuert

    // 2.8.2.4 - 02.11.2018
    // Bibliotheken erneuert

    // 2.8.3 - 05.05.2019
    // Bibliotheken erneuert

    // 2.8.4 - 06.05.2019
    // Bibliotheken erneuert

    // 2.9 - 09.05.2019
    // Bugfix: Varianten- und Lok/Steuerwagenknopf unbedienbar

    // 2.9.0.1 - 25.05.2019
    // Bibliotheken erneuert

    // 2.10 - 28.06.2019
    // Bibliotheken erneuert
    // Knob berechnet Abmessungen der Label

    // 2.11 - 25.08.2019
    // ZusiKlassenLib erneuert
    // SovomaLib erneuert

    // 2.12 - 01.09.2019
    // VS2019
    // .Net-Zielversion 4.7.2
    // obsolete FormattedText angepasst (PixelsPerDip)

    // 2.12.1 - 09.09.2019
    // FahrpultLib erneuert
    // SovomaLib erneuert

    // 2.12.2 - 15.09.2019
    // FahrpultLib erneuert, TrainInfluence in AutomaticTrainControl umbenannt
    // Sovoma.ControlsKit erneuert
    // SovomaLib erneuert

    // 2.12.3 - 03.10.2019
    // Signatur/Timestamp

    // 2.12.4 - 08.10.2019
    // Copyright im Tacho angepasst
    // Bibliotheken erneuert
    // Bugfix: Text-Melder jetzt 1 Spalte breit
    //  --> Layoutversion 1.2

    // 3.0 - ab 14.10.2019 - 16.10.2019
    // Bibliotheken erneuert

    // 3.0.1 - 17.10.2019
    // Fehler in ComponentNotbremssystemText beseitigt (kein Converter mehr benötigt für Mode)

    // 3.0.2 - 17.10.2019
    // FahrpultLib erneuert

    // 3.0.3 - 18.10.2019
    // FahrpultLib erneuert
    // Farbe Wegbalken LZB angepasst

    // 3.0.4 - 18.10.2019
    // FahrpultLib erneuert

    // 3.0.5 - 20.10.2019
    // FahrpultLib erneuert

    // 3.1 - 08.11.2019
    // Ereignis RegisterGauge in Klasse GaugeEventsManager
    // Bugfix in FahrpultLib

    // 3.1.1 - 01.01.2021
    // Bibliotheken erneuert

    // 3.1.2 - 03.01.2021
    // Bibliotheken erneuert

    // 3.1.3 - 10.01.2021
    // Bibliotheken erneuert

    // 3.1.4 - 12.01.2021
    // Bibliotheken erneuert

    // 3.1.5 - 12.01.2021
    // Bibliotheken erneuert

    // 3.2 - 13.01.2021
    // Knob überarbeitet, einzelne Collections zu Notches<Notch> zusammengefasst

    // 3.2.1 - 01.02.2021
    // Bibliotheken erneuert

    // 3.3 - 07.02.2021
    // Bibliotheken erneuert 
    // neue Bibliotheken hinzugekommen

    // 4.0 - 19.02.2021
    // Version 4

    // 4.0.1 - 01.03.2021
    // Bibliotheken erneuert

    // 4.1 - 08.03.2021
    // Bibliotheken erneuert

    // 4.2 - 02.04.2021
    // ComponentTueren ist jetzt interaktiv

    // 4.3 - 04.04.2021
    // ComponentTueren mit Freigabewarnung

    // 4.4 - 15.04.2021
    // ComponentTueren, Freigabewarnung verbessert (verschiedene Auslöse-Geschwindigkeiten je nach Türsystem)
    // neuer Melder: Sifa
    // Bibliotheken erneuert

    // 4.5 - 15.04.2021
    // Bugfix ComponentTueren: die Text-Styles enthalten die "mandatory parts" nichts, was zur Exception geführt hat

    // 4.5.1 - 16.04.2021
    // Bibliotheken erneuert

    // 4.6 - 17.04.2021
    // Manometer: Bremszylinder-Druck in 2 Versionen (Passepartout/Vollinstrument)
    // Manometer: oberes Limit von 10 auf 12 bar erhöht

    // 4.6.1 - 25.04.2021
    // Bibliotheken erneuert

    // 4.7 - 01.05.2021
    // Gauge: teilweise Implementierung "ResetValue"
    // DigitalNextStop: visuelle und akustische Rückmeldung bei Unterschreiten der Annäherungsschwelle (1500 m)
    // neue Gauges für Fahrpult/-zeug intern

    // 4.8 - 02.05.2021
    // neues Gauge: Sifa-Melder mit Ton

    // 4.9 - 02.05.2021
    // Bugix: Zurücksetzen einer gebundenen Property führt zum Verlust der Bindung

    // 4.10 - 04.05.2021
    // Bugix: DigitalNextStop: Klick auf Ggl-Button führte zum Absturz
    // neues Instrument: Weiche (Alpha-Stadium, noch nicht öffentlich)

    // 4.11 - 07.05.2021
    // Railrunner: Zuglänge wird dauerhaft angezeigt, bei Aktivierung zählt Zuglänge runter

    // 4.12 - 25.05.2021
    // Gyrometer: Maximum für Diesel auf 2600 erhöht

    // 4.12.1 - 12.06.2021
    // Bibliotheken erneuert

    // 4.12.2 - 16.08.2021
    // Bibliotheken erneuert

    // 4.12.3 - 23.09.2021
    // Bibliotheken erneuert

    // 4.12.4 - 16.10.2021
    // Bibliotheken erneuert

    // 5.0.0 - 11.02.2022
    // Umstellung auf .NET5 mit .NET472
    // Bibliotheken erneuert
}
