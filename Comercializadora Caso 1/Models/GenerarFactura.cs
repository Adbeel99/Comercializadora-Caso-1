using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace Comercializadora_Caso_1.Models
{
    public class GenerarFacturaViewModel
    {
        public string NombreCliente { get; set; }
        public List<DetalleFacturaInput> Detalles { get; set; } = new List<DetalleFacturaInput>();
        public List<SelectListItem> ProductosDisponibles { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
    }

    public class DetalleFacturaInput
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}