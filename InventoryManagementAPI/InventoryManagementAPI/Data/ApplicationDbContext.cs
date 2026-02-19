using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; } = null!;
        public DbSet<SalesDetail> SalesDetails { get; set; } = null!;
        public DbSet<RestockHistory> RestockHistories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryID);
                entity.HasIndex(e => e.CategoryName).IsUnique();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.SupplierID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductID);
                entity.HasIndex(e => e.ProductCode).IsUnique();
                entity.HasIndex(e => e.CategoryID);
                entity.HasIndex(e => e.SupplierID);

                entity.Property(e => e.CostPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SellingPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TaxRate).HasColumnType("decimal(5,2)");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.LastModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.Category)
                      .WithMany(p => p.Products)
                      .HasForeignKey(d => d.CategoryID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Supplier)
                      .WithMany(p => p.Products)
                      .HasForeignKey(d => d.SupplierID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(e => e.SaleID);
                entity.HasIndex(e => e.SaleDate);
                entity.HasIndex(e => e.UserID);

                entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.DiscountPercentage).HasColumnType("decimal(5,2)").HasDefaultValue(0);
                entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalProfit).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SaleDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(d => d.User)
                      .WithMany(p => p.Sales)
                      .HasForeignKey(d => d.UserID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SalesDetail>(entity =>
            {
                entity.HasKey(e => e.SaleDetailID);
                entity.HasIndex(e => e.SaleID);
                entity.HasIndex(e => e.ProductID);

                entity.Property(e => e.CostPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SellingPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TaxRate).HasColumnType("decimal(5,2)");
                entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.DiscountPercentage).HasColumnType("decimal(5,2)").HasDefaultValue(0);
                entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DiscountTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.LineTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.LineProfit).HasColumnType("decimal(18,2)");
                entity.Property(e => e.MarginPercentage).HasColumnType("decimal(5,2)");

                entity.HasOne(d => d.Sale)
                      .WithMany(p => p.SalesDetails)
                      .HasForeignKey(d => d.SaleID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Product)
                      .WithMany(p => p.SalesDetails)
                      .HasForeignKey(d => d.ProductID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RestockHistory>(entity =>
            {
                entity.HasKey(e => e.RestockID);
                entity.HasIndex(e => e.ProductID);
                entity.HasIndex(e => e.RestockDate);

                entity.Property(e => e.CostPriceAtRestock).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)");
                entity.Property(e => e.RestockDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(d => d.Product)
                      .WithMany(p => p.RestockHistories)
                      .HasForeignKey(d => d.ProductID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Supplier)
                      .WithMany(p => p.RestockHistories)
                      .HasForeignKey(d => d.SupplierID)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        public override int SaveChanges()
        {
            var modifiedProducts = ChangeTracker.Entries<Product>();
            foreach (var entry in modifiedProducts)
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedDate = DateTime.Now;
                }
            }

            return base.SaveChanges();
        }
    }
}
