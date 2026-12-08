using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Data
{
    public class OrderManagementContext : DbContext
    {
        public OrderManagementContext(DbContextOptions<OrderManagementContext> options) : base(options)
        { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 1,
                    CustomerId = 1
                },
                new Order
                {
                    Id = 2,
                    CustomerId = 2
                },
                new Order
                {
                    Id = 3,
                    CustomerId = 1
                });
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop"
                },
                new Product
                {
                    Id = 2,
                    Name = "Mouse"
                },
                new Product
                {
                    Id = 3,
                    Name = "Keyboard"
                });
            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    Id = 1,
                    Quantity = 1,
                    OrderId = 1,
                    ProductId = 1
                },
                new OrderItem
                {
                    Id = 2,
                    Quantity = 2,
                    OrderId = 1,
                    ProductId = 2
                },
                new OrderItem
                {
                    Id = 3,
                    Quantity = 1,
                    OrderId = 2,
                    ProductId = 3
                },
                new OrderItem
                {
                    Id = 4,
                    Quantity = 1,
                    OrderId = 2,
                    ProductId = 2
                },
                new OrderItem
                {
                    Id = 5,
                    Quantity = 1,
                    OrderId = 3,
                    ProductId = 1
                },
                new OrderItem
                {
                    Id = 6,
                    Quantity = 1,
                    OrderId = 3,
                    ProductId = 3
                });

            //Proprty
            modelBuilder.Entity<Customer>().Property(c => c.Name).IsRequired().HasMaxLength(50);

            //Relationship
            modelBuilder.Entity<Order>().HasOne(o => o.Customers).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Orders).WithMany(o => o.OrderItems).HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Products).WithMany(o => o.OrderItems).HasForeignKey(oi => oi.ProductId);
        }
    }
}
