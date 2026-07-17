using joidelivery.domain.Models;
using System;
using System.Collections.Generic;

namespace joidelivery.domain.DomainModels.Outlets
{
    public class Restaurant : Outlet
    {
        public List<FoodProduct> FoodProducts { get; private set; } = new List<FoodProduct>();
        // Parameterless constructor for EF Core
        protected Restaurant() { }

        public Restaurant(Guid id, string name, string description, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy) 
            : base(id, name, description, dateTimeCreated, dateTimeUpdated, createdBy)
        {
        }
    }
}