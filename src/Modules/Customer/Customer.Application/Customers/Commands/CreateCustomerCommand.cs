using BuildingBlocks.Application.Abstractions.Messaging;

namespace Customer.Application.Customers.Commands
{
    public sealed record CreateCustomerCommand(
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber)
        : ICommand<Guid>;
}
