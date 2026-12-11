// PAGEOBJECT de la UI del Select del CU1 Comprar libros (/compras/selectlibrosparacomprar)
// Página que representa: src/AppForSEII.Web/Components/Pages/Compras/SelectLibrosParaComprar.razor
// PageObject = clase que guarda cómo se localiza cada elemento de la página (por su id)
// y las acciones que se pueden hacer en ella (filtrar, añadir, eliminar, pulsar Comprar).
// Así las pruebas (CUComprarLibros_UIT.cs) no tocan el HTML directamente.
// Hereda de PageObject (carpeta Shared): de ahí salen _driver, _output, WaitForBeingVisible,
// WaitForBeingClickable y CheckBodyTable.
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ComprarLibros
{
    public class SelectLibrosParaComprar_PO : PageObject
    {
        // Localizadores: By.Id("x") = el elemento con id="x" en SelectLibrosParaComprar.razor
        // MODIFICAR: si en el examen cambias un id en la página, cámbialo también aquí.
        // MODIFICAR: si el examen añade un filtro nuevo (p. ej. editorial o título), añade aquí su
        // localizador con el mismo id que le pongas al <input> en la página.
        private By inputGenero = By.Id("genero");                 // filtro FA1: género (texto, coincidencia exacta en la API)
        private By inputPrecioMaximo = By.Id("precioMaximo");     // filtro FA1: precio máximo (número, la API devuelve precio <= este valor)
        private By buttonBuscarLibros = By.Id("BuscarLibros");    // botón Buscar: vuelve a llamar a la API con los filtros
        private By buttonLimpiarFiltros = By.Id("LimpiarFiltros");// botón Limpiar filtros: deja los filtros vacíos y recarga
        private By tablaLibros = By.Id("TablaLibros");            // tabla de libros disponibles (paso 2)
        private By buttonComprarLibros = By.Id("ComprarLibros");  // botón para pasar al Create (paso 4); desactivado si el carrito está vacío (FA2)
        private By precioTotal = By.Id("PrecioTotal");            // <h5> del carrito. OJO: su texto es "Total: 63,70 €" (lleva "Total: " delante)
        private By mensajeNoHayLibros = By.Id("NoHayLibros");     // aviso amarillo cuando la tabla queda vacía (FA0 o filtro sin resultados)

        // Constructor: recibe el navegador (driver) y la salida de la prueba, y se los pasa al padre
        public SelectLibrosParaComprar_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // FA1: escribe los dos filtros y pulsa Buscar.
        // Clear = borra lo que hubiera; SendKeys = escribe como si fuera el teclado; Click = pulsa.
        // Si pasas "" en un filtro, ese campo se queda vacío y la API no filtra por él.
        // MODIFICAR: si el examen pide filtrar por un solo campo sin tocar el otro, crea un método
        // nuevo que haga Clear + SendKeys solo de ese campo y luego pulse Buscar (como hizo Gaspar
        // con CambiarFiltroPrecioModelo en el examen del año pasado).
        public void BuscarLibros(string genero, string precioMaximo)
        {
            // Espera (máx. 30 s) a que el campo se vea, por si la página aún está cargando
            WaitForBeingVisible(inputGenero);

            _driver.FindElement(inputGenero).Clear();
            _driver.FindElement(inputGenero).SendKeys(genero);

            // El precio se escribe como texto ("10", "15"). Con decimales, el formato depende del
            // idioma del navegador (coma o punto); mejor usar números enteros en las pruebas.
            _driver.FindElement(inputPrecioMaximo).Clear();
            _driver.FindElement(inputPrecioMaximo).SendKeys(precioMaximo);

            // Al pulsar Buscar, el campo pierde el foco y el @bind de la página guarda el valor;
            // después se llama a BuscarLibros() de la página, que pide los libros a la API.
            WaitForBeingClickable(buttonBuscarLibros);
            _driver.FindElement(buttonBuscarLibros).Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            // (sin esta espera, la prueba podría leer la tabla de antes de filtrar)
            System.Threading.Thread.Sleep(2000);
        }

        // Pulsa Limpiar filtros. OJO: no espera a que la tabla se recargue; si después compruebas
        // la tabla, añade un Thread.Sleep(2000) como en BuscarLibros.
        public void LimpiarFiltros()
        {
            WaitForBeingClickable(buttonLimpiarFiltros);
            _driver.FindElement(buttonLimpiarFiltros).Click();
        }

        // Paso 2 / FA1: comprueba las filas de la tabla de libros disponibles.
        // Cada string[] es una fila, con las columnas EN ESTE ORDEN:
        //   Título, Precio ("19,95 €"), Fecha de lanzamiento ("30/05/1967"), Género, Editorial
        // CheckBodyTable (en PageObject) une las columnas con espacios y mira que la fila de la
        // página EMPIECE por ese texto. Por eso puedes dejar fuera las últimas columnas, pero no
        // saltarte una del medio. También exige el mismo número de filas.
        // La API devuelve los libros ordenados por título (OrderBy(l => l.Titulo) en LibroController).
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        // Paso 3: pulsa Añadir del libro con ese Id de la base de datos (no es la posición en la tabla).
        // El botón tiene id="LibroComprar_{Id}". Ids del SeedData: 1 = Cien años de soledad,
        // 7 = Veinte poemas de amor, 10 = La isla del tesoro.
        // Cada libro se añade con Cantidad = 2 (lo fija CompraStateContainer.AddLibroACompra),
        // así que el total del carrito es la suma de precio x 2.
        // Después de añadirlo, su botón Añadir queda desactivado (no se puede añadir dos veces).
        public void AnadirLibro(int libroId)
        {
            By buttonAnadir = By.Id($"LibroComprar_{libroId}");

            WaitForBeingClickable(buttonAnadir);
            _driver.FindElement(buttonAnadir).Click();
        }

        // FA3 desde el carrito de la página Select: pulsa Eliminar del libro con ese Id.
        // El botón tiene id="EliminarLibro_{Id}". El Create usa el mismo id para su botón Eliminar,
        // pero cada página tiene su propio PageObject.
        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");

            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        // FA2: devuelve true si el botón Comprar libros está activo.
        // Está desactivado mientras el carrito está vacío (disabled en la página).
        public bool CheckComprarLibrosEnabled()
        {
            WaitForBeingVisible(buttonComprarLibros);

            return _driver.FindElement(buttonComprarLibros).Enabled;
        }

        // Devuelve el texto del total del carrito. OJO: aquí sale "Total: 63,70 €", no "63,70 €".
        // MODIFICAR: si el examen pide comprobar el total en esta página, compara con
        // "Total: xx,xx €" o usa Contains("xx,xx €").
        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);

            return _driver.FindElement(precioTotal).Text;
        }

        // FA0 y filtro sin resultados: devuelve el texto del aviso amarillo.
        // Sin filtros  -> "No hay libros disponibles para comprar."
        // Con filtros  -> "No hay libros que cumplan los filtros seleccionados."
        public string GetMensajeNoHayLibros()
        {
            WaitForBeingVisible(mensajeNoHayLibros);

            return _driver.FindElement(mensajeNoHayLibros).Text;
        }

        // Paso 4: pulsa Comprar libros y la página navega a /compras/createcompra
        public void ComprarLibros()
        {
            WaitForBeingClickable(buttonComprarLibros);
            _driver.FindElement(buttonComprarLibros).Click();
        }
    }
}