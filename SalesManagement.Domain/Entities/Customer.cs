using SalesManagement.Domain.Exceptions;

namespace SalesManagement.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; }
        public string Name { get; }
        public string Email { get; }
        public string? PhoneNumber { get; }

        public Customer(string name, string email, string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Customer name is required");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Customer email is required");

            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }

}