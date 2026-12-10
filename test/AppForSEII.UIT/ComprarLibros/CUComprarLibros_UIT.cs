
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit;
using Xunit.Abstractions;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CUComprarLibros_UIT : UC_UIT
    {
        private SelectLibrosParaComprar_PO selectLibros;

        private const string libroTitulo1 = "Cien años de soledad";
        private const string libroGenero1 = "Novela";
        private const string libroEditorial1 = "Alfaguara";
        private const string libroPrecio1 = "19,95 €";
        private const string libroFecha1 = "30/05/1967";

        private const string libroTitulo2 = "La isla del tesoro";
        private const string libroGenero2 = "Aventura";
        private const string libroEditorial2 = "Tusquets";
        private const string libroPrecio2 = "11,90 €";
        private const string libroFecha2 = "14/11/1883";

        private const string libroTitulo3 = "Veinte poemas de amor";
        private const string libroGenero3 = "Poesía";
        private const string libroEditorial3 = "Siruela";
        private const string libroPrecio3 = "9,95 €";
        private const string libroFecha3 = "01/06/1924";

        private const string nombre = "Pedro";
        private const string apellidos = "García López";
        private const string direccion = "Calle Mayor 15";
        private const string telefono = "600000000";

        public CUComprarLibros_UIT(ITestOutputHelper output)
       : base(output)
        {
            Initial_step_opening_the_web_page();

            selectLibros = new SelectLibrosParaComprar_PO(
                _driver, _output);
        }

       private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }


        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();

            // spinner/loader gone
            //Wait for the page to finish changing,
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            Thread.Sleep(1000);

            selectLibros.WaitForBeingClickable(By.Id("CreateCompra"));
            _driver.FindElement(By.Id("CreateCompra")).Click();
        }

        [Theory]
        [InlineData("Visa", "")]
        [InlineData("GooglePay", "")]
        [InlineData("PayPal", "LIBROS10")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_01_02_03_FB_Compra(string metodoPago, string codigoDescuento)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "2" },
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2, "2" }
            };

            string fechaCompra = DateTime.Today.ToString("dd/MM/yyyy");
            string precioTotal = "63,70 €";

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.AnadirLibro(10);
            selectLibros.ComprarLibros();

            createCompra.RellenarDatosComprador(nombre, apellidos, direccion,
                telefono, metodoPago, codigoDescuento);

            if (metodoPago == "Visa")
            {
                createCompra.RellenarDatosVisa("4111111111111111", DateTime.Today.AddYears(2));
            }
            else if (metodoPago == "GooglePay")
            {
                createCompra.RellenarDatosGooglePay("prueba@example.com");
            }
            else if (metodoPago == "PayPal")
            {
                createCompra.RellenarDatosPayPal("600000000");
            }

            createCompra.ConfirmarCompra();
            createCompra.GuardarCompra();

            // Assert
            Assert.True(detailCompra.CheckDatosComprador(nombre + " " + apellidos,
                direccion, telefono),
                "Error en los datos del comprador");

            Assert.True(detailCompra.CheckDatosCompra(fechaCompra, metodoPago, precioTotal),
                "Error en los datos de la compra");

            Assert.True(detailCompra.CheckCodigoDescuento(codigoDescuento),
                "Error en el código de descuento");

            Assert.True(detailCompra.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros comprados");
        }


        [Fact(Skip = "Primero hay que poner a 0 el stock de todos los libros en la base de datos")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_04_AF0_NoHayLibrosDisponibles()
        {
            // Arrange
            var expectedMensaje = "No hay libros disponibles para comprar.";

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }


        [Theory]
        [InlineData(libroTitulo1, libroPrecio1, libroFecha1, libroGenero1, libroEditorial1, libroGenero1, "")]
        [InlineData(libroTitulo3, libroPrecio3, libroFecha3, libroGenero3, libroEditorial3, "", "10")]
        [InlineData(libroTitulo2, libroPrecio2, libroFecha2, libroGenero2, libroEditorial2, libroGenero2, "15")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_05_06_07_AF1_FiltrarPorGeneroYPrecio(string titulo, string precio,
            string fecha, string genero, string editorial,
            string filtroGenero, string filtroPrecio)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, precio, fecha, genero, editorial },
            };

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.BuscarLibros(filtroGenero, filtroPrecio);

            // Assert
            Assert.True(selectLibros.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros filtrados");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_08_AF1_FiltroSinCoincidencias()
        {
            // Arrange
            var expectedMensaje = "No hay libros que cumplan los filtros seleccionados.";

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.BuscarLibros("Inexistente", "");

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_09_AF2_BotonComprarDesactivado()
        {
            // Arrange

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            Assert.False(selectLibros.CheckComprarLibrosEnabled(),
                "El botón Comprar libros debería estar desactivado");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_AF3_EliminarLibroDelCarrito()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2 },
            };

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.AnadirLibro(10);
            selectLibros.ComprarLibros();

            createCompra.EliminarLibro(1);

            // Assert
            Assert.True(createCompra.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");

            Assert.Equal("23,80 €", createCompra.GetPrecioTotal());
        }


        [Theory]
        [InlineData("", apellidos, direccion, telefono, "PayPal", "", "The NombreComprador field is required.")]
        [InlineData(nombre, "", direccion, telefono, "PayPal", "", "The ApellidoComprador field is required.")]
        [InlineData(nombre, apellidos, "", telefono, "PayPal", "", "The Direccion field is required.")]
        [InlineData(nombre, apellidos, direccion, "", "PayPal", "", "The TelefonoComprador field is required.")]
        [InlineData(nombre, apellidos, direccion, telefono, "", "", "The MetodoDePago field is required.")]
        [InlineData(nombre, apellidos, direccion, telefono, "PayPal", "ABC", "The field CodigoDescuento must be a string with a minimum length of 5 and a maximum length of 10.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_11_12_13_14_15_17_AF4_ErroresEnLosDatos(string nombreComprador,
            string apellidosComprador, string direccionComprador, string telefonoComprador,
            string metodoPago, string codigoDescuento, string expectedMensajeError)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.ComprarLibros();

            createCompra.RellenarDatosComprador(nombreComprador, apellidosComprador,
                direccionComprador, telefonoComprador, metodoPago, codigoDescuento);
            createCompra.ConfirmarCompra();

            // Assert
            Assert.Equal(expectedMensajeError, createCompra.GetErroresValidacion(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_16_AF4_CantidadInvalida()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);
            var expectedMensajeError = "The field Cantidad must be between 2 and 2147483647.";

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.ComprarLibros();

            createCompra.RellenarDatosComprador(nombre, apellidos, direccion,
                telefono, "PayPal", "");
            createCompra.ModificarCantidad(1, "1");
            createCompra.ConfirmarCompra();

            // Assert
            Assert.Equal(expectedMensajeError, createCompra.GetErroresValidacion(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_18_AF5_ModificarLibrosSinPerderDatos()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2 },
            };

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.AnadirLibro(10);
            selectLibros.ComprarLibros();

            createCompra.RellenarDatosComprador(nombre, apellidos, direccion, telefono, "PayPal", "");
            createCompra.ModificarLibros();

            //we remove libro 1 from the cart
            selectLibros.EliminarLibro(1);
            selectLibros.ComprarLibros();

            // Assert
            Assert.True(createCompra.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");

            Assert.True(createCompra.CheckDatosComprador(nombre, apellidos, direccion,
                telefono, "PayPal", ""),
                "Se han perdido los datos introducidos por el comprador");

            Assert.Equal("23,80 €", createCompra.GetPrecioTotal());
        }

    }
}