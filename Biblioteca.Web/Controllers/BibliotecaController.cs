using Microsoft.AspNetCore.Mvc;
using Biblioteca.Web.Models;
using Biblioteca.Web.Services;

namespace Biblioteca.Web.Controllers
{
    public class BibliotecaController : Controller
    {
        private static BibliotecaService _servicio = new BibliotecaService();

        public BibliotecaController()
        {
            if (_servicio.ObtenerLibros().Count == 0)
            {
                _servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Cien Años de Soledad", Autor = "Gabo", EjemplaresDisponibles = 2 });
                _servicio.AgregarLibro(new Libro { Id = 2, Titulo = "El Principito", Autor = "Antoine", EjemplaresDisponibles = 1 });
                _servicio.AgregarLibro(new Libro { Id = 3, Titulo = "Don Quijote", Autor = "Cervantes", EjemplaresDisponibles = 0 });
            }
        }

        public IActionResult Index() => View(_servicio.ObtenerLibros());

        [HttpGet]
        public IActionResult RegistrarPrestamo() => View(_servicio.ObtenerLibros().Where(l => l.EjemplaresDisponibles > 0).ToList());

        [HttpPost]
        public IActionResult RegistrarPrestamo(int libroId, string usuario)
        {
            _servicio.RegistrarPrestamo(libroId, usuario);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Devolucion() => View(_servicio.ObtenerPrestamos().Where(p => p.FechaDevolucion == null).ToList());

        [HttpPost]
        public IActionResult Devolucion(int prestamoId)
        {
            decimal multa = _servicio.RegistrarDevolucion(prestamoId);
            ViewBag.Multa = multa;
            return View("ResultadoDevolucion");
        }
    }
}