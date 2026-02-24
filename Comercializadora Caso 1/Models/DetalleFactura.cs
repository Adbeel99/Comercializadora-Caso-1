namespace Comercializadora_Caso_1.Models
{
    public class DetalleFactura
    {
        public int ProductoId { get; set; }
        public int FacturaId { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal => Cantidad * Precio;
    }
}
