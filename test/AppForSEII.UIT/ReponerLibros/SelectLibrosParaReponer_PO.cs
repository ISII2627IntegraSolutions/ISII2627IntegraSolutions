// PAGEOBJECT de la UI del Select del CU2 (/reposiciones/selectlibrosparareponer)
// PageObject = clase que representa una página: guarda cómo se localiza cada elemento (por su id)
// y las acciones que se pueden hacer en ella. Así las pruebas no tocan el HTML directamente
// Hereda de PageObject (carpeta Shared): de ahí salen _driver, _output, WaitForBeingVisible,
// WaitForBeingClickable y CheckBodyTable
// La usa: CUReponerLibros_UIT.cs
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReponerLibros
{
    public class SelectLibrosParaReponer_PO : PageObject
    {
        // Localizadores: By.Id("...") = buscar el elemento con ese id en SelectLibrosParaReponer.razor
        // MODIFICAR: si cambia un id en la página, hay que cambiarlo también aquí
        private By inputAutor = By.Id("autor");
        private By inputGenero = By.Id("genero");
        private By buttonBuscarLibros = By.Id("BuscarLibros");
        private By buttonLimpiarFiltros = By.Id("LimpiarFiltros");
        private By tablaLibros = By.Id("TablaLibros");
        private By mensajeNoHayLibros = By.Id("NoHayLibros");
        private By precioTotal = By.Id("PrecioTotal");
        private By buttonReponerLibros = By.Id("ReponerLibros");

        // Constructor: recibe el navegador (driver) y la salida de la prueba, y se los pasa al padre
        public SelectLibrosParaReponer_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // FA1: escribe los filtros y pulsa Buscar
        // Clear = borra lo que hubiera; SendKeys = escribe como si fuera el teclado; Click = pulsa
        // MODIFICAR: si se añade un filtro en la página, se añade aquí su localizador y su parámetro
        public void BuscarLibros(string autor, string genero)
        {
            // Espera (máx. 30 s) a que el campo se vea, por si la página aún está cargando
            WaitForBeingVisible(inputAutor);

            _driver.FindElement(inputAutor).Clear();
            _driver.FindElement(inputAutor).SendKeys(autor);

            _driver.FindElement(inputGenero).Clear();
            _driver.FindElement(inputGenero).SendKeys(genero);

            WaitForBeingClickable(buttonBuscarLibros);
            _driver.FindElement(buttonBuscarLibros).Click();
            // Espera 2 segundos a que la tabla se recargue con la respuesta de la API
            // (sin esto, la prueba podría leer la tabla de antes de filtrar)
            System.Threading.Thread.Sleep(2000);
        }

        public void LimpiarFiltros()
        {
            WaitForBeingClickable(buttonLimpiarFiltros);
            _driver.FindElement(buttonLimpiarFiltros).Click();
        }

        // Paso 2: comprueba las filas de la tabla de libros (título, autor, género, fecha, precio)
        // CheckBodyTable (de PageObject) compara cada fila de la tabla con cada string[] esperado
        // y devuelve true si todas empiezan igual (y escribe en la salida la que falle)
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        // FA0: texto del aviso cuando no hay libros (.Text = el texto que se ve en pantalla)
        public string GetMensajeNoHayLibros()
        {
            WaitForBeingVisible(mensajeNoHayLibros);
            return _driver.FindElement(mensajeNoHayLibros).Text;
        }

        // Paso 3: pulsa Añadir en el libro con ese id (botón LibroReponer_4, LibroReponer_6...)
        public void AnadirLibro(int libroId)
        {
            By buttonAnadir = By.Id($"LibroReponer_{libroId}");
            WaitForBeingClickable(buttonAnadir);
            _driver.FindElement(buttonAnadir).Click();
        }

        // FA3: quita un libro del carrito (botón EliminarLibro_4...)
        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");
            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        // Paso 3: texto del precio total del carrito (p. ej. "Total: 45,80 €")
        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);
            return _driver.FindElement(precioTotal).Text;
        }

        // FA2: el botón Reponer Libros solo está activo si hay libros en el carrito
        // .Enabled = false si el botón tiene disabled
        public bool CheckReponerLibrosEnabled()
        {
            WaitForBeingVisible(buttonReponerLibros);
            return _driver.FindElement(buttonReponerLibros).Enabled;
        }

        // Paso 4: pasa al formulario de la reposición
        public void ReponerLibros()
        {
            WaitForBeingClickable(buttonReponerLibros);
            _driver.FindElement(buttonReponerLibros).Click();
        }
    }
}