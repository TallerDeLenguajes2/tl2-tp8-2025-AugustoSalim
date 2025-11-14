using Microsoft.AspNetCore.Mvc;
using Tienda.Models;
using Tienda.Repositorios;

namespace Tienda.Controllers
{
    // Este controlador maneja todo lo relacionado con productos
    public class ProductosController : Controller
    {
        // Creamos una instancia del repositorio para acceder a los productos
        private readonly ProductoRepository _productoRepo;

        public ProductosController()
        {
            _productoRepo = new ProductoRepository();
        }

        // Acción para mostrar la lista de productos
        // GET: /Productos/
        public IActionResult Index()
        {
            var productos = _productoRepo.Listar(); // Obtenemos todos los productos
            return View(productos); // Pasamos la lista a la vista
        }

        // Acción para ver los detalles de un producto
        // GET: /Productos/Detalles/1
        public IActionResult Detalles(int id)
        {
            var producto = _productoRepo.ObtenerPorId(id); // Buscamos el producto
            if (producto == null)
            {
                return NotFound(); // Si no existe, devolvemos error 404
            }
            return View(producto); // Pasamos el producto a la vista
        }
    }
}
