using System;

namespace GestionAlmacen.Models
{
    public class Movimiento
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        public string Tipo { get; set; } = ""; // ENTRADA o SALIDA
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Usuario { get; set; } = "";
        //usuario
       
    }
}