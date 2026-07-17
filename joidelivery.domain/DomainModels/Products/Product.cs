using joidelivery.domain.DomainModels;
using joidelivery.domain.DomainModels.SeedWork;
using System;

namespace joidelivery.domain.Models
{
    public abstract class Product : BaseEntity
    {
        public Guid RefOutletId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public float MaxRecommendedPrice { get; private set; }

        // Parameterless constructor for EF Core
        protected Product() { }

        protected Product(Guid id, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy, 
                         string updatedBy, Guid refOutletId, string name, float maxRecommendedPrice)
            : base(id, dateTimeCreated, dateTimeUpdated, createdBy, updatedBy)
        {
            RefOutletId = refOutletId;
            Name = name ?? string.Empty;
            MaxRecommendedPrice = maxRecommendedPrice;
        }
    }
}
