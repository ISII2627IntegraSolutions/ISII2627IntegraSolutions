// PAGEOBJECT de la UI del Create del CU1 Comprar libros (/compras/createcompra)
// Página que representa: src/AppForSEII.Web/Components/Pages/Compras/CreateCompra.razor
// Cubre los pasos 5 y 6 (datos del comprador, cantidades, Confirmar compra) y los flujos
// FA3 (eliminar libro), FA4 (errores en los datos) y FA5 (volver al Select sin perder datos).
// Hereda de PageObject (carpeta Shared): InputDateInDatePicker, CheckBodyTable,
// CheckModalBodyText, PressOkModalDialog y las esperas salen de ahí.
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CreateCompra_PO : PageObject
    {
        // Localizadores de los campos del comprador (ids de los InputText/InputSelect de CreateCompra.razor)
        // MODIFICAR: si el examen añade un campo nuevo al formulario (p. ej. email o código postal),
        // añade aquí su By.Id y un parámetro más en RellenarDatosComprador y CheckDatosComprador.
        private By inputNombre = By.Id("NombreComprador");
        private By inputApellidos = By.Id("ApellidoComprador");
        private By inputDireccion = By.Id("Direccion");
        private By inputTelefono = By.Id("TelefonoComprador");
        private By selectMetodoPago = By.Id("MetodoDePago");        // desplegable: valores "Visa", "GooglePay", "PayPal" o "" (sin elegir)
        private By inputCodigoDescuento = By.Id("CodigoDescuento");  // opcional; si se escribe, 5 a 10 caracteres

        // Campos extra que SOLO aparecen según el método de pago elegido (@if en la página).
        // Si buscas uno que no está en pantalla, WaitForBeingVisible esperará 30 s y fallará.
        private By inputNumeroTarjeta = By.Id("NumeroTarjeta");      // solo con Visa
        private By inputFechaCaducidad = By.Id("FechaCaducidad");    // solo con Visa (selector de fecha)
        private By inputEmailGooglePay = By.Id("EmailGooglePay");    // solo con GooglePay
        private By inputTelefonoPayPal = By.Id("TelefonoPayPal");    // solo con PayPal

        private By tablaLibros = By.Id("LibrosSeleccionados");       // tabla de libros elegidos (paso 5)
        private By precioTotal = By.Id("PrecioTotal");               // <td> del pie de la tabla. Aquí el texto es solo "63,70 €"

        private By buttonModificarLibros = By.Id("ModificarLibros"); // FA5: vuelve al Select
        private By buttonConfirmarCompra = By.Id("ConfirmarCompra"); // paso 6: botón submit del formulario

        private By mensajeError = By.Id("MensajeError");             // alerta roja con los errores que comprueba ValidarCompra() a mano
        private By resumenValidacion = By.ClassName("validation-errors"); // lista de errores del <ValidationSummary /> (DataAnnotations)

        private By modal = By.ClassName("modal");                    // diálogo de confirmación (Components/Shared/Dialog.razor)

        public CreateCompra_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 6: rellena los datos obligatorios del comprador, elige el método de pago y escribe
        // el código de descuento. Pasar "" deja el campo vacío (así se prueban los errores del FA4).
        // OJO: al elegir el método de pago aparecen sus campos extra; rellénalos después con
        // RellenarDatosVisa / RellenarDatosGooglePay / RellenarDatosPayPal.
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

            // SelectElement maneja un <select>. SelectByValue elige la opción por su value
            // ("Visa", "GooglePay", "PayPal" o "" para "Selecciona un método de pago").
            SelectElement select = new SelectElement(
                _driver.FindElement(selectMetodoPago));

            select.SelectByValue(metodoPago);

            _driver.FindElement(inputCodigoDescuento).Clear();
            _driver.FindElement(inputCodigoDescuento)
                .SendKeys(codigoDescuento);
        }

        // Datos extra de Visa: número de tarjeta y fecha de caducidad.
        // InputDateInDatePicker (PageObject) escribe día, mes y año con el teclado; depende de que
        // el navegador muestre la fecha como dd/mm/aaaa.
        // La página da error si la fecha es anterior a hoy ("Debes introducir una fecha de caducidad válida.").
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

        // Dato extra de GooglePay: el correo
        public void RellenarDatosGooglePay(string email)
        {
            WaitForBeingVisible(inputEmailGooglePay);

            _driver.FindElement(inputEmailGooglePay).Clear();
            _driver.FindElement(inputEmailGooglePay).SendKeys(email);
        }

        // Dato extra de PayPal: el teléfono
        public void RellenarDatosPayPal(string telefono)
        {
            WaitForBeingVisible(inputTelefonoPayPal);

            _driver.FindElement(inputTelefonoPayPal).Clear();
            _driver.FindElement(inputTelefonoPayPal)
                .SendKeys(telefono);
        }

        // Paso 5 / FA4: cambia la cantidad del libro con ese Id (input id="Cantidad_{Id}").
        // El Tab final hace que el campo pierda el foco: entonces la página guarda el valor y
        // recalcula el total (@bind-Value:after="ActualizarPrecioTotal").
        // La cantidad mínima válida es 2 (Range(2, ...) en CompraItemDTO); con "1" sale el error del FA4.
        // MODIFICAR: si el examen cambia la cantidad mínima, hay que cambiar el Range del DTO,
        // el min="2" del input, la comprobación de ValidarCompra() y el mensaje esperado en la prueba.
        public void ModificarCantidad(int libroId, string cantidad)
        {
            By inputCantidad = By.Id($"Cantidad_{libroId}");

            WaitForBeingVisible(inputCantidad);

            _driver.FindElement(inputCantidad).Clear();
            _driver.FindElement(inputCantidad).SendKeys(cantidad);
            _driver.FindElement(inputCantidad).SendKeys(Keys.Tab);
        }

        // FA3: pulsa Eliminar en la fila del libro con ese Id; el total se recalcula solo
        public void EliminarLibro(int libroId)
        {
            By buttonEliminar = By.Id($"EliminarLibro_{libroId}");

            WaitForBeingClickable(buttonEliminar);
            _driver.FindElement(buttonEliminar).Click();
        }

        // Paso 5 / FA3 / FA5: comprueba la tabla de libros seleccionados.
        // Columnas EN ESTE ORDEN: Título, Género, Editorial, Precio ("11,90 €").
        // OJO: la columna Cantidad es un <input>, y su valor NO forma parte del texto de la fila,
        // así que no pongas la cantidad en el string[] esperado (por eso las pruebas usan 4 columnas).
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        // Devuelve el total del pie de la tabla, p. ej. "23,80 €" (sin "Total: " delante)
        public string GetPrecioTotal()
        {
            WaitForBeingVisible(precioTotal);

            return _driver.FindElement(precioTotal).Text;
        }

        // FA5: pulsa "Modificar libros seleccionados" y vuelve a /compras/selectlibrosparacomprar.
        // Los datos escritos no se pierden porque viven en CompraStateContainer, no en la página.
        public void ModificarLibros()
        {
            WaitForBeingClickable(buttonModificarLibros);
            _driver.FindElement(buttonModificarLibros).Click();
        }

        // Paso 6: pulsa Confirmar compra (submit del EditForm).
        // Si hay errores de DataAnnotations, salen en el ValidationSummary y no se abre el diálogo.
        // Si pasan, se ejecuta ValidarCompra(): si encuentra un error lo pone en MensajeError;
        // si todo está bien, abre el diálogo de confirmación.
        public void ConfirmarCompra()
        {
            WaitForBeingClickable(buttonConfirmarCompra);
            _driver.FindElement(buttonConfirmarCompra).Click();
        }

        // Devuelve true si Confirmar compra está activo (se desactiva si no quedan libros en la tabla)
        public bool CheckConfirmarCompraEnabled()
        {
            WaitForBeingVisible(buttonConfirmarCompra);

            return _driver.FindElement(buttonConfirmarCompra).Enabled;
        }

        // Texto de la alerta roja (id="MensajeError"). Recoge los errores que comprueba
        // ValidarCompra() a mano y los que devuelve la API al guardar, por ejemplo:
        // "Debes introducir el número de tarjeta." o "Debes introducir el teléfono de PayPal."
        // MODIFICAR: para probar un error de los campos extra del método de pago, usa este método,
        // no GetErroresValidacion (esos errores no salen en el ValidationSummary).
        public string GetMensajeError()
        {
            WaitForBeingVisible(mensajeError);
            return _driver.FindElement(mensajeError).Text;
        }

        // Texto del ValidationSummary: errores de las DataAnnotations del DTO.
        // Los mensajes salen en inglés ("The NombreComprador field is required.") porque los
        // atributos vienen del cliente generado (src/AppForSEII.Web/AppForSEIIAPIClient.cs), que no
        // copia los ErrorMessage en español del DTO de la API.
        // Si hay varios errores a la vez, el texto los trae todos, uno por línea.
        public string GetErroresValidacion()
        {
            WaitForBeingVisible(resumenValidacion);

            return _driver.FindElement(resumenValidacion).Text;
        }

        // Comprueba que el diálogo de confirmación muestra este texto.
        // MODIFICAR: si cambias el Message del <Dialog> en CreateCompra.razor, cambia el texto aquí.
        public bool CheckDialogoConfirmacion()
        {
            return CheckModalBodyText(
                "¿Deseas confirmar la compra de los libros seleccionados?",
                modal);
        }

        // Pulsa OK en el diálogo (botón id="Button_DialogOK"). La página hace el POST a la API
        // y, si va bien, navega al Detail de la compra.
        public void GuardarCompra()
        {
            PressOkModalDialog();
        }

        // FA5: comprueba que los campos siguen teniendo lo que se escribió antes de volver al Select.
        // GetAttribute("value") lee lo que hay escrito dentro de un input (Text no sirve para inputs).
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