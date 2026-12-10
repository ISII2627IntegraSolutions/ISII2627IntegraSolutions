
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ComprarLibros
{
    public class SelectLibrosParaComprar_PO : PageObject
    {
        private By inputGenero = By.Id("genero");
        private By inputPrecioMaximo = By.Id("precioMaximo");
        private By buttonBuscarLibros = By.Id("BuscarLibros");
        private By buttonLimpiarFiltros = By.Id("LimpiarFiltros");
        private By tablaLibros = By.Id("TablaLibros");
        private By buttonComprarLibros = By.Id("ComprarLibros");
        private By precioTotal = By.Id("PrecioTotal");
        private By mensajeNoHayLibros = By.Id("NoHayLibros");

        public SelectLibrosParaComprar_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void BuscarLibros(string genero, string precioMaximo)
        {
            WaitForBeingVisible(inputGenero);

            _driver.FindElement(inputGenero).Clear();
            _driver.FindElement(inputGenero).SendKeys(genero);

            _driver.FindElement(inputPrecioMaximo).Clear();
            _driver.FindElement(inputPrecioMaximo).SendKeys(precioMaximo);

            WaitForBeingClickable(buttonBuscarLibros);
            _driver.FindElement(buttonBuscarLibros).Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);
        }

        public void LimpiarFiltros()
        {
            WaitForBeingClickable(buttonLimpiarFiltros);
            _driver.FindElement(buttonLimpiarFiltros).Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        public void AnadirLibro(int libroId)
        {
            By buttonAnadir = By.Id($"LibroComprar_{libroId}");

            WaitForBeingClickable(buttonAnadir);
            _driver.FindElement(buttonAnadir).Click();
        }

        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");

            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        public bool CheckComprarLibrosEnabled()
        {
            WaitForBeingVisible(buttonComprarLibros);

            return _driver.FindElement(buttonComprarLibros).Enabled;
        }

        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);

            return _driver.FindElement(precioTotal).Text;
        }

        public string GetMensajeNoHayLibros()
        {
            WaitForBeingVisible(mensajeNoHayLibros);

            return _driver.FindElement(mensajeNoHayLibros).Text;
        }

        public void ComprarLibros()
        {
            WaitForBeingClickable(buttonComprarLibros);
            _driver.FindElement(buttonComprarLibros).Click();
        }
    }
}
