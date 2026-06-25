using BuildingBlocks.Domain.Abstractions;
using Customer.Domain.Customers.Errors;
using System.Text.RegularExpressions;

namespace Customer.Domain.Customers.ValueObjects
{
    public sealed class Email : ValueObject
    {
        private static readonly Regex EmailRegex =
            new(
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.Compiled);

        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        public static Result<Email> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result<Email>.Failure(
                    CustomerErrors.InvalidEmail);
            }

            value = value.Trim().ToLowerInvariant();

            if (!EmailRegex.IsMatch(value))
            {
                return Result<Email>.Failure(
                    CustomerErrors.InvalidEmail);
            }

            return Result<Email>.Success(
                new Email(value));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
