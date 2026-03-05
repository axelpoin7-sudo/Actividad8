namespace GestionAlmacen.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string CodigoBarras { get; set; } = "";
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string UbicacionPasillo { get; set; } = "";
        public decimal Precio { get; set; }
    }
}