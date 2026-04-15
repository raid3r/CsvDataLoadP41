using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CsvDataLoadP41.Models;

public class AutoPartsContext: DbContext
{
    public AutoPartsContext()
    {
    }
    public AutoPartsContext(DbContextOptions<AutoPartsContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<ProductData> ProductDatas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Fluent API налаштування 

        // Налаштування відносин Product -> Brand
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Brand)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Налаштування відносин Product -> ProductData (один-до-одного)
        modelBuilder.Entity<Product>()
            .HasOne(p => p.ProductData)
            .WithOne(pd => pd.Product)
            .HasForeignKey<ProductData>(pd => pd.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Унікальний індекс для SKU
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Sku)
            .IsUnique();

        // Індекс для Brand Name
        modelBuilder.Entity<Brand>()
            .HasIndex(b => b.Name)
            .IsUnique();

        // Налаштування decimal полів для Product
        modelBuilder.Entity<Product>()
            .Property(p => p.Msrp)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.Weight)
            .HasPrecision(18, 3);

        modelBuilder.Entity<Product>()
            .Property(p => p.Depth)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.Height)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.Width)
            .HasPrecision(18, 2);

        // Налаштування decimal полів для ProductData
        modelBuilder.Entity<ProductData>()
            .Property(pd => pd.DealerPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductData>()
            .Property(pd => pd.RmatvPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductData>()
            .Property(pd => pd.DropshipFee)
            .HasPrecision(18, 2);
    }
}
