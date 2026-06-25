using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Abstractions;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Persistence.Interceptors
{
    public sealed class PublishDomainEventsInterceptor
    : SaveChangesInterceptor
    {
        private readonly IDomainEventDispatcher _dispatcher;

        public PublishDomainEventsInterceptor(
            IDomainEventDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;

            if (context is null)
            {
                return await base.SavingChangesAsync(
                    eventData,
                    result,
                    cancellationToken);
            }

            var aggregates = context
                .ChangeTracker
                .Entries<AggregateRoot<Guid>>()
                .Where(x => x.Entity.DomainEvents.Any())
                .Select(x => x.Entity)
                .ToList();

            var domainEvents = aggregates
                .SelectMany(x => x.DomainEvents)
                .ToList();

            foreach (var aggregate in aggregates)
            {
                aggregate.ClearDomainEvents();
            }

            await _dispatcher.DispatchAsync(
                domainEvents,
                cancellationToken);

            return await base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);
        }
    }
}
