using Microsoft.EntityFrameworkCore;
using SimpleMarketplace.Core.Entities;

namespace SimpleMarketplace.Infrastructure
{
    public class MarketplaceDbContext : DbContext
    {
        public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options) : base(options) { }

        public DbSet<Item> Items => Set<Item>();
        public DbSet<Interest> Interests => Set<Interest>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Item>(b =>
            {
                b.HasKey(i => i.Id);
                b.Property(i => i.Title).IsRequired().HasMaxLength(200);
            });

            builder.Entity<Interest>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne(x => x.Item).WithMany(i => i.Interests).HasForeignKey(x => x.ItemId);
            });
        }
    }
}
