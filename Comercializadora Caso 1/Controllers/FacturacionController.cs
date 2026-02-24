using Comercializadora_Caso_1.Models;
using Comercializadora_Caso_1.Services.FacturacionApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Comercializadora_Caso_1.Controllers
{
    namespace FacturacionApp.Controllers
    {
        public class FacturacionController : Controller
        {
            private static List<Producto> _productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 800.00m },
            new Producto { Id = 2, Nombre = "Mouse", Precio = 25.00m },
            new Producto { Id = 3, Nombre = "Teclado", Precio = 45.00m },
            new Producto { Id = 4, Nombre = "Monitor", Precio = 250.00m },
            new Producto { Id = 5, Nombre = "Audífonos", Precio = 35.00m }
        };

            private static List<Factura> _facturas = new List<Factura>();
            private static int _nextFacturaId = 1;
            private readonly IFacturacionService _facturacionService;

            public FacturacionController(IFacturacionService facturacionService)
            {
                _facturacionService = facturacionService;
            }

            public IActionResult Productos()
            {
                return View(_productos);
            }

            [HttpPost]
            public IActionResult AgregarProducto(Producto producto)
            {
                if (ModelState.IsValid)
                {
                    producto.Id = _productos.Max(p => p.Id) + 1;
                    _productos.Add(producto);
                }
                return RedirectToAction("Productos");
            }

            public IActionResult Historial()
            {
                return View(_facturas);
            }

            public IActionResult Generar()
            {
                var viewModel = new GenerarFacturaViewModel
                {
                    ProductosDisponibles = _productos.Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = $"{p.Nombre} - ₡{p.Precio}"
                    }).ToList()
                };

                for (int i = 0; i < 3; i++)
                {
                    viewModel.Detalles.Add(new DetalleFacturaInput());
                }

                return View(viewModel);
            }

            [HttpPost]
            public IActionResult Generar(GenerarFacturaViewModel viewModel)
            {

                if (string.IsNullOrWhiteSpace(viewModel.NombreCliente))
                {
                    ModelState.AddModelError("NombreCliente", "El nombre del cliente es obligatorio");
                }

                var detallesValidos = viewModel.Detalles
                    .Where(d => d.ProductoId > 0 && d.Cantidad > 0)
                    .ToList();

                if (!detallesValidos.Any())
                {
                    ModelState.AddModelError("", "Debe agregar al menos un producto con cantidad mayor a 0");
                }

                if (!ModelState.IsValid)
                {
                    viewModel.ProductosDisponibles = _productos.Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = $"{p.Nombre} - ₡{p.Precio}"
                    }).ToList();
                    return View(viewModel);
                }

                var detalles = new List<DetalleFactura>();
                foreach (var detalleInput in detallesValidos)
                {
                    var producto = _productos.First(p => p.Id == detalleInput.ProductoId);
                    detalles.Add(new DetalleFactura
                    {
                        ProductoId = producto.Id,
                        NombreProducto = producto.Nombre,
                        Cantidad = detalleInput.Cantidad,
                        PrecioUnitario = producto.Precio
                    });
                }

                var (subtotal, impuesto, total) = _facturacionService.CalcularTotales(detalles);

                var factura = new Factura
                {
                    Id = _nextFacturaId++,
                    NombreCliente = viewModel.NombreCliente,
                    Fecha = DateTime.Now,
                    Subtotal = subtotal,
                    Impuesto = impuesto,
                    Total = total,
                    Detalles = detalles
                };

                _facturas.Add(factura);

                return RedirectToAction("Historial");
            }

            public IActionResult Descargar(int id)
            {
                var factura = _facturas.FirstOrDefault(f => f.Id == id);
                if (factura == null)
                    return NotFound();

                var contenido = GenerarContenidoFactura(factura);
                var bytes = Encoding.UTF8.GetBytes(contenido);

                return File(bytes, "text/plain", $"Factura_{factura.Id}_{factura.NombreCliente}.txt");
            }

            private string GenerarContenidoFactura(Factura factura)
            {
                var sb = new StringBuilder();
                sb.AppendLine("FACTURA DE VENTA");
                sb.AppendLine("=================");
                sb.AppendLine();
                sb.AppendLine($"Cliente: {factura.NombreCliente}");
                sb.AppendLine($"Fecha: {factura.Fecha:dd/MM/yyyy HH:mm}");
                sb.AppendLine();
                sb.AppendLine("DETALLE DE PRODUCTOS");
                sb.AppendLine("---------------------");

                foreach (var detalle in factura.Detalles)
                {
                    sb.AppendLine($"{detalle.NombreProducto} x{detalle.Cantidad} @ ₡{detalle.PrecioUnitario:N2} = ₡{detalle.Subtotal:N2}");
                }

                sb.AppendLine();
                sb.AppendLine($"Subtotal: ₡{factura.Subtotal:N2}");
                sb.AppendLine($"Impuesto (13%): ₡{factura.Impuesto:N2}");
                sb.AppendLine($"Total: ₡{factura.Total:N2}");

                return sb.ToString();
            }
        }
    }
}
