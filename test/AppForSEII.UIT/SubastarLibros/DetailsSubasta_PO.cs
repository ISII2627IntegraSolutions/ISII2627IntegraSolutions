using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    // Page Object de la página Details del CU3 (DetailsSubasta.razor)
    // Lee el resumen del paso 7: cada By.Id es un id de DetailsSubasta.razor
    // MODIFICAR: para comprobar un dato nuevo del resumen, se le pone un id en la página y aquí un By con
    // ese id y un método que compare su .Text con el valor esperado
    public class DetailsSubasta_PO : PageObject
    {
        private By nombreApellidos = By.Id("NombreApellidos");
        private By telefono = By.Id("Telefono");
        private By fechaSubasta = By.Id("FechaSubasta");
        private By metodoDePago = By.Id("MetodoDePago");
        private By precioTotal = By.Id("PrecioTotal");
        private By tablaLibros = By.Id("LibrosSubastados");

        public DetailsSubasta_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 7: datos del cliente en el resumen
        public bool CheckDatosCliente(
            string nombreApellidosEsperado,
            string telefonoEsperado)
        {
            WaitForBeingVisible(nombreApellidos);

            return
                _driver.FindElement(nombreApellidos).Text == nombreApellidosEsperado &&
                _driver.FindElement(telefono).Text == telefonoEsperado;
        }

        // Paso 7: fecha, método de pago y precio total
        public bool CheckDatosSubasta(
            string fechaEsperada,
            string metodoPagoEsperado,
            string precioTotalEsperado)
        {
            WaitForBeingVisible(fechaSubasta);

            return
                _driver.FindElement(fechaSubasta).Text == fechaEsperada &&
                _driver.FindElement(metodoDePago).Text == metodoPagoEsperado &&
                _driver.FindElement(precioTotal).Text == precioTotalEsperado;
        }

        // Filas de la tabla LibrosSubastados: título, autor, editorial, puja ("5,00 €") y descripción si la hay
        // El total va en el pie de la tabla, fuera de las filas, y se comprueba en CheckDatosSubasta
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }
    }
}