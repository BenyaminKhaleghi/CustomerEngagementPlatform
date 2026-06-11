using BuildingBlocks.Domain.Abstractions;
using Customer.Domain.Customers.Events;
using Customer.Domain.Customers.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers
{
    public class Customer : AggregateRoot<Guid>, IAuditableEntity, ISoftDeletable
    {
        public FullName Name { get; set; }
        public Email Email { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public CustomerStatus Status { get; set; }

        public DateTime CreatedAtUtc { get; set ; }
        public DateTime? ModifiedAtUtc { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public static Customer Create(
       FullName name,
       Email email,
       PhoneNumber phoneNumber)
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                PhoneNumber = phoneNumber,
                Status = CustomerStatus.Active
            };

            customer.RaiseDomainEvent(
                new CustomerCreatedDomainEvent(
                    customer.Id));

            return customer;
        }
        public void Suspend()
        {
            if (Status == CustomerStatus.Blocked)
                throw new InvalidOperationException();

            Status = CustomerStatus.Suspended;
        }
        public void Block()
        {
            Status = CustomerStatus.Blocked;
        }
    }
}
