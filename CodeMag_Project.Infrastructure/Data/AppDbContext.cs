using CodeMag_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeMag_Project.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<SerialNumberRegistry> SerialNumbers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.GTIN).IsUnique();

                // Ürün - Müşteri FK
                entity.HasOne(p => p.Customer)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<WorkOrder>(entity =>
            {
                entity.HasOne(w => w.Product)
                      .WithMany() // Bir ürünün birden fazla work order i olabilir
                      .HasForeignKey(w => w.ProductId);
            });

            modelBuilder.Entity<SerialNumberRegistry>(entity =>
            {
                // Aynı iş emrinde aynı seri numarası olamaz
                entity.HasIndex(e => new { e.WorkOrderId, e.SerialNumber }).IsUnique();

                entity.HasIndex(e => e.CaseSSCC);
                entity.HasIndex(e => e.PalletSSCC);
            });
        }
    }
}
