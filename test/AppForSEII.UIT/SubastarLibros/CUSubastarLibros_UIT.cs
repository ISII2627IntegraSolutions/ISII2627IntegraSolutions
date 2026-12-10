using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    // Pruebas funcionales del CU3 Subastar libros (casos del documento TC - Subastar Libros.docx)
    public class CUSubastarLibros_UIT : UC_UIT
    {
        private SelectLibrosParaSubastar_PO selectLibros;

        // Libros del SeedData con stock (Id, título, autor, editorial, tipo de libro)
        private const int libroId1 = 1;
        private const string libroTitulo1 = "Cien años de soledad";
        private const string libroAutor1 = "Gabriel García Márquez";
        private const string libroEditorial1 = "Alfaguara";
        private const string libroTipo1 = "Tapa dura";

        private const int libroId2 = 10;
        private const string libroTitulo2 = "La isla del tesoro";
        private const string libroAutor2 = "Robert Louis Stevenson";
        private const string libroEditorial2 = "Tusquets";
        private const string libroTipo2 = "Edición ilustrada";

        private const string libroTitulo3 = "Dune";
        private const string libroAutor3 = "Frank Herbert";
        private const string libroEditorial3 = "Debolsillo";
        private const string libroTipo3 = "Bolsillo";

        private const string libroTitulo4 = "Veinte poemas de amor";
        private const string libroAutor4 = "Pablo Neruda";
        private const string libroEditorial4 = "Siruela";
        private const string libroTipo4 = "Bolsillo";

        // Datos válidos (DV) del cliente y de la puja
        private const string nombre = "Pedro";
        private const string apellidos = "García López";
        private const string telefono = "600000000";
        private const string puja = "5";
        private const string descripcion = "Edición en muy buen estado de conservación";

        public CUSubastarLibros_UIT(ITestOutputHelper output)
            : base(output)
        {
            Initial_step_opening_the_web_page();

            selectLibros = new SelectLibrosParaSubastar_PO(_driver, _output);
        }

        // Precondición del CU3: estar conectado como Cliente
        private void Precondition_perform_login()
        {
            Perform_login("lucia@uclm.es", "Cliente1234%");
        }

        private void InitialStepsForSubastarLibros_UIT()
        {
            Precondition_perform_login();

            // Se espera a que la página termine de cargar
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            Thread.Sleep(1000);

            selectLibros.WaitForBeingClickable(By.Id("CreateSubasta"));
            _driver.FindElement(By.Id("CreateSubasta")).Click();
        }

        // Pasos 2-5 comunes: añade los libros, pulsa Pujar y rellena los datos válidos
        private void SeleccionarLibrosYRellenarDatos(CreateSubasta_PO createSubasta, string metodoPago)
        {
            selectLibros.AnadirLibro(libroId1);
            selectLibros.AnadirLibro(libroId2);
            selectLibros.PujarLibros();

            createSubasta.RellenarDatosCliente(nombre, apellidos, telefono, metodoPago);
            createSubasta.RellenarPuja(libroId1, puja, descripcion);
            createSubasta.RellenarPuja(libroId2, puja, "");
        }


        // ===== Esc-1: FB, subasta realizada correctamente =====
        [Theory]
        [InlineData("Visa")]
        [InlineData("GooglePay")]
        [InlineData("PayPal")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_01_02_03_FB_Subasta(string metodoPago)
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);
            var detailsSubasta = new DetailsSubasta_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1, "5,00 €", descripcion },
                new string[] { libroTitulo2, libroAutor2, libroEditorial2, "5,00 €" }
            };

            string fechaSubasta = DateTime.Today.ToString("dd/MM/yyyy");
            string precioTotal = "10,00 €";

            // Act
            InitialStepsForSubastarLibros_UIT();
            SeleccionarLibrosYRellenarDatos(createSubasta, metodoPago);

            if (metodoPago == "Visa")
            {
                createSubasta.RellenarDatosVisa("4111111111111111", DateTime.Today.AddYears(2));
            }
            else if (metodoPago == "GooglePay")
            {
                createSubasta.RellenarDatosGooglePay("prueba@example.com");
            }
            else if (metodoPago == "PayPal")
            {
                createSubasta.RellenarDatosPayPal("600000000");
            }

            createSubasta.ConfirmarSubasta();

            // Assert
            Assert.True(detailsSubasta.CheckDatosCliente(nombre + " " + apellidos, telefono),
                "Error en los datos del cliente");

            Assert.True(detailsSubasta.CheckDatosSubasta(fechaSubasta, metodoPago, precioTotal),
                "Error en los datos de la subasta");

            Assert.True(detailsSubasta.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros subastados");
        }


        // ===== Esc-2: FA0, no hay libros disponibles =====
        [Fact(Skip = "Primero hay que poner a 0 el stock de todos los libros en la base de datos")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_04_AF0_NoHayLibrosDisponibles()
        {
            // Arrange
            var expectedMensaje = "No hay libros disponibles para subastar.";

            // Act
            InitialStepsForSubastarLibros_UIT();

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }


        // ===== Esc-3: FA1, filtrar por título y editorial =====
        [Theory]
        [InlineData(libroTitulo3, libroEditorial3, libroAutor3, libroTipo3, "Dune", "")]
        [InlineData(libroTitulo4, libroEditorial4, libroAutor4, libroTipo4, "", "Siruela")]
        [InlineData(libroTitulo1, libroEditorial1, libroAutor1, libroTipo1, "Cien", "Alfaguara")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_05_06_07_AF1_FiltrarPorTituloYEditorial(string titulo, string editorial,
            string autor, string tipoLibro, string filtroTitulo, string filtroEditorial)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, editorial, autor, tipoLibro },
            };

            // Act
            InitialStepsForSubastarLibros_UIT();

            selectLibros.BuscarLibros(filtroTitulo, filtroEditorial);

            // Assert
            Assert.True(selectLibros.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros filtrados");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_08_AF1_FiltroSinCoincidencias()
        {
            // Arrange
            var expectedMensaje = "No hay libros que cumplan los filtros seleccionados.";

            // Act
            InitialStepsForSubastarLibros_UIT();

            selectLibros.BuscarLibros("Inexistente", "");

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }


        // ===== Esc-4: FA4, sin libros no se puede continuar =====
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_09_AF4_BotonPujarDesactivado()
        {
            // Act
            InitialStepsForSubastarLibros_UIT();

            // Assert
            Assert.False(selectLibros.CheckPujarEnabled(),
                "El botón Pujar debería estar desactivado");
        }


        // ===== Esc-5: FA3, quitar libros de la lista de pujas =====
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_10_AF3_QuitarLibroDeLaLista()
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2, libroEditorial2 },
            };

            // Act
            InitialStepsForSubastarLibros_UIT();

            selectLibros.AnadirLibro(libroId1);
            selectLibros.AnadirLibro(libroId2);
            selectLibros.EliminarLibro(libroId1);
            selectLibros.PujarLibros();

            // Assert
            Assert.True(createSubasta.CheckListOfPujas(expectedLibros),
                "Error en la lista de pujas");
        }


        // ===== Esc-6: FA5, campos obligatorios sin rellenar =====
        [Theory]
        [InlineData("", apellidos, telefono, "PayPal", "El nombre es obligatorio.")]
        [InlineData(nombre, "", telefono, "PayPal", "Los apellidos son obligatorios.")]
        [InlineData(nombre, apellidos, "", "PayPal", "El teléfono es obligatorio.")]
        [InlineData(nombre, apellidos, telefono, "", "Debes seleccionar un método de pago.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_11_12_13_14_AF5_CamposObligatorios(string nombreCliente,
            string apellidosCliente, string telefonoCliente, string metodoPago,
            string expectedMensajeError)
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);

            // Act
            InitialStepsForSubastarLibros_UIT();

            selectLibros.AnadirLibro(libroId1);
            selectLibros.PujarLibros();

            createSubasta.RellenarDatosCliente(nombreCliente, apellidosCliente,
                telefonoCliente, metodoPago);
            createSubasta.RellenarPuja(libroId1, puja, "");
            createSubasta.ConfirmarSubasta();

            // Assert
            Assert.Equal(expectedMensajeError, createSubasta.GetErrores(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        // ===== Esc-7: FA2, puja incorrecta =====
        [Theory]
        [InlineData("0", "", "La puja por 'Cien años de soledad' debe ser como mínimo 1.")]
        [InlineData(puja, "Muy corta", "La descripción de 'Cien años de soledad' debe tener entre 20 y 100 caracteres.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_15_16_AF2_PujaIncorrecta(string precioPuja, string descripcionPuja,
            string expectedMensajeError)
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);

            // Act
            InitialStepsForSubastarLibros_UIT();

            selectLibros.AnadirLibro(libroId1);
            selectLibros.PujarLibros();

            createSubasta.RellenarDatosCliente(nombre, apellidos, telefono, "PayPal");
            createSubasta.RellenarDatosPayPal("600000000");
            createSubasta.RellenarPuja(libroId1, precioPuja, descripcionPuja);
            createSubasta.ConfirmarSubasta();

            // Assert
            Assert.Equal(expectedMensajeError, createSubasta.GetErrores(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        // ===== Esc-8: FA6, modificar la selección antes de confirmar =====
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_17_AF6_ModificarLibrosSinPerderDatos()
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2, libroEditorial2 },
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            SeleccionarLibrosYRellenarDatos(createSubasta, "PayPal");

            createSubasta.ModificarLibros();

            // Se quita el libro 1 de la lista y se vuelve al Create
            selectLibros.EliminarLibro(libroId1);
            selectLibros.PujarLibros();

            // Assert
            Assert.True(createSubasta.CheckListOfPujas(expectedLibros),
                "Error en la lista de pujas");

            Assert.True(createSubasta.CheckDatosCliente(nombre, apellidos, telefono, "PayPal"),
                "Se han perdido los datos introducidos por el cliente");

            Assert.Equal("Total: 5,00 €", createSubasta.GetPrecioTotal());
        }
    }
}

