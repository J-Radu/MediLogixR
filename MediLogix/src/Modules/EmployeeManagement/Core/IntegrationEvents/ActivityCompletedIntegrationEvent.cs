using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;

public record ActivityCompletedIntegrationEvent : IntegrationEvent
{
    public Guid ActivityId { get; init; }
    public Guid EmployeeId { get; init; }
    public string EventName { get; init; } = string.Empty;
    public bool IsSuccessful { get; init; }
    public DateTime CompletedAt { get; init; }

    public ActivityCompletedIntegrationEvent(
        Guid activityId,
        Guid employeeId,
        string eventName,
        bool isSuccessful,
        DateTime completedAt)
    {
        ActivityId = activityId;
        EmployeeId = employeeId;
        EventName = eventName;
        IsSuccessful = isSuccessful;
        CompletedAt = completedAt;
    }
}
