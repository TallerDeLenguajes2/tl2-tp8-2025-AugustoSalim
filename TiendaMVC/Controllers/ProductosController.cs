using Microsoft.AspNetCore.Mvc; // Necesario para usar Controladores y acciones MVC
using Tienda.Models; // Importa las clases de tus modelos (Producto, Presupuesto, etc.)
using Tienda.Repositorios; // Importa los repositorios para acceder a la base de datos

namespace Tienda.Controllers
{
    // Este controlador maneja todas las acciones relacionadas con Productos
    public class ProductosController : Controller
    {
        // Creamos una variable privada para almacenar la instancia del repositorio
        // Nos permite llamar a los métodos que acceden a la base de datos
        private readonly ProductoRepository _productoRepo;

        // Constructor del controlador
        // Aquí creamos la instancia del repositorio
        public ProductosController()
        {
            _productoRepo = new ProductoRepository();
        }

        // ============================
        // LISTAR TODOS LOS PRODUCTOS
        // GET: /Productos/
        // ============================
        public IActionResult Index()
        {
            // Llamamos al repositorio para obtener todos los productos
            var productos = _productoRepo.Listar();

            // Enviamos la lista de productos a la vista Index.cshtml
            return View(productos);
        }

        // ============================
        // VER DETALLES DE UN PRODUCTO
        // GET: /Productos/Detalles/{id}
        // ============================
        public IActionResult Detalles(int id)
        {
            // Buscamos el producto por su ID usando el repositorio
            var producto = _productoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos un error 404 (no encontrado)
            if (producto == null)
            {
                return NotFound();
            }

            // Si encontramos el producto, lo enviamos a la vista Detalles.cshtml
            return View(producto);
        }

        // ============================
        // CREAR NUEVO PRODUCTO - FORMULARIO
        // GET: /Productos/Crear
        // ============================
        public IActionResult Crear()
        {
            // Solo devolvemos la vista vacía para que el usuario complete el formulario
            return View();
        }

        // ============================
        // CREAR NUEVO PRODUCTO - GUARDAR EN BASE DE DATOS
        // POST: /Productos/Crear
        // ============================
        [HttpPost] // Esto indica que es un método que responde a POST
        [ValidateAntiForgeryToken] // Protege contra ataques CSRF
        public IActionResult Crear(Producto producto)
        {
            // Verificamos que los datos enviados desde el formulario sean válidos
            if (ModelState.IsValid)
            {
                // Llamamos al repositorio para guardar el nuevo producto en la base de datos
                _productoRepo.Crear(producto);

                // Redirigimos al listado de productos después de guardar
                return RedirectToAction("Index");
            }

            // Si hay errores de validación, volvemos a mostrar el formulario con los datos ingresados
            return View(producto);
        }

        // ============================
        // EDITAR PRODUCTO - FORMULARIO
        // GET: /Productos/Editar/{id}
        // ============================
        public IActionResult Editar(int id)
        {
            // Buscamos el producto que queremos editar
            var producto = _productoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos error 404
            if (producto == null)
            {
                return NotFound();
            }

            // Enviamos el producto a la vista Editar.cshtml para que el usuario modifique los datos
            return View(producto);
        }

        // ============================
        // EDITAR PRODUCTO - GUARDAR CAMBIOS
        // POST: /Productos/Editar/{id}
        // ============================
        [HttpPost] // Indica que responde a POST
        [ValidateAntiForgeryToken] // Protección CSRF
        public IActionResult Editar(int id, Producto producto)
        {
            // Verificamos que los datos del formulario sean correctos
            if (ModelState.IsValid)
            {
                // Llamamos al repositorio para actualizar los datos del producto
                _productoRepo.Modificar(id, producto);

                // Redirigimos al listado de productos
                return RedirectToAction("Index");
            }

            // Si hubo errores de validación, devolvemos la vista con los datos ingresados
            return View(producto);
        }

        // ============================
        // ELIMINAR PRODUCTO - CONFIRMACIÓN
        // GET: /Productos/Eliminar/{id}
        // ============================
        public IActionResult Eliminar(int id)
        {
            // Buscamos el producto que queremos eliminar
            var producto = _productoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos error 404
            if (producto == null)
            {
                return NotFound();
            }

            // Enviamos el producto a la vista Eliminar.cshtml para que el usuario confirme
            return View(producto);
        }

        // ============================
        // ELIMINAR PRODUCTO - BORRAR
        // POST: /Productos/Eliminar/{id}
        // ============================
        [HttpPost, ActionName("Eliminar")] // Asociamos este método al POST de Eliminar
        [ValidateAntiForgeryToken] // Protección CSRF
        public IActionResult EliminarConfirmado(int id)
        {
            // Llamamos al repositorio para eliminar el producto de la base de datos
            _productoRepo.Eliminar(id);

            // Redirigimos al listado de productos después de eliminar
            return RedirectToAction("Index");
        }
    }
}
