using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.Compliance.Core.IntegrationEvents;


public record VerificationScheduledIntegrationEvent : IntegrationEvent
{
    public Guid VerificationId { get; init; }
    public Guid DeviceId { get; init; }
    public DateTime ScheduledDate { get; init; }

    public VerificationScheduledIntegrationEvent(
        Guid verificationId,
        Guid deviceId,
        DateTime scheduledDate)
    {
        VerificationId = verificationId;
        DeviceId = deviceId;
        ScheduledDate = scheduledDate;
    }
}
