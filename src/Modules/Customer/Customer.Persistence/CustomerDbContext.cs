using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Persistence
{
    public sealed class CustomerDbContext
        : DbContext
    {
        public DbSet<Domain.Customers.Customer> Customers => Set<Domain.Customers.Customer>();

        public CustomerDbContext(
            DbContextOptions<CustomerDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
