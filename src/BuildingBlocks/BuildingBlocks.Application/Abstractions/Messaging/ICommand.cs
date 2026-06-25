using BuildingBlocks.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Application.Abstractions.Messaging
{
    public interface ICommand : IRequest<Result>
    {}
    public interface ICommand<TResponse> : IRequest<Result<TResponse>>
    {}
}
