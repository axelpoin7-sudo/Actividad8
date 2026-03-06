using Microsoft.EntityFrameworkCore;
using GestionAlmacen.Models;

namespace GestionAlmacen.Data
{
    public class AlmacenContext : DbContext 
{

    private readonly string _connectionString = @"Server=PCA-19;Database=AlmacenDB;Integrated Security=True;TrustServerCertificate=True;";

    public DbSet<Producto> Productos { get; set; }
    public DbSet<Movimiento> Movimientos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }
}
    
}