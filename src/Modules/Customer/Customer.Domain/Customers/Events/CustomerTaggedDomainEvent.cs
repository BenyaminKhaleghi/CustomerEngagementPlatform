using BuildingBlocks.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers.Events
{
    public sealed record CustomerTaggedDomainEvent(
        CustomerId CustomerId,
        string Tag)
        : DomainEvent;
}
