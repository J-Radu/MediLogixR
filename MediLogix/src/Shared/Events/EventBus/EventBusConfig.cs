namespace MediLogix.src.Shared.Events.EventBus;


public class EventBusConfig
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "medilogix_events";
    public string QueuePrefix { get; set; } = "medilogix";
    public int RetryCount { get; set; } = 3;
    public int PrefetchCount { get; set; } = 10;
}
