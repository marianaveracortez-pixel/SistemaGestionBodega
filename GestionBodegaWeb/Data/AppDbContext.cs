using GestionBodegaWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBodegaWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { 
        }

        public DbSet<Herramienta> Herramientas { get; set; }

        public DbSet<Proveedor> Proveedores { get; set; }

        public DbSet<Material> Materiales { get; set; }

        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Material>()
                .Property(m => m.Stock)
                .HasPrecision(10, 2);
        }
    }
}
