using Microsoft.AspNetCore.Mvc;
using Tienda.Models;
using Tienda.Repositorios;
using System.Collections.Generic;

namespace Tienda.Controllers
{
    // Este controlador maneja los presupuestos
    public class PresupuestosController : Controller
    {
        private readonly PresupuestosRepository _presupuestoRepo;
        private readonly ProductoRepository _productoRepo;

        // Constructor del controller
        public PresupuestosController()
        {
            _presupuestoRepo = new PresupuestosRepository();
            _productoRepo = new ProductoRepository();
        }

        // Mostrar todos los presupuestos
        // GET: /Presupuestos/
        public IActionResult Index()
        {
            List<Presupuesto> presupuestos = _presupuestoRepo.Listar();
            return View(presupuestos);
        }

        // Crear un nuevo presupuesto - formulario
        // GET: /Presupuestos/Create
        public IActionResult Create()
        {
            ViewBag.Productos = _productoRepo.Listar(); // Corregido: Listar() en lugar de ObtenerTodos()
            return View();
        }

        // Recibir el presupuesto del formulario
        // POST: /Presupuestos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Presupuesto presupuesto)
        {
            if (ModelState.IsValid)
            {
                int idNuevo = _presupuestoRepo.Crear(presupuesto);
                return RedirectToAction("Index");
            }

            ViewBag.Productos = _productoRepo.Listar(); // Recargamos la lista si hay errores
            return View(presupuesto);
        }

        // Mostrar detalles de un presupuesto
        // GET: /Presupuestos/Detalles/1
        public IActionResult Detalles(int id)
        {
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);
            if (presupuesto == null) return NotFound();
            return View(presupuesto);
        }

        // ELIMINAR UN PRESUPUESTO - CONFIRMACIÓN
        // GET: /Presupuestos/Eliminar/1
        public IActionResult Eliminar(int id)
        {
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);
            if (presupuesto == null) return NotFound();
            return View(presupuesto);
        }

        // ELIMINAR UN PRESUPUESTO - POST
        // POST: /Presupuestos/Eliminar/1
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            _presupuestoRepo.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
