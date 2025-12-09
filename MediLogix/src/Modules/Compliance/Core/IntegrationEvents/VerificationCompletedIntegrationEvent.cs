using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.Compliance.Core.IntegrationEvents;

public record VerificationCompletedIntegrationEvent : IntegrationEvent
{
    public Guid VerificationId { get; init; }
    public Guid DeviceId { get; init; }
    public DateTime CompletedDate { get; init; }

    public VerificationCompletedIntegrationEvent(
        Guid verificationId,
        Guid deviceId,
        DateTime completedDate)
    {
        VerificationId = verificationId;
        DeviceId = deviceId;
        CompletedDate = completedDate;
    }
}
