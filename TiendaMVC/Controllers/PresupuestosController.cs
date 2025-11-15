using Microsoft.AspNetCore.Mvc;
using Tienda.Models;
using Tienda.Repositorios;
using System.Collections.Generic;

namespace Tienda.Controllers
{
    // Este controlador maneja todo lo relacionado con presupuestos
    public class PresupuestosController : Controller
    {
        // Repositorio para acceder a datos de presupuestos
        private readonly PresupuestosRepository _presupuestoRepo;

        // Repositorio para acceder a datos de productos (para agregar productos al presupuesto)
        private readonly ProductosRepository _productoRepo;

        // Constructor del controlador: inicializamos los repositorios
        public PresupuestosController()
        {
            _presupuestoRepo = new PresupuestosRepository();
            _productoRepo = new ProductosRepository();
        }

        // ====================================================
        // LISTAR PRESUPUESTOS
        // GET: /Presupuestos/
        // ====================================================
        public IActionResult Index()
        {
            // Obtenemos todos los presupuestos
            List<Presupuesto> presupuestos = _presupuestoRepo.Listar();

            // Enviamos la lista de presupuestos a la vista Index.cshtml
            return View(presupuestos);
        }

        // ====================================================
        // DETALLE DE UN PRESUPUESTO
        // GET: /Presupuestos/Detalles/1
        // ====================================================
        public IActionResult Detalles(int id)
        {
            // Obtenemos el presupuesto completo (con productos) por su ID
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos un error 404
            if (presupuesto == null)
            {
                return NotFound();
            }

            // Enviamos el presupuesto a la vista Detalles.cshtml
            return View(presupuesto);
        }

        // ====================================================
        // CREAR UN NUEVO PRESUPUESTO - FORMULARIO
        // GET: /Presupuestos/Crear
        // ====================================================
        public IActionResult Crear()
        {
            // Enviamos la lista de productos a la vista para poder seleccionarlos
            ViewBag.Productos = _productoRepo.Listar();

            // Devolvemos la vista Crear.cshtml
            return View();
        }

        // ====================================================
        // CREAR UN NUEVO PRESUPUESTO - RECEPCIÓN DE DATOS
        // POST: /Presupuestos/Crear
        // ====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Presupuesto presupuesto)
        {
            // Validamos los datos del formulario
            if (ModelState.IsValid)
            {
                // Creamos el presupuesto y obtenemos el ID generado
                int idNuevo = _presupuestoRepo.Crear(presupuesto);

                // Redirigimos al listado de presupuestos
                return RedirectToAction("Index");
            }

            // Si hay errores, recargamos los productos para el formulario
            ViewBag.Productos = _productoRepo.Listar();

            // Devolvemos la vista con los datos ingresados para que el usuario los corrija
            return View(presupuesto);
        }

        // ====================================================
        // EDITAR UN PRESUPUESTO - FORMULARIO
        // GET: /Presupuestos/Editar/1
        // ====================================================
        public IActionResult Editar(int id)
        {
            // Buscamos el presupuesto a editar
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos un error 404
            if (presupuesto == null)
            {
                return NotFound();
            }

            // Enviamos los productos para poder modificar los detalles
            ViewBag.Productos = _productoRepo.Listar();

            // Devolvemos la vista Editar.cshtml con los datos del presupuesto
            return View(presupuesto);
        }

        // ====================================================
        // EDITAR UN PRESUPUESTO - RECEPCIÓN DE DATOS
        // POST: /Presupuestos/Editar/1
        // ====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Presupuesto presupuesto)
        {
            // Validamos los datos ingresados
            if (ModelState.IsValid)
            {
                // Llamamos al repositorio para actualizar los datos del presupuesto
                _presupuestoRepo.Modificar(presupuesto.IdPresupuesto, presupuesto);

                // Redirigimos al listado
                return RedirectToAction("Index");
            }

            // Si hay errores, recargamos los productos
            ViewBag.Productos = _productoRepo.Listar();

            // Devolvemos la vista con los datos ingresados para corrección
            return View(presupuesto);
        }

        // ====================================================
        // ELIMINAR UN PRESUPUESTO - CONFIRMACIÓN
        // GET: /Presupuestos/Eliminar/1
        // ====================================================
        public IActionResult Eliminar(int id)
        {
            // Buscamos el presupuesto a eliminar
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos 404
            if (presupuesto == null)
            {
                return NotFound();
            }

            // Mostramos la vista Delete.cshtml para confirmar eliminación
            return View(presupuesto);
        }

        // ====================================================
        // ELIMINAR UN PRESUPUESTO - POST
        // POST: /Presupuestos/Eliminar/1
        // ====================================================
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            // Llamamos al repositorio para borrar el presupuesto y sus detalles
            _presupuestoRepo.Eliminar(id);

            // Redirigimos al listado de presupuestos
            return RedirectToAction("Index");
        }
    }
}
