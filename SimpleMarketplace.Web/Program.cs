using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using SimpleMarketplace.Infrastructure;
using SimpleMarketplace.Core.Interfaces;
using SimpleMarketplace.Services;
using SimpleMarketplace.Core.Entities;

// Create builder
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register EF Core DbContext with InMemory provider
builder.Services.AddDbContext<MarketplaceDbContext>(options =>
    options.UseInMemoryDatabase("MarketplaceDb"));

// Register application services
builder.Services.AddScoped<IItemService, ItemService>();

// Optional: If you decide to use Identity later, uncomment and adjust:
// builder.Services.AddDefaultIdentity<IdentityUser>(options => { /* password options */ })
//     .AddEntityFrameworkStores<MarketplaceDbContext>();

var app = builder.Build();

// Seed some demo data into the InMemory database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MarketplaceDbContext>();

    // Ensure database created (for InMemory it's not strictly necessary but harmless)
    db.Database.EnsureCreated();

    if (!db.Items.Any())
    {
        db.Items.AddRange(
            new Item
            {
                Title = "Sample Phone",
                Description = "Good condition, 2 years old",
                Price = 150.00M,
                SellerId = "seller1",
                PostedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Item
            {
                Title = "Bicycle",
                Description = "Used, working brakes, new tires",
                Price = 80.00M,
                SellerId = "seller2",
                PostedAt = DateTime.UtcNow.AddDays(-7)
            }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route -> Items controller (so app opens on your marketplace)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Items}/{action=Index}/{id?}");

app.Run();
