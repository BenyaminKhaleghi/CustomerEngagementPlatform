using BuildingBlocks.Domain.Abstractions;
using MediatR;

namespace BuildingBlocks.Application.Abstractions.Messaging
{
    public interface IQueryHandler<TQuery, TResponse>
        : IRequestHandler<TQuery, Result<TResponse>>
        where TQuery : IQuery<TResponse>
    {
    }
}
