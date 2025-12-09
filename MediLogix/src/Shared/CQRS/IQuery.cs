using MediatR;

namespace MediLogix.src.Shared.CQRS;


public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
