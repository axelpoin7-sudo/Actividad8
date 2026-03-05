using Microsoft.EntityFrameworkCore;
using GestionAlmacen.Models;

namespace GestionAlmacen.Data
{
    public class AlmacenContext : DbContext
    {
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Cambia 'AlmacenDB' por el nombre exacto que usaste en tu script SQL
            options.UseSqlServer(@"Server=.\SQLEXPRESS;Database=AlmacenDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}