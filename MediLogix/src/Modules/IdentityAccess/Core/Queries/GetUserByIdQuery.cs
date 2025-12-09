using MediLogix.src.Modules.IdentityAccess.Core.DTOs;

namespace MediLogix.src.Modules.IdentityAccess.Core.Queries;

public sealed class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid UserId { get; set; }
}
