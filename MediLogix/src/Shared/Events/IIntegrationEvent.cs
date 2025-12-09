namespace MediLogix.src.Shared.Events;


public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime CreatedAt { get; }
    string EventType { get; }
}
