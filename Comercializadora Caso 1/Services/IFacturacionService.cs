using Comercializadora_Caso_1.Models;
namespace Comercializadora_Caso_1.Services
{
namespace FacturacionApp.Services
{
    public interface IFacturacionService
    {
        (decimal subtotal, decimal impuesto, decimal total) CalcularTotale(List<DetalleFactura> detalles);
    }
}
}