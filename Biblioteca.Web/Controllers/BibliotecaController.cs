using Microsoft.AspNetCore.Mvc;
using Biblioteca.Web.Models;
using Biblioteca.Web.Services;

namespace Biblioteca.Web.Controllers
{
    public class BibliotecaController : Controller
    {
        private static BibliotecaService servicio = new BibliotecaService();

        public BibliotecaController()
        {
            if (servicio.ObtenerLibros().Count == 0)
            {
                Libro l1 = new Libro { Titulo = "Cien Años de Soledad", Autor = "Gabo", EjemplaresDisponibles = 2 };
                Libro l2 = new Libro { Titulo = "El Principito", Autor = "Antoine", EjemplaresDisponibles = 1 };
                servicio.RegistrarLibro(l1);
                servicio.RegistrarLibro(l2);
            }
        }

        public IActionResult Index()
        {
            return View(servicio.ObtenerLibros());
        }

        [HttpGet]
        public IActionResult CrearLibro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CrearLibro(Libro libro)
        {
            string resultado = servicio.RegistrarLibro(libro);
            if (resultado == "OK")
            {
                return RedirectToAction("Index");
            }
            ViewBag.Error = resultado;
            return View(libro);
        }

        [HttpGet]
        public IActionResult RegistrarPrestamo()
        {
            return View(servicio.ObtenerLibros());
        }

        [HttpPost]
        public IActionResult RegistrarPrestamo(int libroId, string usuario, int diasPrestamo)
        {
            bool exito = servicio.RegistrarPrestamo(libroId, usuario, diasPrestamo);
            if (exito)
            {
                return RedirectToAction("ListarPrestamos");
            }
            ViewBag.Error = "No se pudo registrar el préstamo. Verifique el stock, sus 3 préstamos activos o los días (1-14).";
            return View(servicio.ObtenerLibros());
        }

        public IActionResult ListarPrestamos()
        {
            return View(servicio.ObtenerPrestamos());
        }

        [HttpGet]
        public IActionResult Devolucion()
        {
            return View(servicio.ObtenerPrestamos());
        }

        [HttpPost]
        public IActionResult Devolucion(int prestamoId)
        {
            decimal multa = servicio.RegistrarDevolucion(prestamoId);
            ViewBag.Multa = multa;
            return View("ResultadoDevolucion");
        }
    }
}