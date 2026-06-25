using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers
{
    public sealed record CustomerId(Guid value)
    {
        public static CustomerId New() => new(Guid.NewGuid());
    }
}
