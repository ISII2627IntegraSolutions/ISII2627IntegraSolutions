// PAGEOBJECT de la UI del Detail del CU1 Comprar libros (/compras/detailcompra?CompraID=...)
// Página que representa: src/AppForSEII.Web/Components/Pages/Compras/DetailCompra.razor
// Paso 7: resumen de la compra ya guardada. Se llega aquí después de pulsar OK en el diálogo.
// Lo usa la prueba del flujo básico (UC1_01_02_03_FB_Compra).
// Todos los datos salen en <td> normales, así que aquí se lee .Text (no GetAttribute("value")).
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ComprarLibros
{
    public class DetailCompra_PO : PageObject
    {
        // Localizadores: ids de los <td> de DetailCompra.razor
        // MODIFICAR: si el examen pide mostrar un dato nuevo en el Detail (p. ej. el número de
        // libros o la editorial), ponle un id en la página y añade aquí su By.Id y un Check.
        private By nombreApellidos = By.Id("NombreApellidos");  // "Pedro García López" (nombre + espacio + apellidos)
        private By direccion = By.Id("Direccion");
        private By telefono = By.Id("Telefono");
        private By fechaCompra = By.Id("FechaCompra");          // formato dd/MM/yyyy
        private By metodoDePago = By.Id("MetodoDePago");        // "Visa", "GooglePay" o "PayPal"
        private By codigoDescuento = By.Id("CodigoDescuento");  // la fila SOLO existe si la compra tiene código
        private By precioTotal = By.Id("PrecioTotal");          // pie de la tabla, "63,70 €"
        private By tablaLibros = By.Id("LibrosComprados");

        public DetailCompra_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 7: comprueba nombre y apellidos, dirección y teléfono.
        // La comparación es exacta (==): un espacio o una tilde de más hacen que falle.
        public bool CheckDatosComprador(
            string nombreApellidosEsperado,
            string direccionEsperada,
            string telefonoEsperado)
        {
            // Espera a que cargue la página (la compra se pide a la API al entrar)
            WaitForBeingVisible(nombreApellidos);

            return
                _driver.FindElement(nombreApellidos).Text
                    == nombreApellidosEsperado &&
                _driver.FindElement(direccion).Text
                    == direccionEsperada &&
                _driver.FindElement(telefono).Text
                    == telefonoEsperado;
        }

        // Paso 7: comprueba fecha de compra, método de pago y precio total.
        // En la prueba, la fecha esperada es DateTime.Today.ToString("dd/MM/yyyy").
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

        // Comprueba el código de descuento.
        // Si se espera "" (sin código), la fila no debe existir: FindElements devuelve una lista
        // vacía en vez de lanzar error, por eso se cuenta que haya 0 elementos.
        // Si se espera un código, espera a que se vea y compara el texto.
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

        // Paso 7: comprueba la tabla de libros comprados.
        // Columnas EN ESTE ORDEN: Título, Género, Editorial, Precio ("19,95 €"), Cantidad ("2").
        // Aquí la cantidad SÍ es texto, así que se puede comprobar (la prueba del FB pone "2").
        public bool CheckListOfLibros(
            List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }
    }
}