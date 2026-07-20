using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using testtechnique.Models;

namespace testtechnique.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
        public DbSet<Livraison> Livraisons { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<OrderTax> OrderTaxes { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<OrderDiscount> OrderDiscounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Product>()
                .Property(p => p.PrixUnitaireHT)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalHT)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalTTC)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderLine>()
                .Property(ol => ol.PrixUnitaire)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderLine>()
                .Property(ol => ol.TotalLigne)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Tax>()
                .ToTable("Taxes", schema: "dbo")
                .Property(t => t.Valeur)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Discount>()
    .Property(d => d.Valeur)
    .HasColumnType("decimal(18,2)");
        }

    }
}