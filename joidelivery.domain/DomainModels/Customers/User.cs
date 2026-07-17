using joidelivery.domain.DomainModels.Orders;
using System;

namespace joidelivery.domain.DomainModels.Customers
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public User(Guid Id, string username, string firstName, string lastName, string email, string phoneNumber, string createdBy, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated)
            : base(Id, dateTimeCreated, dateTimeUpdated, createdBy, createdBy)
        {
            Username = username;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}
