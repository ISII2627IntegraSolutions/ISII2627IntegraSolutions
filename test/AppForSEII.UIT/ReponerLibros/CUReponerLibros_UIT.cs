// PRUEBAS FUNCIONALES del CU2 Reponer libros (Selenium)
// Cada método automatiza uno o varios casos del documento "TC - Reponer Libros" (UC2_xx)
// Antes de ejecutarlas: API y Web en marcha y el stock como en el SeedData
// (ejecutar ComprarLibros/Rellenar Stock.sql: deja It, Sapiens y Diez negritos con stock 0)
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReponerLibros
{
    public class CUReponerLibros_UIT : UC_UIT
    {
        private SelectLibrosParaReponer_PO selectLibros;

        // Libros con stock 0 del SeedData (Id, título, autor, género, fecha, precio de reposición)
        private const int libroId1 = 4;
        private const string libroTitulo1 = "It";
        private const string libroAutor1 = "Stephen King";
        private const string libroGenero1 = "Terror";
        private const string libroFecha1 = "15/09/1986";
        private const string libroPrecio1 = "18,00 €";

        private const int libroId2 = 6;
        private const string libroTitulo2 = "Sapiens";
        private const string libroAutor2 = "Yuval Noah Harari";
        private const string libroGenero2 = "Historia";
        private const string libroFecha2 = "01/01/2011";
        private const string libroPrecio2 = "22,90 €";

        private const int libroId3 = 9;
        private const string libroTitulo3 = "Diez negritos";
        private const string libroAutor3 = "Agatha Christie";
        private const string libroPrecio3 = "10,50 €";

        // Datos válidos del usuario (DV)
        private const string nombre = "Elena";
        private const string primerApellido = "Navarro";
        private const string segundoApellido = "Martínez";
        private const string telefono = "600000000";
        private const string comentario = "Reposición urgente para la campaña de Navidad";

        public CUReponerLibros_UIT(ITestOutputHelper output)
            : base(output)
        {
            Initial_step_opening_the_web_page();

            selectLibros = new SelectLibrosParaReponer_PO(_driver, _output);
        }

        // Precondición del CU2: el usuario debe estar conectado como Admin
        private void Precondition_perform_login()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        // Paso 1: el usuario selecciona Reponer libros en el menú principal
        private void InitialStepsForReponerLibros_UIT()
        {
            Precondition_perform_login();

            // Espera a que la página termine de cargar después del login
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            Thread.Sleep(1000);

            selectLibros.WaitForBeingClickable(By.Id("CreateReposicion"));
            _driver.FindElement(By.Id("CreateReposicion")).Click();
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_01_FB_Reposicion()
        {
            // Arrange
            var createReposicion = new CreateReposicion_PO(_driver, _output);
            var detailsReposicion = new DetailsReposicion_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo3, libroAutor3, "3", libroPrecio3 }
            };

            string fechaReposicion = DateTime.Today.ToString("dd/MM/yyyy");
            string precioTotal = "31,50 €";

            // Act
            InitialStepsForReponerLibros_UIT();

            selectLibros.AnadirLibro(libroId3);
            selectLibros.ReponerLibros();

            createReposicion.RellenarDatosUsuario(nombre, primerApellido, segundoApellido, telefono, "PayPal");
            createReposicion.RellenarDatosPayPal("698765432");
            createReposicion.RellenarComentario(comentario);
            createReposicion.ModificarCantidad(libroId3, "3");
            createReposicion.ConfirmarReposicion();

            // Assert
            Assert.True(detailsReposicion.CheckDatosUsuario($"{nombre} {primerApellido} {segundoApellido}", telefono),
                "Error en los datos del usuario");

            Assert.True(detailsReposicion.CheckDatosReposicion(fechaReposicion, "PayPal", comentario, precioTotal),
                "Error en los datos de la reposición");

            Assert.True(detailsReposicion.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros repuestos");
        }

        [Fact(Skip = "Primero hay que poner stock a todos los libros con ReponerLibros/Stock sin ceros.sql")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_02_AF0_NoHayLibrosParaReponer()
        {
            // Arrange
            var expectedMensaje = "No hay libros que necesiten reposición.";

            // Act
            InitialStepsForReponerLibros_UIT();

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }

        [Theory]
        [InlineData(libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1, "Stephen", "")]
        [InlineData(libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2, "", "Historia")]
        [InlineData(libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2, "Yuval", "Historia")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_03_04_05_AF1_FiltrarPorAutorYGenero(string titulo, string autor, string genero,
            string fecha, string precio, string filtroAutor, string filtroGenero)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, autor, genero, fecha, precio }
            };

            // Act
            InitialStepsForReponerLibros_UIT();
            selectLibros.BuscarLibros(filtroAutor, filtroGenero);

            // Assert
            Assert.True(selectLibros.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros filtrados");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_06_AF1_FiltroSinCoincidencias()
        {
            // Arrange
            var expectedMensaje = "No hay libros que cumplan los filtros seleccionados.";

            // Act
            InitialStepsForReponerLibros_UIT();
            selectLibros.BuscarLibros("Stephen", "Historia");

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_07_AF2_BotonReponerDesactivado()
        {
            // Act
            InitialStepsForReponerLibros_UIT();

            // Assert
            Assert.False(selectLibros.CheckReponerLibrosEnabled(),
                "El botón Reponer Libros debería estar desactivado sin libros seleccionados");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_08_FB_PrecioTotalDelCarrito()
        {
            // Act: cada libro entra en el carrito con cantidad 2
            InitialStepsForReponerLibros_UIT();
            selectLibros.AnadirLibro(libroId1);
            selectLibros.AnadirLibro(libroId2);

            // Assert: 2 x 18,00 + 2 x 22,90 = 81,80
            Assert.Equal("Total: 81,80 €", selectLibros.GetPrecioTotal());
            Assert.True(selectLibros.CheckReponerLibrosEnabled(),
                "El botón Reponer Libros debería estar activo con libros seleccionados");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_09_AF3_EliminarLibroDelCarrito()
        {
            // Arrange
            var createReposicion = new CreateReposicion_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2, libroPrecio2 }
            };

            // Act
            InitialStepsForReponerLibros_UIT();
            selectLibros.AnadirLibro(libroId1);
            selectLibros.AnadirLibro(libroId2);
            selectLibros.ReponerLibros();

            createReposicion.EliminarLibro(libroId1);

            // Assert: queda solo Sapiens con cantidad 2 (2 x 22,90)
            Assert.True(createReposicion.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");
            Assert.Equal("Total: 45,80 €", createReposicion.GetPrecioTotal());
        }

        // FA4: si falta un dato obligatorio o no es válido, se notifica y se vuelve al paso 5
        // MODIFICAR: si en el examen añades una validación al formulario, añade aquí un InlineData con su mensaje
        [Theory]
        [InlineData("", primerApellido, segundoApellido, telefono, "PayPal", "698765432", "", "2", "El nombre es obligatorio.")]
        [InlineData(nombre, "", segundoApellido, telefono, "PayPal", "698765432", "", "2", "El primer apellido es obligatorio.")]
        [InlineData(nombre, primerApellido, "", telefono, "PayPal", "698765432", "", "2", "El segundo apellido es obligatorio.")]
        [InlineData(nombre, primerApellido, segundoApellido, "", "PayPal", "698765432", "", "2", "El teléfono es obligatorio.")]
        [InlineData(nombre, primerApellido, segundoApellido, telefono, "", "", "", "2", "Debes seleccionar un método de pago.")]
        [InlineData(nombre, primerApellido, segundoApellido, telefono, "PayPal", "", "", "2", "Debes introducir el teléfono de PayPal.")]
        [InlineData(nombre, primerApellido, segundoApellido, telefono, "GooglePay", "", "", "2", "Debes introducir el correo de GooglePay.")]
        [InlineData(nombre, primerApellido, segundoApellido, telefono, "PayPal", "698765432", "Muy corto", "2", "El comentario debe tener entre 20 y 100 caracteres.")]
        [InlineData(nombre, primerApellido, segundoApellido, telefono, "PayPal", "698765432", "", "1", "La cantidad de 'Sapiens' debe ser mayor que 1.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_10_a_18_AF4_ErroresEnLosDatos(string nombreUsuario, string primerApellidoUsuario,
            string segundoApellidoUsuario, string telefonoUsuario, string metodoPago, string datoPago,
            string comentarioReposicion, string cantidad, string expectedError)
        {
            // Arrange
            var createReposicion = new CreateReposicion_PO(_driver, _output);

            // Act
            InitialStepsForReponerLibros_UIT();
            selectLibros.AnadirLibro(libroId2);
            selectLibros.ReponerLibros();

            createReposicion.RellenarDatosUsuario(nombreUsuario, primerApellidoUsuario, segundoApellidoUsuario,
                telefonoUsuario, metodoPago);

            if (metodoPago == "PayPal")
                createReposicion.RellenarDatosPayPal(datoPago);
            else if (metodoPago == "GooglePay")
                createReposicion.RellenarDatosGooglePay(datoPago);

            createReposicion.RellenarComentario(comentarioReposicion);
            createReposicion.ModificarCantidad(libroId2, cantidad);
            createReposicion.ConfirmarReposicion();

            // Assert
            Assert.Contains(expectedError, createReposicion.GetErroresValidacion());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_19_AF5_ModificarLibrosSinPerderDatos()
        {
            // Arrange
            var createReposicion = new CreateReposicion_PO(_driver, _output);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2, libroPrecio2 }
            };

            // Act
            InitialStepsForReponerLibros_UIT();
            selectLibros.AnadirLibro(libroId1);
            selectLibros.AnadirLibro(libroId2);
            selectLibros.ReponerLibros();

            createReposicion.RellenarDatosUsuario(nombre, primerApellido, segundoApellido, telefono, "PayPal");
            createReposicion.ModificarLibros();

            // De vuelta en el paso 2: se quita It del carrito y se continúa
            selectLibros.EliminarLibro(libroId1);
            selectLibros.ReponerLibros();

            // Assert
            Assert.True(createReposicion.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");

            Assert.True(createReposicion.CheckDatosUsuario(nombre, primerApellido, segundoApellido, telefono, "PayPal"),
                "Se han perdido los datos introducidos por el usuario");

            Assert.Equal("Total: 45,80 €", createReposicion.GetPrecioTotal());
        }
    }
}