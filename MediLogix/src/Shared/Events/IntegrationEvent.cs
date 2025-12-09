namespace MediLogix.src.Shared.Events;


public abstract record IntegrationEvent : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public string EventType { get; init; }

    protected IntegrationEvent()
    {
        EventType = GetType().Name;
    }
}
