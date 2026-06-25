using BuildingBlocks.Domain.Abstractions;
using Customer.Domain.Customers.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers.ValueObjects
{
    public sealed class PhoneNumber : ValueObject
    {
        public string Value { get; }

        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static Result<PhoneNumber> Create(
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result<PhoneNumber>.Failure(
                    CustomerErrors.InvalidPhoneNumber);
            }

            return Result<PhoneNumber>.Success(
                new PhoneNumber(value.Trim()));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
