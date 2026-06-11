using BuildingBlocks.Domain.Abstractions;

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
        public static FullName Create(string firstName, string lastName)
        {
            if (firstName == null) throw new ArgumentNullException("First name is required.");
            if (lastName == null) throw new ArgumentNullException("Last name is required.");
            return new FullName(firstName.Trim(), lastName.Trim());
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }
    }
}
