using BuildingBlocks.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers
{
    public class CustomerTag : Entity<Guid>
    {
        private CustomerTag()
        {
        }
        public string Name { get; private set; } = default!;
        public static CustomerTag Create(string name)
        {
            return new CustomerTag 
            {
                Id = Guid.NewGuid(),
                Name = name.Trim()
            };
        }
    }
}
