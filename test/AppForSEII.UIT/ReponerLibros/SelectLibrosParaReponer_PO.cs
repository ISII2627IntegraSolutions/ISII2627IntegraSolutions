// PAGEOBJECT de la UI del Select del CU2 (/reposiciones/selectlibrosparareponer)
// Guarda cómo se localiza cada elemento (por su id) y las acciones que se pueden hacer en la página
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReponerLibros
{
    public class SelectLibrosParaReponer_PO : PageObject
    {
        // Localizadores: el id de cada elemento de SelectLibrosParaReponer.razor
        private By inputAutor = By.Id("autor");
        private By inputGenero = By.Id("genero");
        private By buttonBuscarLibros = By.Id("BuscarLibros");
        private By buttonLimpiarFiltros = By.Id("LimpiarFiltros");
        private By tablaLibros = By.Id("TablaLibros");
        private By mensajeNoHayLibros = By.Id("NoHayLibros");
        private By precioTotal = By.Id("PrecioTotal");
        private By buttonReponerLibros = By.Id("ReponerLibros");

        public SelectLibrosParaReponer_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // FA1: escribe los filtros y pulsa Buscar
        // MODIFICAR: si se añade un filtro en la página, se añade aquí su localizador y su parámetro
        public void BuscarLibros(string autor, string genero)
        {
            WaitForBeingVisible(inputAutor);

            _driver.FindElement(inputAutor).Clear();
            _driver.FindElement(inputAutor).SendKeys(autor);

            _driver.FindElement(inputGenero).Clear();
            _driver.FindElement(inputGenero).SendKeys(genero);

            WaitForBeingClickable(buttonBuscarLibros);
            _driver.FindElement(buttonBuscarLibros).Click();
            // Espera 2 segundos a que la tabla se recargue con la respuesta de la API
            System.Threading.Thread.Sleep(2000);
        }

        public void LimpiarFiltros()
        {
            WaitForBeingClickable(buttonLimpiarFiltros);
            _driver.FindElement(buttonLimpiarFiltros).Click();
        }

        // Paso 2: comprueba las filas de la tabla de libros (título, autor, género, fecha, precio)
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        // FA0: texto del aviso cuando no hay libros
        public string GetMensajeNoHayLibros()
        {
            WaitForBeingVisible(mensajeNoHayLibros);
            return _driver.FindElement(mensajeNoHayLibros).Text;
        }

        // Paso 3: pulsa Añadir en el libro con ese id
        public void AnadirLibro(int libroId)
        {
            By buttonAnadir = By.Id($"LibroReponer_{libroId}");
            WaitForBeingClickable(buttonAnadir);
            _driver.FindElement(buttonAnadir).Click();
        }

        // FA3: quita un libro del carrito (por su id)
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