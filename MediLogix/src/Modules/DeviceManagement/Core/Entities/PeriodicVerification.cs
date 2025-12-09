using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class PeriodicVerification : EntityBase, IPrototype<PeriodicVerification>
{
    public bool IsSubject { get; set; }
    public short VerificationPeriodicityMonths { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public DateOnly LastVerificationDate { get; set; }
    public DateOnly IssueDate { get; set; }
    public Device? Device { get; set; }

    public PeriodicVerification Clone()
    {
        return new PeriodicVerification
        {
            Id = Guid.NewGuid(),
            IsSubject = IsSubject,
            VerificationPeriodicityMonths = VerificationPeriodicityMonths,
            CertificateNumber = string.Empty,
            LastVerificationDate = default,
            IssueDate = default,
            Device = null
        };
    }
}
