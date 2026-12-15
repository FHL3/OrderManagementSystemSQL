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
        public DbSet<Status> Statuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Proprty
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(15);

                entity.Property(c => c.Email).IsRequired().HasMaxLength(254);
            });
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price).IsRequired().HasPrecision(18, 2);

                entity.Property(p => p.StockQuantity).HasDefaultValue(0);

                entity.Property(P => P.IsAvailable).HasDefaultValue(true);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Product_Price",
                        "[Price] >= 0");
                    t.HasCheckConstraint(
                        "CK_Product_StockQuantity",
                        "[StockQuantity] >= 0");
                });
            });
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.TotalAmount).HasPrecision(18, 2).HasDefaultValue(0);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Order_TotalAmount",
                        "[TotalAmount] >= 0");
                });
            });
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.LineTotal).IsRequired().HasPrecision(18, 2).HasDefaultValue(0);

                entity.Property(oi => oi.UnitPrice).IsRequired().HasPrecision(18, 2).HasDefaultValue(0);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_OrderItem_UnitPrice",
                        "[UnitPrice] >= 0");

                    t.HasCheckConstraint(
                        "CK_OrderItem_LineTotal",
                        "[LineTotal] >= 0");
                });
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.Name).IsRequired().HasMaxLength(50);

                entity.HasIndex(s => s.Name).IsUnique();
            });
            //Relationship
            modelBuilder.Entity<Order>().HasOne(o => o.Status).WithMany().HasForeignKey(o => o.StatusId);

            
        }
    }
}
