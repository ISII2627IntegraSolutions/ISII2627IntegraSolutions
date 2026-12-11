using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    // Page Object de la página Select del CU3 (SelectLibrosParaSubastar.razor)
    // Agrupa lo que una prueba puede hacer en esta página. Cada By.Id("...") es el id de un elemento de
    // SelectLibrosParaSubastar.razor: si un id cambia en la página, hay que cambiarlo también aquí
    // MODIFICAR: una acción nueva es un By con el id del elemento y un método que primero espere
    // (WaitForBeingVisible / WaitForBeingClickable) y después haga Click, SendKeys o lea su .Text
    public class SelectLibrosParaSubastar_PO : PageObject
    {
        private By inputTitulo = By.Id("titulo");
        private By inputEditorial = By.Id("editorial");
        private By buttonBuscarLibros = By.Id("BuscarLibros");
        private By buttonLimpiarFiltros = By.Id("LimpiarFiltros");
        private By tablaLibros = By.Id("TablaLibros");
        private By buttonPujarLibros = By.Id("PujarLibros");
        private By mensajeNoHayLibros = By.Id("NoHayLibros");

        public SelectLibrosParaSubastar_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // FA1: escribe los filtros y pulsa Buscar
        // Escribe siempre los dos filtros: pasar "" deja ese filtro vacío. Para cambiar uno sin tocar el otro
        // haría falta un método aparte que limpie y escriba solo ese input antes de pulsar Buscar
        public void BuscarLibros(string titulo, string editorial)
        {
             // Se espera a que termine la carga inicial de libros antes de filtrar
            WaitForBeingVisible(tablaLibros);
            WaitForBeingVisible(inputTitulo);

            _driver.FindElement(inputTitulo).Clear();
            _driver.FindElement(inputTitulo).SendKeys(titulo);

            _driver.FindElement(inputEditorial).Clear();
            _driver.FindElement(inputEditorial).SendKeys(editorial);

            WaitForBeingClickable(buttonBuscarLibros);
            _driver.FindElement(buttonBuscarLibros).Click();
            // Se espera a que la API devuelva los libros y se recargue la tabla
            System.Threading.Thread.Sleep(2000);
        }

        public void LimpiarFiltros()
        {
            WaitForBeingClickable(buttonLimpiarFiltros);
            _driver.FindElement(buttonLimpiarFiltros).Click();
        }

        // Compara fila a fila la tabla TablaLibros: cada string[] es una fila con sus columnas en el orden de la
        // página (título, editorial, autor, tipo de libro); basta con que la fila empiece por ese texto
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        // Paso 3: añade un libro a la lista de pujas
        public void AnadirLibro(int libroId)
        {
            By buttonAnadir = By.Id($"LibroSubastar_{libroId}");

            WaitForBeingClickable(buttonAnadir);
            _driver.FindElement(buttonAnadir).Click();
        }

        // FA3: quita un libro de la lista de pujas
        // Este botón está en la lista de pujas de la derecha, no en la tabla de libros
        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");

            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        // FA4: el botón Pujar solo está activo si hay libros en la lista
        public bool CheckPujarEnabled()
        {
            WaitForBeingVisible(buttonPujarLibros);

            return _driver.FindElement(buttonPujarLibros).Enabled;
        }

        // FA0 y FA1: aviso cuando no hay libros
        public string GetMensajeNoHayLibros()
        {
            WaitForBeingVisible(mensajeNoHayLibros);

            return _driver.FindElement(mensajeNoHayLibros).Text;
        }

        // Paso 4: pasa al Create
        public void PujarLibros()
        {
            WaitForBeingClickable(buttonPujarLibros);
            _driver.FindElement(buttonPujarLibros).Click();
        }
    }
}