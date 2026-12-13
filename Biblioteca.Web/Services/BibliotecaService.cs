using Biblioteca.Web.Models;

namespace Biblioteca.Web.Services
{
    public class BibliotecaService
    {
        private List<Libro> libros = new List<Libro>();
        private List<Prestamo> prestamos = new List<Prestamo>();

        public List<Libro> ObtenerLibros() { return libros; }
        public List<Prestamo> ObtenerPrestamos() { return prestamos; }

        public string RegistrarLibro(Libro libro)
        {
            if (string.IsNullOrEmpty(libro.Titulo) || string.IsNullOrEmpty(libro.Autor))
                return "El título y el autor son obligatorios.";

            if (libro.EjemplaresDisponibles < 1 || libro.EjemplaresDisponibles > 50)
                return "Los ejemplares deben ser entre 1 y 50.";

            foreach (var l in libros)
            {
                if (l.Titulo.ToLower() == libro.Titulo.ToLower())
                    return "No se permite un título duplicado.";
            }

            libro.Id = libros.Count + 1;
            libros.Add(libro);
            return "OK";
        }

        public bool RegistrarPrestamo(int libroId, string usuario, int diasPrestamo)
        {
            if (diasPrestamo < 1 || diasPrestamo > 14) return false;

            Libro libroEncontrado = null;
            foreach (var l in libros)
            {
                if (l.Id == libroId) libroEncontrado = l;
            }
            if (libroEncontrado == null || libroEncontrado.EjemplaresDisponibles == 0) return false;

            int prestamosActivos = 0;
            foreach (var p in prestamos)
            {
                if (p.Usuario == usuario && p.FechaDevolucion == null) prestamosActivos++;
            }
            if (prestamosActivos >= 3) return false; 

            Prestamo nuevo = new Prestamo();
            nuevo.Id = prestamos.Count + 1;
            nuevo.LibroId = libroId;
            nuevo.Usuario = usuario;
            nuevo.FechaPrestamo = DateTime.Today;
            nuevo.FechaLimite = DateTime.Today.AddDays(diasPrestamo);

            prestamos.Add(nuevo);
            libroEncontrado.EjemplaresDisponibles--; 
            return true;
        }

        public decimal RegistrarDevolucion(int prestamoId)
        {
            Prestamo p = null;
            foreach (var item in prestamos)
            {
                if (item.Id == prestamoId) p = item;
            }

            if (p == null || p.FechaDevolucion != null) return 0; 

            p.FechaDevolucion = DateTime.Today;

            foreach (var l in libros)
            {
                if (l.Id == p.LibroId) l.EjemplaresDisponibles++;
            }

            if (DateTime.Today > p.FechaLimite)
            {
                int diasRetraso = (DateTime.Today - p.FechaLimite).Days;
                return diasRetraso * 1.50m;
            }

            return 0;
        }
    }
}