using System.Windows;

namespace ZusiMeterGaugesLib.Managers
{
    public static class GaugeEventsManager
    {
        public static readonly RoutedEvent RegisterGaugeEvent = EventManager.RegisterRoutedEvent(
            "RegisterGauge",
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(GaugeEventsManager));
        public static readonly RoutedEvent PreviewRegisterGaugeEvent = EventManager.RegisterRoutedEvent(
            "PreviewRegisterGauge",
            RoutingStrategy.Tunnel,
            typeof(RoutedEventHandler),
            typeof(GaugeEventsManager));
        public static readonly RoutedEvent UnregisterGaugeEvent = EventManager.RegisterRoutedEvent(
            "UnregisterGauge",
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(GaugeEventsManager));
        public static readonly RoutedEvent PreviewUnregisterGaugeEvent = EventManager.RegisterRoutedEvent(
            "PreviewUnregisterGauge",
            RoutingStrategy.Tunnel,
            typeof(RoutedEventHandler),
            typeof(GaugeEventsManager));
    }
}
