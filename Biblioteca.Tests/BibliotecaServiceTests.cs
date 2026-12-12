using Biblioteca.Web.Models;
using Biblioteca.Web.Services;
using Xunit;

namespace Biblioteca.Tests
{
    public class BibliotecaServiceTests
    {
        [Fact]
        public void RegistrarPrestamo_SinEjemplares_RetornaFalse()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 0 });
            Assert.False(servicio.RegistrarPrestamo(1, "Juan"));
        }

        [Fact]
        public void RegistrarPrestamo_ConEjemplares_RetornaTrue()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 1 });
            Assert.True(servicio.RegistrarPrestamo(1, "Juan"));
        }

        [Fact]
        public void RegistrarPrestamo_CuartoPrestamo_RetornaFalse()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 5 });
            servicio.RegistrarPrestamo(1, "Juan");
            servicio.RegistrarPrestamo(1, "Juan");
            servicio.RegistrarPrestamo(1, "Juan");
            Assert.False(servicio.RegistrarPrestamo(1, "Juan"));
        }

        [Fact]
        public void RegistrarPrestamo_LibroInexistente_RetornaFalse()
        {
            var servicio = new BibliotecaService();
            Assert.False(servicio.RegistrarPrestamo(99, "Juan"));
        }

        [Fact]
        public void RegistrarDevolucion_SinRetraso_MultaCero()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 1 });
            var fechaPrestamo = new DateTime(2026, 1, 1);
            servicio.RegistrarPrestamo(1, "Juan", fechaPrestamo);

            var fechaDevolucion = fechaPrestamo.AddDays(14); 
            decimal multa = servicio.RegistrarDevolucion(1, fechaDevolucion);

            Assert.Equal(0, multa);
        }

        [Fact]
        public void RegistrarDevolucion_Exactamente15Dias_MultaCero()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 1 });
            var fechaPrestamo = new DateTime(2026, 1, 1);
            servicio.RegistrarPrestamo(1, "Juan", fechaPrestamo);

            var fechaDevolucion = fechaPrestamo.AddDays(15); 
            decimal multa = servicio.RegistrarDevolucion(1, fechaDevolucion);

            Assert.Equal(0, multa);
        }

        [Fact]
        public void RegistrarDevolucion_Dia16_Multa2Soles()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 1 });
            var fechaPrestamo = new DateTime(2026, 1, 1);
            servicio.RegistrarPrestamo(1, "Juan", fechaPrestamo);

            var fechaDevolucion = fechaPrestamo.AddDays(16); 
            decimal multa = servicio.RegistrarDevolucion(1, fechaDevolucion);

            Assert.Equal(2, multa);
        }

        [Fact]
        public void RegistrarDevolucion_Dia20_Multa10Soles()
        {
            var servicio = new BibliotecaService();
            servicio.AgregarLibro(new Libro { Id = 1, Titulo = "Test", EjemplaresDisponibles = 1 });
            var fechaPrestamo = new DateTime(2026, 1, 1);
            servicio.RegistrarPrestamo(1, "Juan", fechaPrestamo);

            var fechaDevolucion = fechaPrestamo.AddDays(20); 
            decimal multa = servicio.RegistrarDevolucion(1, fechaDevolucion);

            Assert.Equal(10, multa);
        }
    }
}