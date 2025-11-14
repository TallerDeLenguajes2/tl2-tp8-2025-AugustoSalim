using Microsoft.AspNetCore.Mvc;
using Tienda.Models;
using Tienda.Repositorios;
using System.Collections.Generic;

namespace Tienda.Controllers
{
    //este controlador maneja los presupuestos
    public class PresupuestosController : Controller //Creamos una clase PresupuestosController que hereda de Controller. Heredar Controller nos da acceso a métodos como View(), RedirectToAction(), NotFound(), etc.
    {
        private readonly PresupuestosRepository _presupuestoRepo; //para manejar presupuestos
        private readonly ProductosRepository _productoRepo; //para manejar productos

        //Los repositorios son clases que encapsulan la lógica de acceso a datos (obtener, agregar, eliminar).

        //constructor del controller, con sus instancias
        public PresupuestosController()
        {
            _presupuestoRepo = new PresupuestosRepository();
            _productoRepo = new ProductosRepository();
        }

        //Mostrar todos los presupuestos
        // GET: /Presupuestos/
        public IActionResult Index()
        {
            // Llamamos al repositorio para obtener todos los presupuestos (sin detalles)
            List<Presupuesto> presupuestos = _presupuestoRepo.Listar();

            // Enviamos la lista a la vista Index.cshtml
            return View(presupuestos);
        }

        //crear un nuevo presupuesto - formulario
        //GET: /Presupuestos/Create
        public IActionResult Create()
        {
            ViewBag.Productos  = _productoRepo.ObtenerTodos(); //ViewBag.Productos → enviamos la lista de productos a la vista para que se puedan seleccionar en un dropdown, checkbox, etc.
            return View(); //devuelve la vista Create.cshtml
        }

        //Recibir el presupuesto del formulario
        //Post: /Presupuestos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Presupuesto presupuesto)
        {
            // Validamos que los datos del formulario sean correctos
            if (ModelState.IsValid)
            {
                // Llamamos al repositorio para crear el presupuesto y sus detalles
                int idNuevo = _presupuestoRepo.Crear(presupuesto);

                // Redirigimos al listado de presupuestos
                return RedirectToAction("Index");
            }

            // Si hubo errores de validación, recargamos los productos para el formulario
            ViewBag.Productos = _productoRepo.ObtenerTodos();

            // Devolvemos la vista con el presupuesto para que el usuario corrija errores
            return View(presupuesto);
        }

        //mostrar detalles de un presupuesto
        //GET: /Presupuestos/Detalles/1
        public IActionResult Detalles(int id)
        {
            // Obtenemos el presupuesto completo (con productos) por ID
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos un 404
            if (presupuesto == null)
            {
                return NotFound();
            }

            // Enviamos el presupuesto a la vista Detalles.cshtml
            return View(presupuesto);
        }

        // ================================
        // ELIMINAR UN PRESUPUESTO - CONFIRMACIÓN
        // GET: /Presupuestos/Eliminar/1
        // ================================
        public IActionResult Eliminar(int id)
        {
            // Buscamos el presupuesto a eliminar
            Presupuesto presupuesto = _presupuestoRepo.ObtenerPorId(id);

            // Si no existe, devolvemos 404
            if (presupuesto == null)
            {
                return NotFound();
            }

            // Mostramos la vista de confirmación
            return View(presupuesto);
        }

        // ================================
        // ELIMINAR UN PRESUPUESTO - POST
        // POST: /Presupuestos/Eliminar/1
        // ================================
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