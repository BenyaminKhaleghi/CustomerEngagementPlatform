using BuildingBlocks.Domain.Abstractions;
using Customer.Domain.Customers.Errors;
using Customer.Domain.Customers.Events;
using Customer.Domain.Customers.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers
{
    public class Customer : AggregateRoot<CustomerId>, IAuditableEntity, ISoftDeletable
    {
        private readonly List<CustomerTag> _tags = [];
        private Customer()
        {
        }
        public FullName Name { get; private set; }
        public Email Email { get; private  set; }
        public PhoneNumber PhoneNumber { get; private set; }
        public CustomerStatus Status { get; set; }

        public DateTime CreatedAtUtc { get; set ; }
        public DateTime? ModifiedAtUtc { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public IReadOnlyCollection<CustomerTag> Tags
    => _tags.AsReadOnly();
        public static Result<Customer> Create(
           string firstName,
           string lastName,
           string email,
           string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                return Result<Customer>.Failure(
                    CustomerErrors.EmptyFirstName);
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                return Result<Customer>.Failure(
                    CustomerErrors.EmptyLastName);
            }

            var nameResult = FullName.Create(firstName, lastName);

            if (nameResult.IsFailure)
            {
                return Result<Customer>.Failure(
                    nameResult.Error);
            }

            var emailResult = Email.Create(email);

            if (emailResult.IsFailure)
            {
                return Result<Customer>.Failure(
                    emailResult.Error);
            }

            var phoneResult =
                PhoneNumber.Create(phoneNumber);

            if (phoneResult.IsFailure)
            {
                return Result<Customer>.Failure(
                    phoneResult.Error);
            }

            var customer = new Customer
            {
                Id = CustomerId.New(),
                Name = nameResult.Value,
                Email = emailResult.Value,
                PhoneNumber = phoneResult.Value,
                Status = CustomerStatus.Active
            };

            customer.RaiseDomainEvent(new CustomerCreatedDomainEvent(customer.Id));

            return Result<Customer>.Success(customer);
        }
        public Result UpdateProfile(string firstName, string lastName)
        {
            var nameResult =
                FullName.Create(
                    firstName,
                    lastName);

            if (nameResult.IsFailure)
            {
                return Result.Failure(
                    nameResult.Error);
            }

            Name = nameResult.Value;

            ModifiedAtUtc = DateTime.UtcNow;

            return Result.Success();
        }
        public Result Suspend()
        {
            if (Status == CustomerStatus.Blocked)
            {
                return Result.Failure(
                    CustomerErrors.CustomerIsBlocked);
            }

            Status = CustomerStatus.Suspended;

            return Result.Success();
        }
        public void Delete()
        {
            IsDeleted = true;
            DeletedAtUtc = DateTime.UtcNow;
        }
        public void Block()
        {
            Status = CustomerStatus.Blocked;
        }
        public Result AddTag(string tagName)
        {
            if (_tags.Any(x =>
                x.Name.Equals(
                    tagName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Failure(
                    CustomerErrors.TagAlreadyExists);
            }

            _tags.Add(
                CustomerTag.Create(tagName));

            RaiseDomainEvent(new CustomerTaggedDomainEvent(this.Id, tagName));

            return Result.Success();
        }
    }
}
