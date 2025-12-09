namespace MediLogix.src.Modules.Compliance.Core.Commands;

public sealed class CompleteVerificationCommand : IRequest<bool>
{
    public Guid VerificationId { get; set; }
    public Guid PerformedByUserId { get; set; }
    public string? Notes { get; set; }
}
