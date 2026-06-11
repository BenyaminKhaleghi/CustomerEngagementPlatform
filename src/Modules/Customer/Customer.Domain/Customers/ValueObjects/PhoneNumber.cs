using BuildingBlocks.Domain.Abstractions;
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
        private PhoneNumber(string value) => Value = value;
        public static PhoneNumber Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException("PhoneNumber is required.");

            return new PhoneNumber(value.Trim());
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
