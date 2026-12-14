// PRUEBAS FUNCIONALES (Selenium + xUnit) del CU1 Comprar libros
// Cada método con [Fact] o [Theory] es una prueba que abre Chrome y recorre la aplicación como
// lo haría un usuario. Usa tres PageObjects, uno por página del CU:
//   SelectLibrosParaComprar_PO -> pasos 1-4, FA0, FA1, FA2 (y quitar del carrito desde el Select)
//   CreateCompra_PO            -> pasos 5-6, FA3, FA4, FA5
//   DetailCompra_PO            -> paso 7
// Hereda de UC_UIT (carpeta Shared): abre el navegador, da _driver, _URI (http://localhost:5174/)
// y Perform_login. Al acabar cada prueba, Dispose() cierra el navegador.
// IMPORTANTE: antes de ejecutar, la API y la Web tienen que estar arrancadas, y la base de datos
// con los datos del SeedData (los precios y los ids de los libros de abajo salen de ahí).
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit;
using Xunit.Abstractions;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CUComprarLibros_UIT : UC_UIT
    {
        // El PageObject del Select se crea en el constructor porque todas las pruebas empiezan ahí.
        // Los del Create y el Detail se crean dentro de cada prueba que los necesita.
        private SelectLibrosParaComprar_PO selectLibros;

        // Datos de los libros del SeedData que usan las pruebas.
        // El precio va con coma y " €" porque así lo pinta la página (ToString("F2") + " €").
        // Libro con Id = 1 en la base de datos
        private const string libroTitulo1 = "Cien años de soledad";
        private const string libroGenero1 = "Novela";
        private const string libroEditorial1 = "Alfaguara";
        private const string libroPrecio1 = "19,95 €";
        private const string libroFecha1 = "30/05/1967";

        // Libro con Id = 10 en la base de datos
        private const string libroTitulo2 = "La isla del tesoro";
        private const string libroGenero2 = "Aventura";
        private const string libroEditorial2 = "Tusquets";
        private const string libroPrecio2 = "11,90 €";
        private const string libroFecha2 = "14/11/1883";

        // Libro con Id = 7 en la base de datos (solo se usa en el filtrado)
        private const string libroTitulo3 = "Veinte poemas de amor";
        private const string libroGenero3 = "Poesía";
        private const string libroEditorial3 = "Siruela";
        private const string libroPrecio3 = "9,95 €";
        private const string libroFecha3 = "01/06/1924";

        // Datos del comprador que se escriben en el Create (paso 6)
        // MODIFICAR: si el examen da otros datos de comprador, cámbialos aquí y valen para todas las pruebas.
        private const string nombre = "Pedro";
        private const string apellidos = "García López";
        private const string direccion = "Calle Mayor 15";
        private const string telefono = "600000000";

        // Constructor: xUnit lo ejecuta ANTES DE CADA prueba (cada prueba abre su propio navegador).
        // base(output) llama al constructor de UC_UIT, que abre Chrome.
        public CUComprarLibros_UIT(ITestOutputHelper output)
       : base(output)
        {
            // Abre la página principal de la Web
            Initial_step_opening_the_web_page();

            selectLibros = new SelectLibrosParaComprar_PO(
                _driver, _output);
        }

       // Precondición del CU: estar conectado. Inicia sesión con un usuario del SeedData.
       private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }


        // Pasos comunes al principio de todas las pruebas: login y paso 1 del CU
        // (pulsar la opción del menú que lleva al Select).
        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();

            // spinner/loader gone
            //Wait for the page to finish changing,
            // Espera hasta 30 s a que desaparezca cualquier indicador de carga tras el login
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            // Espera fija de 1 s más, para que el menú esté listo
            Thread.Sleep(2000);

            // Paso 1: pulsa el enlace del menú con id="CreateCompra" (NavMenu.razor),
            // que lleva a /compras/selectlibrosparacomprar
            selectLibros.WaitForBeingClickable(By.Id("CreateCompra"));
            _driver.FindElement(By.Id("CreateCompra")).Click();
        }

        // FLUJO BÁSICO (pasos 1-7), una vez por cada método de pago.
        // [Theory] + [InlineData] = la misma prueba se ejecuta una vez por cada fila de InlineData;
        // los valores de cada fila llegan como parámetros (metodoPago, codigoDescuento).
        // El tercer caso prueba además el código de descuento opcional ("LIBROS10").
        [Theory]
        [InlineData("Visa", "")]
        [InlineData("GooglePay", "")]
        [InlineData("PayPal", "LIBROS10")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_01_02_03_FB_Compra(string metodoPago, string codigoDescuento)
        {
            // Arrange: se preparan los PageObjects y lo que se espera ver al final
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);

            // Filas esperadas en la tabla del Detail: Título, Género, Editorial, Precio, Cantidad.
            // La cantidad es "2" porque CompraStateContainer añade cada libro con Cantidad = 2.
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "2" },
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2, "2" }
            };

            // La compra se guarda con la fecha de hoy
            string fechaCompra = DateTime.Today.ToString("dd/MM/yyyy");
            // Total = (19,95 + 11,90) x 2 = 63,70
            // MODIFICAR: si cambias los libros o las cantidades, recalcula este total a mano.
            string precioTotal = "63,70 €";

            // Act: lo que hace el usuario
            InitialStepsForComprarLibros_UIT();

            // Paso 3: añade los libros con Id 1 y 10 al carrito. Paso 4: pulsa Comprar libros.
            selectLibros.AnadirLibro(1);
            selectLibros.AnadirLibro(10);
            selectLibros.ComprarLibros();

            // Paso 6: datos del comprador
            createCompra.RellenarDatosComprador(nombre, apellidos, direccion,
                telefono, metodoPago, codigoDescuento);

            // Datos extra según el método de pago (son los campos que aparecen al elegirlo)
            if (metodoPago == "Visa")
            {
                // Número de tarjeta de prueba válido y caducidad dentro de 2 años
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

            // Confirmar compra abre el diálogo; GuardarCompra pulsa OK y se hace el POST a la API
            createCompra.ConfirmarCompra();
            createCompra.GuardarCompra();

            // Assert: paso 7, se comprueba todo lo que muestra el Detail.
            // Cada Assert.True lleva un mensaje que sale en el Explorador de pruebas si falla.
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


        // FA0: no hay libros disponibles (todos con stock 0).
        // Está desactivada con Skip porque necesita cambiar la base de datos antes
        // (script "Rellenar Stock.sql" de esta carpeta). Para ejecutarla: pon el stock a 0,
        // comenta la línea del Skip y quita las // de [Fact].
        [Fact(Skip = "Primero hay que poner a 0 el stock de todos los libros en la base de datos")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_04_AF0_NoHayLibrosDisponibles()
        {
            // Arrange: mensaje que pinta la página cuando la lista viene vacía y no hay filtros
            var expectedMensaje = "No hay libros disponibles para comprar.";

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }


        // FA1: filtrar por género y/o precio máximo. Tres casos:
        //   1) solo género "Novela"            -> sale solo Cien años de soledad
        //   2) solo precio máximo "10"         -> sale solo Veinte poemas de amor (9,95)
        //   3) género "Aventura" y precio "15" -> sale solo La isla del tesoro (11,90)
        // Los 5 primeros parámetros son la fila esperada; los 2 últimos, lo que se escribe en los filtros.
        // MODIFICAR: para probar otra combinación de filtros, añade otra línea [InlineData(...)]
        // con un resultado que hayas comprobado en el SeedData (cuidado: debe salir 1 sola fila,
        // o tendrás que añadir más filas a expectedLibros).
        [Theory]
        [InlineData(libroTitulo1, libroPrecio1, libroFecha1, libroGenero1, libroEditorial1, libroGenero1, "")]
        [InlineData(libroTitulo3, libroPrecio3, libroFecha3, libroGenero3, libroEditorial3, "", "10")]
        [InlineData(libroTitulo2, libroPrecio2, libroFecha2, libroGenero2, libroEditorial2, libroGenero2, "15")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_05_06_07_AF1_FiltrarPorGeneroYPrecio(string titulo, string precio,
            string fecha, string genero, string editorial,
            string filtroGenero, string filtroPrecio)
        {
            // Arrange: fila esperada en la tabla del Select. Orden de columnas de esa tabla:
            // Título, Precio, Fecha, Género, Editorial (distinto del Create y del Detail).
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


        // FA1: filtro sin resultados -> la página muestra el aviso de que nada cumple los filtros
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_08_AF1_FiltroSinCoincidencias()
        {
            // Arrange
            var expectedMensaje = "No hay libros que cumplan los filtros seleccionados.";

            // Act: un género que no existe en el SeedData
            InitialStepsForComprarLibros_UIT();

            selectLibros.BuscarLibros("Inexistente", "");

            // Assert
            Assert.Equal(expectedMensaje, selectLibros.GetMensajeNoHayLibros());
        }


        // FA2: sin libros en el carrito, el botón Comprar libros está desactivado
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_09_AF2_BotonComprarDesactivado()
        {
            // Arrange

            // Act: solo se entra en la página, no se añade nada
            InitialStepsForComprarLibros_UIT();

            // Assert: Assert.False porque se espera que Enabled sea false
            Assert.False(selectLibros.CheckComprarLibrosEnabled(),
                "El botón Comprar libros debería estar desactivado");
        }


        // FA3: en el Create, eliminar un libro del carrito y comprobar que el total se recalcula
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_AF3_EliminarLibroDelCarrito()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Fila esperada en la tabla del Create: Título, Género, Editorial, Precio
            // (sin cantidad, porque es un input y no sale en el texto de la fila)
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2 },
            };

            // Act: añade los libros 1 y 10, pasa al Create y allí elimina el 1
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.AnadirLibro(10);
            selectLibros.ComprarLibros();

            createCompra.EliminarLibro(1);

            // Assert: solo queda La isla del tesoro y el total es 11,90 x 2 = 23,80
            Assert.True(createCompra.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");

            Assert.Equal("23,80 €", createCompra.GetPrecioTotal());
        }


        // FA4: datos obligatorios vacíos o inválidos. Un caso por cada campo.
        // Cada [InlineData] deja vacío (o mal) un campo y da el mensaje que debe salir en el
        // ValidationSummary. Los mensajes están en inglés porque son los de las DataAnnotations
        // del cliente generado (AppForSEIIAPIClient.cs).
        // MODIFICAR: si el examen añade un campo obligatorio, añade una línea [InlineData] que lo
        // deje vacío, con su mensaje "The <Campo> field is required.", y un parámetro más en el método.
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

            // Act: un libro al carrito, al Create, rellenar con el dato mal y pulsar Confirmar
            InitialStepsForComprarLibros_UIT();

            selectLibros.AnadirLibro(1);
            selectLibros.ComprarLibros();

            createCompra.RellenarDatosComprador(nombreComprador, apellidosComprador,
                direccionComprador, telefonoComprador, metodoPago, codigoDescuento);
            createCompra.ConfirmarCompra();

            // Assert: Assert.Equal compara el texto completo del ValidationSummary.
            // ignoreCase = no distingue mayúsculas; ignoreLineEndingDifferences = da igual \r\n o \n.
            // Si saliera más de un error a la vez, el texto tendría varias líneas y no coincidiría.
            Assert.Equal(expectedMensajeError, createCompra.GetErroresValidacion(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        // FA4: cantidad inválida. La mínima es 2; con 1 sale el error del Range del DTO.
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_16_AF4_CantidadInvalida()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);
            var expectedMensajeError = "The field Cantidad must be between 2 and 2147483647.";

            // Act: datos correctos, pero la cantidad del libro 1 a "1"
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


        // FA5: desde el Create, volver al Select, cambiar el carrito y volver al Create
        // sin perder los datos que ya se habían escrito.
        // Funciona porque los datos se guardan en CompraStateContainer (servicio Scoped de la Web),
        // que sigue vivo al cambiar de página.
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

            // Escribe los datos y vuelve al Select con "Modificar libros seleccionados"
            createCompra.RellenarDatosComprador(nombre, apellidos, direccion, telefono, "PayPal", "");
            createCompra.ModificarLibros();

            //we remove libro 1 from the cart
            // Aquí se usa el botón Eliminar del carrito del Select (no el del Create)
            selectLibros.EliminarLibro(1);
            selectLibros.ComprarLibros();

            // Assert: la tabla tiene solo el libro 10, los datos siguen ahí y el total es 23,80
            Assert.True(createCompra.CheckListOfLibros(expectedLibros),
                "Error en la lista de libros seleccionados");

            Assert.True(createCompra.CheckDatosComprador(nombre, apellidos, direccion,
                telefono, "PayPal", ""),
                "Se han perdido los datos introducidos por el comprador");

            Assert.Equal("23,80 €", createCompra.GetPrecioTotal());
        }

         [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC19_BF_AF1_AF1_AF3()
        {
             // Arrange: se preparan los PageObjects y lo que se espera ver al final
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);


            var expectedLibrosDetail = new List<string[]>
            {
                new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroPrecio3}

            };

             // La compra se guarda con la fecha de hoy
            string fechaCompra = DateTime.Today.ToString("dd/MM/yyyy");

            // Act
            InitialStepsForComprarLibros_UIT();

            selectLibros.BuscarLibros(libroGenero1, "");
            selectLibros.AnadirLibro(1);
            selectLibros.BuscarLibros("", "10");
            selectLibros.AnadirLibro(7);

            createCompra.EliminarLibro(1);

            selectLibros.ComprarLibros();

             createCompra.RellenarDatosComprador(nombre, apellidos, direccion,
                telefono, "PayPal" , "");
        
            createCompra.RellenarDatosPayPal("600000000");

            // Confirmar compra abre el diálogo; GuardarCompra pulsa OK y se hace el POST a la API
            createCompra.ConfirmarCompra();
            createCompra.GuardarCompra();
            
            //Asserts


             Assert.True(detailCompra.CheckDatosComprador(nombre + " " + apellidos,
                direccion, telefono),
                "Error en los datos del comprador");


            Assert.True(detailCompra.CheckCodigoDescuento(""),
                "Error en el código de descuento");

            Assert.True(detailCompra.CheckListOfLibros(expectedLibrosDetail),
                "Error en la lista de libros comprados");

        }


    }
}