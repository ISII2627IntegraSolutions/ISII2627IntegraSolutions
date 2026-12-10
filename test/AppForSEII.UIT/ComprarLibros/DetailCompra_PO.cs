
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ComprarLibros
{
    public class DetailCompra_PO : PageObject
    {
        private By nombreApellidos = By.Id("NombreApellidos");
        private By direccion = By.Id("Direccion");
        private By telefono = By.Id("Telefono");
        private By fechaCompra = By.Id("FechaCompra");
        private By metodoDePago = By.Id("MetodoDePago");
        private By codigoDescuento = By.Id("CodigoDescuento");
        private By precioTotal = By.Id("PrecioTotal");
        private By tablaLibros = By.Id("LibrosComprados");

        public DetailCompra_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckDatosComprador(
            string nombreApellidosEsperado,
            string direccionEsperada,
            string telefonoEsperado)
        {
            WaitForBeingVisible(nombreApellidos);

            return
                _driver.FindElement(nombreApellidos).Text
                    == nombreApellidosEsperado &&
                _driver.FindElement(direccion).Text
                    == direccionEsperada &&
                _driver.FindElement(telefono).Text
                    == telefonoEsperado;
        }

        public bool CheckDatosCompra(
            string fechaEsperada,
            string metodoPagoEsperado,
            string precioTotalEsperado)
        {
            WaitForBeingVisible(fechaCompra);

            return
                _driver.FindElement(fechaCompra).Text
                    == fechaEsperada &&
                _driver.FindElement(metodoDePago).Text
                    == metodoPagoEsperado &&
                _driver.FindElement(precioTotal).Text
                    == precioTotalEsperado;
        }

        public bool CheckCodigoDescuento(string codigoEsperado)
        {
            WaitForBeingVisible(nombreApellidos);

            if (string.IsNullOrEmpty(codigoEsperado))
            {
                return _driver.FindElements(codigoDescuento)
                    .Count == 0;
            }

            WaitForBeingVisible(codigoDescuento);

            return _driver.FindElement(codigoDescuento).Text
                == codigoEsperado;
        }

        public bool CheckListOfLibros(
            List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }
    }
}
