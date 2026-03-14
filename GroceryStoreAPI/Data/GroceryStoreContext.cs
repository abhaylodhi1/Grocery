using Microsoft.EntityFrameworkCore;
using GroceryStoreAPI.Models;

namespace GroceryStoreAPI.Data
{
    public class GroceryStoreContext : DbContext
    {
        public GroceryStoreContext(DbContextOptions<GroceryStoreContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product
            modelBuilder.Entity<Product>()
                .HasKey(p => p.ProductId);

            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Product>()
                .Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            // Configure Order
            modelBuilder.Entity<Order>()
                .HasKey(o => o.OrderId);

            modelBuilder.Entity<Order>()
                .Property(o => o.CustomerName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(10, 2);

            // Configure OrderItem
            modelBuilder.Entity<OrderItem>()
                .HasKey(oi => oi.OrderItemId);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Subtotal)
                .HasPrecision(10, 2);

            // Configure relationships
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial data
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Apple", Category = "Fruits", Price = 0.50m, StockQuantity = 100 },
                new Product { ProductId = 2, Name = "Banana", Category = "Fruits", Price = 0.30m, StockQuantity = 150 },
                new Product { ProductId = 3, Name = "Carrot", Category = "Vegetables", Price = 0.25m, StockQuantity = 200 },
                new Product { ProductId = 4, Name = "Milk", Category = "Dairy", Price = 2.50m, StockQuantity = 80 },
                new Product { ProductId = 5, Name = "Bread", Category = "Bakery", Price = 1.50m, StockQuantity = 120 }
            );
        }
    }
}
