using MediatR;

namespace MediLogix.src.Shared.CQRS;


public interface ICommand : IRequest
{
}


public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
