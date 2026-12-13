using Biblioteca.Web.Models;
using Biblioteca.Web.Services;
using Xunit;

namespace Biblioteca.Tests
{
    public class BibliotecaServiceTests
    {
        [Fact]
        public void RF01_TituloVacio_Falla()
        {
            var s = new BibliotecaService();
            var res = s.RegistrarLibro(new Libro { Titulo = "", Autor = "A", EjemplaresDisponibles = 5 });
            Assert.Equal("El título y el autor son obligatorios.", res);
        }

        [Fact]
        public void RF01_MasDe50Ejemplares_Falla()
        {
            var s = new BibliotecaService();
            var res = s.RegistrarLibro(new Libro { Titulo = "Test", Autor = "A", EjemplaresDisponibles = 51 });
            Assert.Equal("Los ejemplares deben ser entre 1 y 50.", res);
        }

        [Fact]
        public void RF03_Prestamo_SinStock_Falla()
        {
            var s = new BibliotecaService();
            s.RegistrarLibro(new Libro { Id = 1, Titulo = "Test", Autor = "A", EjemplaresDisponibles = 0 });
            Assert.False(s.RegistrarPrestamo(1, "Juan", 5));
        }

        [Fact]
        public void RF03_Prestamo_DiasInvalidos_Falla()
        {
            var s = new BibliotecaService();
            s.RegistrarLibro(new Libro { Id = 1, Titulo = "Test", Autor = "A", EjemplaresDisponibles = 5 });
            Assert.False(s.RegistrarPrestamo(1, "Juan", 15)); 
        }

        [Fact]
        public void RF03_Prestamo_CuartoPrestamo_Falla()
        {
            var s = new BibliotecaService();
            s.RegistrarLibro(new Libro { Id = 1, Titulo = "Test", Autor = "A", EjemplaresDisponibles = 5 });
            s.RegistrarPrestamo(1, "Juan", 5);
            s.RegistrarPrestamo(1, "Juan", 5);
            s.RegistrarPrestamo(1, "Juan", 5);
            Assert.False(s.RegistrarPrestamo(1, "Juan", 5));
        }

        [Fact]
        public void RF05_Devolucion_DevuelveStock()
        {
            var s = new BibliotecaService();
            s.RegistrarLibro(new Libro { Id = 1, Titulo = "Test", Autor = "A", EjemplaresDisponibles = 1 });
            s.RegistrarPrestamo(1, "Juan", 5);
            s.RegistrarDevolucion(1);
            Assert.Equal(1, s.ObtenerLibros()[0].EjemplaresDisponibles);
        }

        [Fact]
        public void RF06_SinRetraso_MultaCero()
        {
            var s = new BibliotecaService();
            s.RegistrarLibro(new Libro { Id = 1, Titulo = "Test", Autor = "A", EjemplaresDisponibles = 1 });
            s.RegistrarPrestamo(1, "Juan", 7);
            Assert.Equal(0, s.RegistrarDevolucion(1));
        }

        [Fact]
        public void RF06_BuscarPrestamoInexistente_MultaCero()
        {
            var s = new BibliotecaService();
            Assert.Equal(0, s.RegistrarDevolucion(99)); 
        }
    }
}