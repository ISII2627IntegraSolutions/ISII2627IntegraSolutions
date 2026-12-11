// PAGEOBJECT de la UI del Create del CU2 (/reposiciones/createreposicion)
// Rellena el formulario, cambia cantidades, elimina libros, pulsa los botones y lee errores y datos
// Hereda de PageObject (carpeta Shared). La usa: CUReponerLibros_UIT.cs
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReponerLibros
{
    public class CreateReposicion_PO : PageObject
    {
        // Localizadores: el id de cada elemento de CreateReposicion.razor
        // MODIFICAR: un campo nuevo en el formulario necesita aquí su By.Id
        private By inputNombre = By.Id("Nombre");
        private By inputPrimerApellido = By.Id("PrimerApellido");
        private By inputSegundoApellido = By.Id("SegundoApellido");
        private By inputTelefono = By.Id("Telefono");
        private By selectMetodoPago = By.Id("MetodoDePago");
        private By inputNumeroTarjeta = By.Id("NumeroTarjeta");
        private By inputEmailGooglePay = By.Id("EmailGooglePay");
        private By inputTelefonoPayPal = By.Id("TelefonoPayPal");
        private By inputComentario = By.Id("Comentario");
        private By tablaReposicion = By.Id("TablaReposicion");
        private By precioTotal = By.Id("PrecioTotal");
        private By erroresMostrados = By.Id("ErrorsShown");
        private By buttonModificarLibros = By.Id("ModificarLibros");
        private By buttonConfirmar = By.Id("ConfirmarReposicion");

        public CreateReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 5: rellena los datos del usuario y elige el método de pago ("" = ninguno)
        // MODIFICAR: si se añade un campo al formulario, se añade aquí su localizador y su parámetro
        public void RellenarDatosUsuario(string nombre, string primerApellido, string segundoApellido,
            string telefono, string metodoPago)
        {
            WaitForBeingVisible(inputNombre);
            Escribir(inputNombre, nombre);
            Escribir(inputPrimerApellido, primerApellido);
            Escribir(inputSegundoApellido, segundoApellido);
            Escribir(inputTelefono, telefono);

            // SelectElement = sirve para manejar un <select>; SelectByValue elige el <option> con ese value
            new SelectElement(_driver.FindElement(selectMetodoPago)).SelectByValue(metodoPago);
            // Tab cierra la lista desplegable para que no tape otros botones
            _driver.FindElement(selectMetodoPago).SendKeys(Keys.Tab);
        }

        // Datos de pago según el método elegido
        public void RellenarDatosVisa(string numeroTarjeta, DateTime fechaCaducidad)
        {
            WaitForBeingVisible(inputNumeroTarjeta);
            Escribir(inputNumeroTarjeta, numeroTarjeta);
            // Helper de PageObject para escribir en un <input type="date">
            InputDateInDatePicker(By.Id("FechaCaducidad"), fechaCaducidad);
        }

        public void RellenarDatosGooglePay(string email)
        {
            // El campo solo aparece después de elegir GooglePay: por eso se espera a que se vea
            WaitForBeingVisible(inputEmailGooglePay);
            Escribir(inputEmailGooglePay, email);
        }

        public void RellenarDatosPayPal(string telefono)
        {
            WaitForBeingVisible(inputTelefonoPayPal);
            Escribir(inputTelefonoPayPal, telefono);
        }

        public void RellenarComentario(string comentario)
        {
            Escribir(inputComentario, comentario);
        }

        // Paso 5: cantidad de reposición de un libro (input Cantidad_4, Cantidad_6...)
        // La cantidad va como string porque se escribe como texto en el input
        public void ModificarCantidad(int libroId, string cantidad)
        {
            Escribir(By.Id($"Cantidad_{libroId}"), cantidad);
        }

        // FA3: quita un libro del carrito (botón EliminarLibro_4...)
        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");
            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        // Paso 5: comprueba los libros seleccionados (título, autor, precio de reposición)
        // Las cantidades no salen en .Text porque están dentro de un <input>
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaReposicion);
        }

        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);
            return _driver.FindElement(precioTotal).Text;
        }

        // FA5: vuelve al Select para modificar los libros
        public void ModificarLibros()
        {
            Pulsar(buttonModificarLibros);
        }

        // Paso 6: pulsa Reponer
        public void ConfirmarReposicion()
        {
            Pulsar(buttonConfirmar);
        }

        // FA4: texto de los errores que muestra la página (todos juntos, uno por línea)
        public string GetErroresValidacion()
        {
            WaitForBeingVisible(erroresMostrados);
            return _driver.FindElement(erroresMostrados).Text;
        }

        // FA5: comprueba que los datos introducidos siguen en el formulario
        // GetAttribute("value") = lo que hay escrito dentro de un input (.Text no sirve para inputs)
        public bool CheckDatosUsuario(string nombre, string primerApellido, string segundoApellido,
            string telefono, string metodoPago)
        {
            WaitForBeingVisible(inputNombre);

            return
                _driver.FindElement(inputNombre).GetAttribute("value") == nombre &&
                _driver.FindElement(inputPrimerApellido).GetAttribute("value") == primerApellido &&
                _driver.FindElement(inputSegundoApellido).GetAttribute("value") == segundoApellido &&
                _driver.FindElement(inputTelefono).GetAttribute("value") == telefono &&
                _driver.FindElement(selectMetodoPago).GetAttribute("value") == metodoPago;
        }

        // Pulsa un botón aunque algo lo tape: lo lleva al centro de la pantalla y,
        // si el clic normal falla, lo pulsa con JavaScript
        // (IJavaScriptExecutor = ejecutar JavaScript en la página desde la prueba)
        private void Pulsar(By boton)
        {
            WaitForBeingClickable(boton);
            var elemento = _driver.FindElement(boton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", elemento);
            try
            {
                elemento.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", elemento);
            }
        }

        // Borra el campo y escribe el texto; el Tab hace que Blazor guarde el valor (@bind usa onchange)
        private void Escribir(By campo, string texto)
        {
            var elemento = _driver.FindElement(campo);
            elemento.Clear();
            elemento.SendKeys(texto);
            elemento.SendKeys(Keys.Tab);
        }
    }
}