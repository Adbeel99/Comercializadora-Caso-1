using System.Collections.Generic;
using System.Linq;
using Comercializadora_Caso_1.Models;
namespace Comercializadora_Caso_1.Services
{

    namespace FacturacionApp.Services
    {
        public class FacturacionService : IFacturacionService
        {
            public (decimal subtotal, decimal impuesto, decimal total) CalcularTotales(List<DetalleFactura> detalles)
            {
                decimal subtotal = detalles.Sum(d => d.Subtotal);
                decimal impuesto = subtotal * 1m;
                decimal total = subtotal + impuesto;

                return (subtotal, impuesto, total);
            }
        }
    }
}
