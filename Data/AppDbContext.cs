using ComputerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PC> PCs { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<ComponentType> ComponentTypes { get; set; }
        public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
        public DbSet<PCComponent> PCComponents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PCComponent>()
                .HasKey(pc => new { pc.PCId, pc.ComponentCode });

            
            modelBuilder.Entity<PCComponent>()
                .HasOne(pc => pc.PC)
                .WithMany(p => p.PCComponents)
                .HasForeignKey(pc => pc.PCId);

            modelBuilder.Entity<PCComponent>()
                .HasOne(pc => pc.Component)
                .WithMany(c => c.PCComponents)
                .HasForeignKey(pc => pc.ComponentCode);


            
            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
            );

            modelBuilder.Entity<ComponentManufacturer>().HasData(
                new ComponentManufacturer { Id = 1, Abbreviation = "INT", FullName = "Intel", FoundationDate = new DateTime(1968, 7, 18) },
                new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
                new ComponentManufacturer { Id = 3, Abbreviation = "NVD", FullName = "Nvidia", FoundationDate = new DateTime(1993, 4, 5) }
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Code = "CPU-INT-01", Name = "Intel Core i9", Description = "High end CPU", ComponentManufacturersId = 1, ComponentTypesId = 1 },
                new Component { Code = "GPU-NVD-01", Name = "RTX 4090", Description = "High end GPU", ComponentManufacturersId = 3, ComponentTypesId = 2 },
                new Component { Code = "RAM-AMD-01", Name = "AMD Radeon Memory 32GB", Description = "Fast RAM", ComponentManufacturersId = 2, ComponentTypesId = 3 }
            );

            modelBuilder.Entity<PC>().HasData(
                new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
                new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
                new PC { Id = 3, Name = "Home Media Hub", Weight = 7.1f, Warranty = 24, CreatedAt = new DateTime(2026, 2, 10, 10, 0, 0), Stock = 3 }
            );

            modelBuilder.Entity<PCComponent>().HasData(
                new PCComponent { PCId = 1, ComponentCode = "CPU-INT-01", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "GPU-NVD-01", Amount = 1 },
                new PCComponent { PCId = 2, ComponentCode = "RAM-AMD-01", Amount = 2 }
            );
        }
    }
}