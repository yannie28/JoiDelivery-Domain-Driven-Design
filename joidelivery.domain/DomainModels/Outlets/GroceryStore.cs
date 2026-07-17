using joidelivery.domain.Models;
using System;
using System.Collections.Generic;

namespace joidelivery.domain.DomainModels.Outlets
{
    public class GroceryStore : Outlet
    {
        public List<GroceryProduct> GroceryProducts { get; private set; } = new List<GroceryProduct>();
        // Parameterless constructor for EF Core
        protected GroceryStore() { }

        public GroceryStore(Guid id, string name, string description, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy) 
            : base(id, name, description, dateTimeCreated, dateTimeUpdated, createdBy)
        {
        }
    }
}