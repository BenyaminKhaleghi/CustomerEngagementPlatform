using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain.Abstractions;
using Customer.Application.Customers.Contracts;
using Customer.Domain.Customers.Errors;
using Customer.Domain.Customers.ValueObjects;

namespace Customer.Application.Customers.Commands
{
    public sealed class CreateCustomerCommandHandler
        : ICommandHandler<CreateCustomerCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork = null)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var existingCustomer =
                await _customerRepository.GetByEmailAsync(
                    request.Email,
                    cancellationToken);

            if (existingCustomer is not null)
            {
                return Result<Guid>.Failure(
                    CustomerErrors.EmailAlreadyExists);
            }

            var customerResult =
                Domain.Customers.Customer.Create(
                    request.FirstName,
                    request.LastName,
                    request.Email,
                    request.PhoneNumber);

            if (customerResult.IsFailure)
            {
                return Result<Guid>.Failure(
                    customerResult.Error);
            }

            await _customerRepository.AddAsync(
                customerResult.Value,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return customerResult.Value.Id.value;
        }
    }
}
