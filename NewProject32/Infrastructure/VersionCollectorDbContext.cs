using Microsoft.EntityFrameworkCore;
using NewProject32.Models;

namespace NewProject32.Infrastraction
{
    public class VersionCollectorDbContext : DbContext
    {
        public VersionCollectorDbContext(DbContextOptions<VersionCollectorDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVersion> ProductVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(255);
                entity.HasIndex(p => p.Name).IsUnique(); 
            });

            modelBuilder.Entity<ProductVersion>(entity =>
            {
                entity.HasKey(pv => pv.Id);
                entity.Property(pv => pv.Version).IsRequired().HasMaxLength(50);
                // Настройка связи
                entity.HasOne(pv => pv.Product)
                      .WithMany(p => p.Versions)
                      .HasForeignKey(pv => pv.ProductId)
                      .OnDelete(DeleteBehavior.Cascade); 
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
