using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using joidelivery.domain.Models;
using joidelivery.domain.DomainModels.Orders;
using joidelivery.domain.DomainModels.Customers;
using joidelivery.domain.DomainModels.Outlets;

namespace joidelivery.infrastructure.Seed
{
    public class DatabaseSeeder : IDatabaseSeeder
    {
        private readonly JoiDeliveryDbContext _db;

        public DatabaseSeeder(JoiDeliveryDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task SeedAsync()
        {
            // apply pending migrations first
            await _db.Database.MigrateAsync().ConfigureAwait(false);

            var now = DateTimeOffset.UtcNow;

            // Users
            if (!await _db.Set<User>().AnyAsync().ConfigureAwait(false))
            {
                var users = new List<User>
                {
                    new User(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "seed", "John", "Doe", "john.doe@example.com", "+123456789", "seed", now, now),
                    new User(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "seed", "John", "Doe", "john.doe@example.com", "+123456789", "seed", now, now)
                };

                await _db.Set<User>().AddRangeAsync(users).ConfigureAwait(false);
            }

            // Stores (GroceryStore and Restaurant)
            if (!await _db.GroceryStore.AnyAsync().ConfigureAwait(false) && !await _db.Restaurant.AnyAsync().ConfigureAwait(false))
            {
                var store1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
                var store2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");

                var store1 = new GroceryStore(store1Id, "Fresh Picks", "Local grocery store", now, now, "seed");
                var store2 = new Restaurant(store2Id, "Good Eats", "Local restaurant", now, now, "seed");

                await _db.GroceryStore.AddAsync(store1).ConfigureAwait(false);
                await _db.Restaurant.AddAsync((Restaurant)store2).ConfigureAwait(false);
            }

            // Products
            if (!await _db.GroceryProduct.AnyAsync().ConfigureAwait(false))
            {
                var g1 = new GroceryProduct(
                    Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    now, now, "seed", "seed",
                    Guid.Parse("11111111-1111-1111-1111-111111111111"), "Wheat Bread", 4.0f, 3.5f,
                    0.5f, 7, 5, 0.0f);

                var g2 = new GroceryProduct(
                    Guid.Parse("33333333-3333-3333-3333-333333333334"),
                    now, now, "seed", "seed",
                    Guid.Parse("11111111-1111-1111-1111-111111111111"), "Spinach", 2.5f, 2.0f,
                    0.2f, 3, 10, 0.0f);

                await _db.GroceryProduct.AddRangeAsync(g1, g2).ConfigureAwait(false);
            }

            if (!await _db.FoodProduct.AnyAsync().ConfigureAwait(false))
            {
                var f1 = new FoodProduct(
                    Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    now, now, "seed", "seed",
                    Guid.Parse("22222222-2222-2222-2222-222222222222"), "Cheese Pizza", 8.5f, 6.5f);

                await _db.FoodProduct.AddAsync(f1).ConfigureAwait(false);
            }

            // Carts and CartItems
            if (!await _db.Cart.AnyAsync().ConfigureAwait(false))
            {
                // ensure we have a user id and product ids to reference
                var cartId = Guid.Parse("55555555-5555-5555-5555-555555555555");
                var userId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

                var cart = new Cart(cartId, userId, Guid.Parse("11111111-1111-1111-1111-111111111111"), "seed", now, now);
                await _db.Cart.AddAsync(cart).ConfigureAwait(false);
            }

            await _db.SaveChangesAsync().ConfigureAwait(false);
        }
    }
}
