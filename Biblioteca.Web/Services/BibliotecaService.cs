using Biblioteca.Web.Models;

namespace Biblioteca.Web.Services
{
    public class BibliotecaService
    {
        private List<Libro> _libros = new();
        private List<Prestamo> _prestamos = new();

        public void AgregarLibro(Libro libro) => _libros.Add(libro);

        public List<Libro> ObtenerLibros() => _libros;
        public List<Prestamo> ObtenerPrestamos() => _prestamos;

        public bool RegistrarPrestamo(int libroId, string usuario, DateTime fechaPrestamo)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == libroId);

            if (libro == null || libro.EjemplaresDisponibles <= 0) return false;

            int prestamosActivos = _prestamos.Count(p => p.Usuario == usuario && p.FechaDevolucion == null);
            if (prestamosActivos >= 3) return false;

            _prestamos.Add(new Prestamo
            {
                Id = _prestamos.Count + 1,
                LibroId = libroId,
                Usuario = usuario,
                FechaPrestamo = fechaPrestamo
            });

            libro.EjemplaresDisponibles--;
            return true;
        }

        public bool RegistrarPrestamo(int libroId, string usuario) => RegistrarPrestamo(libroId, usuario, DateTime.Now);

        public decimal RegistrarDevolucion(int prestamoId, DateTime fechaDevolucion)
        {
            var prestamo = _prestamos.FirstOrDefault(p => p.Id == prestamoId);
            if (prestamo == null || prestamo.FechaDevolucion != null) return 0;

            prestamo.FechaDevolucion = fechaDevolucion;
            var libro = _libros.First(l => l.Id == prestamo.LibroId);
            libro.EjemplaresDisponibles++;

            var diasPrestado = (fechaDevolucion - prestamo.FechaPrestamo).Days;

            if (diasPrestado > 15)
            {
                int diasRetraso = diasPrestado - 15;
                return diasRetraso * 2;
            }

            return 0;
        }

        public decimal RegistrarDevolucion(int prestamoId) => RegistrarDevolucion(prestamoId, DateTime.Now);
    }
}