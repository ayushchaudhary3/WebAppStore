using Microsoft.EntityFrameworkCore;
using WebAppStore.Models;

namespace WebAppStore.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample data (optional)
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Sample Keyboard", Description = "Mechanical keyboard", Price = 129.99m, StockQuantity = 25 },
                new Product { Id = 2, Name = "Wireless Mouse", Description = "Ergonomic mouse", Price = 49.50m, StockQuantity = 80 }
            );
        }
    }
}