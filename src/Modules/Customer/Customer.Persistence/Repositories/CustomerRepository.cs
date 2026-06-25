using Customer.Application.Customers.Contracts;
using Customer.Domain.Customers.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Persistence.Repositories
{
    public sealed class CustomerRepository
        : ICustomerRepository
    {
        private readonly CustomerDbContext _context;

        public CustomerRepository(
            CustomerDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Domain.Customers.Customer customer,
            CancellationToken cancellationToken)
        {
            await _context.Customers.AddAsync(
                customer,
                cancellationToken);
        }

        public Task<Domain.Customers.Customer?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken)
        {
            return _context.Customers
                .FirstOrDefaultAsync(
                    x => x.Email.Value == email,
                    cancellationToken);
        }

        public async Task<Domain.Customers.Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Customers.FindAsync(id);
        }
    }
}
