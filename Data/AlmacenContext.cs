using Microsoft.EntityFrameworkCore;
using GestionAlmacen.Models;

namespace GestionAlmacen.Data
{
    // Al heredar de DbContext se soluciona el error CS1674 del 'using' en el Controller
    public class AlmacenContext : DbContext 
    {
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        optionsBuilder.UseSqlServer(@"Server=PCA-19;Database=AlmacenDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
    }
}