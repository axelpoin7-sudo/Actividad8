using GestionAlmacen.Data;
using GestionAlmacen.Models;
using System.Collections.Generic;
using System.Linq;
using System;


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


        public List<Movimiento> ListarMovimientos()
        {
            using (var db = new AlmacenContext()) return db.Movimientos.ToList();
        }
        public void EliminarProducto(int id, string usuario)
        {
            using (var db = new AlmacenContext())
            {
                // 1. Buscar el producto
                var producto = db.Productos.Find(id);
                if (producto == null) throw new Exception("El producto no existe.");

                // 2. Registrar quién lo borró en la tabla de Movimientos antes de que desaparezca
                var rastro = new Movimiento
                {
                    ProductoId = id,
                    Cantidad = producto.StockActual,
                    Tipo = "ELIMINADO",
                    Fecha = DateTime.Now,
                    Usuario = usuario
                };
                db.Movimientos.Add(rastro);
                db.SaveChanges(); 

                // 3. Borrar todos los movimientos previos para evitar error de Llave Foránea
                var movimientosPrevios = db.Movimientos.Where(m => m.ProductoId == id && m.Tipo != "ELIMINADO");
                db.Movimientos.RemoveRange(movimientosPrevios);


                db.Productos.Remove(producto);
                db.SaveChanges();
            }
        }
        public void RegistrarProducto(string nombre, int stockInicial, int stockMinimo, decimal precio)
        {
            using (var db = new AlmacenContext())
            {
                var nuevoProducto = new Producto
                {
                    Nombre = nombre,
                    StockActual = stockInicial,
                    StockMinimo = stockMinimo,
                    Precio = precio

                };

                db.Productos.Add(nuevoProducto);
                db.SaveChanges(); 
            }
        }
        public void RegistrarMovimiento(int productoId, int cantidad, string tipo, string usuario)
        {
            using (var db = new AlmacenContext())
            {

                var producto = db.Productos.Find(productoId);

                if (producto == null) 
                {
                throw new Exception("El producto con ID " + productoId + " no existe.");
                }

                var movimiento = new Movimiento
                {
                    ProductoId = productoId,
                    Cantidad = cantidad,
                    Tipo = tipo,
                    Fecha = DateTime.Now,
                    Usuario = usuario
                };

                if (tipo == "Entrada")
                    producto.StockActual += cantidad;
                else if (tipo == "Salida")
                    producto.StockActual -= cantidad;

                db.Movimientos.Add(movimiento);
        
                db.SaveChanges(); 
            }
        }

    }
}