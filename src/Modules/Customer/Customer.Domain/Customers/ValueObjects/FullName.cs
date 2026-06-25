using BuildingBlocks.Domain.Abstractions;
using Customer.Domain.Customers.Errors;

namespace Customer.Domain.Customers.ValueObjects
{
    public sealed class FullName : ValueObject
    {
        public string FirstName { get; }
        public string LastName { get; }
        private FullName(string firstName, string lastName) 
        {
            FirstName = firstName;
            LastName = lastName;
        }
        public static Result<FullName> Create(string firstName, string lastName)
        {
            if (firstName == null) 
                return Result<FullName>.Failure(CustomerErrors.EmptyFirstName);
            if (lastName == null) 
                return Result<FullName>.Failure(CustomerErrors.EmptyLastName);

            return Result<FullName>.Success(new FullName(firstName.Trim(), lastName.Trim()));
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }
    }
}
