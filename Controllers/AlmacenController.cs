using GestionAlmacen.Data;
using GestionAlmacen.Models;
using System.Collections.Generic;
using System.Linq;


namespace GestionAlmacen.Controllers
{
    public class AlmacenController
    {
        public List<Producto> ListarProductos()
        {
            using (var db = new AlmacenContext())
            {
                return db.Productos.ToList();
            }
        }

        public List<Producto> ListarAlertas()
        {
            using (var db = new AlmacenContext()) 
                return db.Productos.Where(p => p.StockActual <= p.StockMinimo).ToList();
        }

        // Ver auditoría (HU-07)
        public List<Movimiento> ListarMovimientos()
        {
            using (var db = new AlmacenContext()) return db.Movimientos.ToList();
        }
    }
}