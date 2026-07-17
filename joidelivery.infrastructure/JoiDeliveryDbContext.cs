using Microsoft.EntityFrameworkCore;
using joidelivery.domain.DomainModels.Orders;
using joidelivery.domain.Models;
using joidelivery.domain.DomainModels.Outlets;
using joidelivery.infrastructure.EntityConfigurations;
using System;


namespace joidelivery.infrastructure
{
    public class JoiDeliveryDbContext : DbContext
    {
        public JoiDeliveryDbContext(DbContextOptions<JoiDeliveryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cart> Cart { get; set; } = null!;
        public DbSet<CartItem> CartItem { get; set; } = null!;
        public DbSet<GroceryProduct> GroceryProduct { get; set; } = null!;
        public DbSet<FoodProduct> FoodProduct { get; set; } = null!;
        public DbSet<GroceryStore> GroceryStore { get; set; } = null!;
        public DbSet<Restaurant> Restaurant { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CartConfiguration());
            modelBuilder.ApplyConfiguration(new CartItemConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new GroceryProductConfiguration());
            modelBuilder.ApplyConfiguration(new FoodProductConfiguration());
            modelBuilder.ApplyConfiguration(new GroceryStoreConfiguration());
            modelBuilder.ApplyConfiguration(new RestaurantConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
