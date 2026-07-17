using System;
using System.Collections.Generic;
using System.Text;

namespace joidelivery.domain.DomainModels
{
    public abstract class BaseEntity
    {
        // Parameterless constructor for EF Core
        protected BaseEntity() { }

        public Guid Id { get; private set; }
        public DateTimeOffset DateTimeCreated { get; private set; }
        public DateTimeOffset DateTimeUpdated { get; private set; }
        public DateTimeOffset DateTimeProduced { get; private set; }
        public string CreatedBy { get; private set; }
        public string UpdatedBy { get; private set; }

        protected BaseEntity(Guid id, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy, string updatedBy)
        {
            Id = id;
            DateTimeCreated = dateTimeCreated;
            DateTimeUpdated = dateTimeUpdated;
            DateTimeProduced = dateTimeUpdated;
            CreatedBy = createdBy;
            UpdatedBy = updatedBy;
        }
    }
}
