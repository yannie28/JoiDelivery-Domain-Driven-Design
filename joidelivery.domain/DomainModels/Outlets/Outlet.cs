using joidelivery.domain.DomainModels.SeedWork;
using System;

namespace joidelivery.domain.DomainModels.Outlets
{
    public abstract class Outlet : BaseEntity, IAggregateRoot
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Parameterless constructor for EF Core
        protected Outlet() { }

        protected Outlet(Guid id, string name, string description, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy) 
            : base(id, dateTimeCreated, dateTimeUpdated, createdBy, createdBy)
        {
            Name = name;
            Description = description;
        }
    }
}