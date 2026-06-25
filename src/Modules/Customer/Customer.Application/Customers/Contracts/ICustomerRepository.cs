using Customer.Domain.Customers;

namespace Customer.Application.Customers.Contracts
{
    public interface ICustomerRepository
    {
        Task<Domain.Customers.Customer?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task<Domain.Customers.Customer?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken);

        Task AddAsync(
            Domain.Customers.Customer customer,
            CancellationToken cancellationToken);
    }
}
