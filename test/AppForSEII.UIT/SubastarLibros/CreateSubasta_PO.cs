using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    // Page Object de la página Create del CU3 (CreateSubasta.razor)
    // Rellena el formulario del paso 5 con los ids de CreateSubasta.razor. Para llegar al Details basta con
    // RellenarDatosCliente, los datos del método de pago elegido, RellenarPuja de cada libro y ConfirmarSubasta
    public class CreateSubasta_PO : PageObject
    {
        private By inputNombre = By.Id("Nombre");
        private By inputApellidos = By.Id("Apellidos");
        private By inputTelefono = By.Id("Telefono");
        private By selectMetodoPago = By.Id("MetodoDePago");

        private By inputNumeroTarjeta = By.Id("NumeroTarjeta");
        private By inputFechaCaducidad = By.Id("FechaCaducidad");
        private By inputEmailGooglePay = By.Id("EmailGooglePay");
        private By inputTelefonoPayPal = By.Id("TelefonoPayPal");

        private By tablaPujas = By.Id("TablaPujas");
        private By precioTotal = By.Id("PrecioTotal");

        private By buttonModificarLibros = By.Id("ModificarLibros");
        private By buttonConfirmarSubasta = By.Id("ConfirmarSubasta");

        private By erroresMostrados = By.Id("ErrorsShown");

        public CreateSubasta_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 5: datos del cliente y método de pago
        public void RellenarDatosCliente(
            string nombre,
            string apellidos,
            string telefono,
            string metodoPago)
        {
            WaitForBeingVisible(inputNombre);

            _driver.FindElement(inputNombre).Clear();
            _driver.FindElement(inputNombre).SendKeys(nombre);

            _driver.FindElement(inputApellidos).Clear();
            _driver.FindElement(inputApellidos).SendKeys(apellidos);

            _driver.FindElement(inputTelefono).Clear();
            _driver.FindElement(inputTelefono).SendKeys(telefono);

            SelectElement select = new SelectElement(
                _driver.FindElement(selectMetodoPago));

            select.SelectByValue(metodoPago);
        }

        // La fecha se escribe con InputDateInDatePicker (de PageObject), que teclea día, mes y año en el calendario
        public void RellenarDatosVisa(
            string numeroTarjeta, DateTime fechaCaducidad)
        {
            WaitForBeingVisible(inputNumeroTarjeta);

            _driver.FindElement(inputNumeroTarjeta).Clear();
            _driver.FindElement(inputNumeroTarjeta).SendKeys(numeroTarjeta);

            InputDateInDatePicker(inputFechaCaducidad, fechaCaducidad);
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
            _driver.FindElement(inputTelefonoPayPal).SendKeys(telefono);
        }

        // Paso 5: precio de puja y descripción (opcional) de un libro
        // Keys.Tab saca el foco del campo para que la página guarde el valor antes del siguiente paso
        public void RellenarPuja(int libroId, string precioPuja, string descripcion)
        {
            By inputPrecioPuja = By.Id($"PrecioPuja_{libroId}");
            By inputDescripcion = By.Id($"Descripcion_{libroId}");

            WaitForBeingVisible(inputPrecioPuja);

            _driver.FindElement(inputPrecioPuja).Clear();
            _driver.FindElement(inputPrecioPuja).SendKeys(precioPuja);
            _driver.FindElement(inputPrecioPuja).SendKeys(Keys.Tab);

            _driver.FindElement(inputDescripcion).Clear();
            _driver.FindElement(inputDescripcion).SendKeys(descripcion);
            _driver.FindElement(inputDescripcion).SendKeys(Keys.Tab);
        }

        public bool CheckListOfPujas(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaPujas);
        }

        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);

            return _driver.FindElement(precioTotal).Text;
        }

        // FA6: vuelve al Select para cambiar los libros
        public void ModificarLibros()
        {
            WaitForBeingClickable(buttonModificarLibros);
            _driver.FindElement(buttonModificarLibros).Click();
        }

        public void ConfirmarSubasta()
        {
            WaitForBeingClickable(buttonConfirmarSubasta);
            _driver.FindElement(buttonConfirmarSubasta).Click();
        }

        // FA2 y FA5: texto de los errores que se muestran
        public string GetErrores()
        {
            WaitForBeingVisible(erroresMostrados);

            return _driver.FindElement(erroresMostrados).Text;
        }

        // FA6: comprueba que los datos escritos se conservan
        public bool CheckDatosCliente(
            string nombre,
            string apellidos,
            string telefono,
            string metodoPago)
        {
            WaitForBeingVisible(inputNombre);

            return
                _driver.FindElement(inputNombre).GetAttribute("value") == nombre &&
                _driver.FindElement(inputApellidos).GetAttribute("value") == apellidos &&
                _driver.FindElement(inputTelefono).GetAttribute("value") == telefono &&
                _driver.FindElement(selectMetodoPago).GetAttribute("value") == metodoPago;
        }
    }
}