using JoiDelivery.Services;
using joidelivery.infrastructure;
using joidelivery.domain.Interfaces.Repositories;
using joidelivery.infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using JoiDelivery.Interfaces;
using JoiDelivery.Services.CartAppService;
using joidelivery.infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

// Configure EF Core DbContext
builder.Services.AddDbContext<JoiDeliveryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
                         ?? "Server=(localdb)\\mssqllocaldb;Database=JoiDeliveryDb;Trusted_Connection=True;MultipleActiveResultSets=true"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<CartService>();
builder.Services.AddSingleton<ProductService>();
// register application services and repositories
builder.Services.AddTransient<ICartRepository, CartRepository>();
builder.Services.AddTransient(typeof(IProductRepository<>), typeof(ProductRepository<>));
builder.Services.AddTransient<IGroceryCartService, GroceryCartService>();
builder.Services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetService<joidelivery.infrastructure.Seed.IDatabaseSeeder>();
    if (seeder != null)
    {
        await seeder.SeedAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    app.MapGet("/", context =>
    {
        context.Response.Redirect("/swagger");
        return Task.CompletedTask;
    });

    //// apply pending migrations at startup (use with caution in production)
    //using (var scope = app.Services.CreateScope())
    //{
    //    var db = scope.ServiceProvider.GetRequiredService<JoiDeliveryDbContext>();
    //    db.Database.Migrate(); // or await db.Database.MigrateAsync(); if you make the call async
    //}
}
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
