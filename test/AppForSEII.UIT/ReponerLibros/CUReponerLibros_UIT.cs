// PRUEBAS FUNCIONALES del CU2 Reponer libros (Selenium)
// Cada método automatiza uno o varios casos del documento "TC - Reponer Libros" (UC2_xx)
// Abren Chrome, hacen lo que haría el usuario (usando los PageObjects) y comprueban el resultado
// Antes de ejecutarlas: API y Web en marcha y el stock como en el SeedData
// (ejecutar ComprarLibros/Rellenar Stock.sql: deja It, Sapiens y Diez negritos con stock 0)
// Estructura de cada prueba: Arrange (preparar datos esperados), Act (usar la web) y Assert (comprobar)
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReponerLibros
{
    // Hereda de UC_UIT (carpeta Shared): abre Chrome antes de cada prueba y lo cierra al acabar,
    // y da _driver, _output, _URI, Initial_step_opening_the_web_page y Perform_login
    public class CUReponerLibros_UIT : UC_UIT
    {
        // PageObject del Select, que usan todas las pruebas (los otros dos se crean en cada prueba)
        private SelectLibrosParaReponer_PO selectLibros;

        // Libros con stock 0 del SeedData (Id, título, autor, género, fecha, precio de reposición)
        // const = valor fijo; así se pueden usar dentro de [InlineData]
        // Los precios van como texto, tal como se ven en pantalla (con coma y €)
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

        // Datos válidos del usuario (DV en el documento de casos de prueba)
        private const string nombre = "Elena";
        private const string primerApellido = "Navarro";
        private const string segundoApellido = "Martínez";
        private const string telefono = "600000000";
        private const string comentario = "Reposición urgente para la campaña de Navidad";

        // Constructor: se ejecuta antes de CADA prueba (por eso se abre un Chrome por prueba)
        public CUReponerLibros_UIT(ITestOutputHelper output)
            : base(output)
        {
            // Abre la web en la URL de _URI (http://localhost:5174/)
            Initial_step_opening_the_web_page();

            selectLibros = new SelectLibrosParaReponer_PO(_driver, _output);
        }

        // Precondición del CU2: el usuario debe estar conectado como Admin (elena es la administradora del SeedData)
        private void Precondition_perform_login()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        // Paso 1: el usuario selecciona Reponer libros en el menú principal
        private void InitialStepsForReponerLibros_UIT()
        {
            Precondition_perform_login();

            // Espera a que la página termine de cargar después del login (que no quede ningún "cargando")
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            Thread.Sleep(1000);

            // Pulsa el enlace "Reponer libros" del NavMenu (su id es CreateReposicion)
            selectLibros.WaitForBeingClickable(By.Id("CreateReposicion"));
            _driver.FindElement(By.Id("CreateReposicion")).Click();
        }

        // [Fact] = prueba única, sin casos distintos
        // [Trait] = etiqueta para agrupar las pruebas funcionales en el panel de Testing
        // UC2_01: flujo básico completo; al acabar Diez negritos ya tiene stock (hay que volver a ejecutar el script)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_01_FB_Reposicion()
        {
            // Arrange: lo que debería salir en el recibo
            var createReposicion = new CreateReposicion_PO(_driver, _output);
            var detailsReposicion = new DetailsReposicion_PO(_driver, _output);

            // Cada string[] es una fila de la tabla, en el mismo orden que las columnas
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo3, libroAutor3, "3", libroPrecio3 }
            };

            string fechaReposicion = DateTime.Today.ToString("dd/MM/yyyy");
            // 3 x 10,50
            string precioTotal = "31,50 €";

            // Act: pasos 1 a 6 del caso de uso
            InitialStepsForReponerLibros_UIT();

            selectLibros.AnadirLibro(libroId3);
            selectLibros.ReponerLibros();

            createReposicion.RellenarDatosUsuario(nombre, primerApellido, segundoApellido, telefono, "PayPal");
            createReposicion.RellenarDatosPayPal("698765432");
            createReposicion.RellenarComentario(comentario);
            createReposicion.ModificarCantidad(libroId3, "3");
            createReposicion.ConfirmarReposicion();

            // Assert: paso 7, el recibo (el texto del final se enseña si la comprobación falla)
            Assert.True(detailsReposicion.CheckDatosUsuario($"{nombre} {primerApellido} {segundoApellido}", telefono),
                "Error en los datos del usuario");

            Assert.True(detailsReposicion.CheckDatosReposicion(fechaReposicion, "PayPal", comentario, precioTotal),
                "Error en los datos de la reposición");

            Assert.True(detailsReposicion.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros repuestos");
        }

        // UC2_02 (FA0): Skip = la prueba no se ejecuta, porque necesita que todos los libros tengan stock
        // Para ejecutarla: Stock sin ceros.sql, cambiar el [Fact(Skip...)] por el [Fact] comentado y, al acabar, Rellenar Stock.sql
        [Fact(Skip = "Primero hay que poner stock a todos los libros con ReponerLibros/Stock sin ceros.sql")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_02_AF0_NoHayLibrosParaReponer()
        {
            // Arrange
            var expectedMensaje = "No hay libros que necesiten reposición.";

            // Act
            InitialStepsForReponerLibros_UIT();

            // Assert: Assert.Equal(esperado, real)
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }

        // UC2_03, UC2_04 y UC2_05 (FA1): [Theory] = la misma prueba se repite con cada [InlineData]
        // Cada InlineData: (libro esperado: título, autor, género, fecha, precio, filtro autor, filtro género)
        // MODIFICAR: si en el examen añades un filtro, añade su parámetro aquí y un InlineData que lo use
        [Theory]
        [InlineData(libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1, "Stephen", "")]
        [InlineData(libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2, "", "Historia")]
        [InlineData(libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2, "Yuval", "Historia")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_03_04_05_AF1_FiltrarPorAutorYGenero(string titulo, string autor, string genero,
            string fecha, string precio, string filtroAutor, string filtroGenero)
        {
            // Arrange: solo debe salir ese libro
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

        // UC2_06 (FA1 + FA0): filtros que no coinciden con ningún libro
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_06_AF1_FiltroSinCoincidencias()
        {
            // Arrange
            var expectedMensaje = "No hay libros que cumplan los filtros seleccionados.";

            // Act: Stephen King no tiene libros de Historia
            InitialStepsForReponerLibros_UIT();
            selectLibros.BuscarLibros("Stephen", "Historia");

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }

        // UC2_07 (FA2): sin libros en el carrito no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_07_AF2_BotonReponerDesactivado()
        {
            // Act
            InitialStepsForReponerLibros_UIT();

            // Assert: Assert.False = la condición tiene que ser false
            Assert.False(selectLibros.CheckReponerLibrosEnabled(),
                "El botón Reponer Libros debería estar desactivado sin libros seleccionados");
        }

        // UC2_08 (paso 3): el total del carrito se calcula bien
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

        // UC2_09 (FA3): eliminar un libro en el Create actualiza la lista y el total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_09_AF3_EliminarLibroDelCarrito()
        {
            // Arrange
            var createReposicion = new CreateReposicion_PO(_driver, _output);

            // En el Create la tabla tiene título, autor y precio (la cantidad está en un input y no sale en el texto)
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

        // UC2_10 a UC2_18 (FA4): si falta un dato obligatorio o no es válido, se notifica y se vuelve al paso 5
        // Cada InlineData cambia un solo dato respecto a los datos válidos, para comprobar su mensaje exacto
        // Orden: nombre, primer apellido, segundo apellido, teléfono, método de pago, dato del pago, comentario, cantidad, error esperado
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

            // Act: se elige Sapiens y se rellena el formulario con los datos del InlineData
            InitialStepsForReponerLibros_UIT();
            selectLibros.AnadirLibro(libroId2);
            selectLibros.ReponerLibros();

            createReposicion.RellenarDatosUsuario(nombreUsuario, primerApellidoUsuario, segundoApellidoUsuario,
                telefonoUsuario, metodoPago);

            // Según el método de pago se rellena su campo (si es "" no se rellena ninguno)
            if (metodoPago == "PayPal")
                createReposicion.RellenarDatosPayPal(datoPago);
            else if (metodoPago == "GooglePay")
                createReposicion.RellenarDatosGooglePay(datoPago);

            createReposicion.RellenarComentario(comentarioReposicion);
            createReposicion.ModificarCantidad(libroId2, cantidad);
            createReposicion.ConfirmarReposicion();

            // Assert: Assert.Contains = el texto de los errores contiene el mensaje esperado
            Assert.Contains(expectedError, createReposicion.GetErroresValidacion());
        }

        // UC2_19 (FA5): volver a "Modificar libros" no borra los datos ya escritos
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

            // Assert: la lista cambia, pero los datos del usuario siguen ahí (están en el StateContainer)
            Assert.True(createReposicion.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");

            Assert.True(createReposicion.CheckDatosUsuario(nombre, primerApellido, segundoApellido, telefono, "PayPal"),
                "Se han perdido los datos introducidos por el usuario");

            Assert.Equal("Total: 45,80 €", createReposicion.GetPrecioTotal());
        }
    }
}