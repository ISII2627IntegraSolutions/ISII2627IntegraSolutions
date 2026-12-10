
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CreateCompra_PO : PageObject
    {
        private By inputNombre = By.Id("NombreComprador");
        private By inputApellidos = By.Id("ApellidoComprador");
        private By inputDireccion = By.Id("Direccion");
        private By inputTelefono = By.Id("TelefonoComprador");
        private By selectMetodoPago = By.Id("MetodoDePago");
        private By inputCodigoDescuento = By.Id("CodigoDescuento");

        private By inputNumeroTarjeta = By.Id("NumeroTarjeta");
        private By inputFechaCaducidad = By.Id("FechaCaducidad");
        private By inputEmailGooglePay = By.Id("EmailGooglePay");
        private By inputTelefonoPayPal = By.Id("TelefonoPayPal");

        private By tablaLibros = By.Id("LibrosSeleccionados");
        private By precioTotal = By.Id("PrecioTotal");

        private By buttonModificarLibros = By.Id("ModificarLibros");
        private By buttonConfirmarCompra = By.Id("ConfirmarCompra");

        private By mensajeError = By.Id("MensajeError");
        private By resumenValidacion = By.ClassName("validation-errors");

        private By modal = By.ClassName("modal");

        public CreateCompra_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void RellenarDatosComprador(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string codigoDescuento)
        {
            WaitForBeingVisible(inputNombre);

            _driver.FindElement(inputNombre).Clear();
            _driver.FindElement(inputNombre).SendKeys(nombre);

            _driver.FindElement(inputApellidos).Clear();
            _driver.FindElement(inputApellidos).SendKeys(apellidos);

            _driver.FindElement(inputDireccion).Clear();
            _driver.FindElement(inputDireccion).SendKeys(direccion);

            _driver.FindElement(inputTelefono).Clear();
            _driver.FindElement(inputTelefono).SendKeys(telefono);

            SelectElement select = new SelectElement(
                _driver.FindElement(selectMetodoPago));

            select.SelectByValue(metodoPago);

            _driver.FindElement(inputCodigoDescuento).Clear();
            _driver.FindElement(inputCodigoDescuento)
                .SendKeys(codigoDescuento);
        }

        public void RellenarDatosVisa(
            string numeroTarjeta, DateTime fechaCaducidad)
        {
            WaitForBeingVisible(inputNumeroTarjeta);

            _driver.FindElement(inputNumeroTarjeta).Clear();
            _driver.FindElement(inputNumeroTarjeta)
                .SendKeys(numeroTarjeta);

            InputDateInDatePicker(
                inputFechaCaducidad, fechaCaducidad);
        }

        public void RellenarDatosGooglePay(string email)
        {
            WaitForBeingVisible(inputEmailGooglePay);

            _driver.FindElement(inputEmailGooglePay).Clear();
            _driver.FindElement(inputEmailGooglePay).SendKeys(email);
        }

        public void RellenarDatosPayPal(string telefono)
        {
            WaitForBeingVisible(inputTelefonoPayPal);

            _driver.FindElement(inputTelefonoPayPal).Clear();
            _driver.FindElement(inputTelefonoPayPal)
                .SendKeys(telefono);
        }

        public void ModificarCantidad(int libroId, string cantidad)
        {
            By inputCantidad = By.Id($"Cantidad_{libroId}");

            WaitForBeingVisible(inputCantidad);

            _driver.FindElement(inputCantidad).Clear();
            _driver.FindElement(inputCantidad).SendKeys(cantidad);
            _driver.FindElement(inputCantidad).SendKeys(Keys.Tab);
        }

        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");

            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);

            return _driver.FindElement(precioTotal).Text;
        }

        public void ModificarLibros()
        {
            WaitForBeingClickable(buttonModificarLibros);
            _driver.FindElement(buttonModificarLibros).Click();
        }

        public void ConfirmarCompra()
        {
            WaitForBeingClickable(buttonConfirmarCompra);
            _driver.FindElement(buttonConfirmarCompra).Click();
        }

        public bool CheckConfirmarCompraEnabled()
        {
            WaitForBeingVisible(buttonConfirmarCompra);

            return _driver.FindElement(buttonConfirmarCompra).Enabled;
        }

        public string GetMensajeError()
        {
            WaitForBeingVisible(mensajeError);
            return _driver.FindElement(mensajeError).Text;
        }

        public string GetErroresValidacion()
        {
            WaitForBeingVisible(resumenValidacion);

            return _driver.FindElement(resumenValidacion).Text;
        }

        public bool CheckDialogoConfirmacion()
        {
            return CheckModalBodyText(
                "¿Deseas confirmar la compra de los libros seleccionados?",
                modal);
        }

        public void GuardarCompra()
        {
            PressOkModalDialog();
        }

        public bool CheckDatosComprador(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string codigoDescuento)
        {
            WaitForBeingVisible(inputNombre);

            return
                _driver.FindElement(inputNombre)
                    .GetAttribute("value") == nombre &&
                _driver.FindElement(inputApellidos)
                    .GetAttribute("value") == apellidos &&
                _driver.FindElement(inputDireccion)
                    .GetAttribute("value") == direccion &&
                _driver.FindElement(inputTelefono)
                    .GetAttribute("value") == telefono &&
                _driver.FindElement(selectMetodoPago)
                    .GetAttribute("value") == metodoPago &&
                _driver.FindElement(inputCodigoDescuento)
                    .GetAttribute("value") == codigoDescuento;
        }
    }
}
