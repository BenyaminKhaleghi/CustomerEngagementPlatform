using BuildingBlocks.Domain.Abstractions;
using System.Text.RegularExpressions;

namespace Customer.Domain.Customers.ValueObjects
{
    public sealed class Email : ValueObject
    {
        public string Value { get; }
        private Email(string value)
        {
            Value = value;
        }
        public static Email Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email is required.");

            value = value.Trim().ToLowerInvariant();

            if (Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Invalid Email");

            return new Email(value);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
