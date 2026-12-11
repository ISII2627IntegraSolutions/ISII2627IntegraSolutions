// PAGEOBJECT de la UI del Details del CU2 (/reposiciones/detailsreposicion/{id})
// Solo lee: comprueba que el recibo enseña los datos correctos (lo usa la prueba UC2_01)
// Hereda de PageObject (carpeta Shared). La usa: CUReponerLibros_UIT.cs
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReponerLibros
{
    public class DetailsReposicion_PO : PageObject
    {
        // Localizadores: el id de cada elemento de DetailsReposicion.razor
        private By nombreApellidos = By.Id("NombreApellidos");
        private By telefono = By.Id("Telefono");
        private By fechaReposicion = By.Id("FechaReposicion");
        private By metodoDePago = By.Id("MetodoDePago");
        private By comentario = By.Id("Comentario");
        private By tablaLibros = By.Id("LibrosRepuestos");
        private By precioTotal = By.Id("PrecioTotal");

        public DetailsReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 7: datos del usuario (nombre y los dos apellidos, teléfono)
        // && = solo es true si las dos comprobaciones son true
        public bool CheckDatosUsuario(string expectedNombreApellidos, string expectedTelefono)
        {
            WaitForBeingVisible(nombreApellidos);
            return Comprobar(nombreApellidos, expectedNombreApellidos)
                && Comprobar(telefono, expectedTelefono);
        }

        // Paso 7: datos de la reposición (fecha, método de pago, comentario si hay, precio total)
        // MODIFICAR: si se añade un dato al recibo, se añade aquí su localizador y su comprobación
        public bool CheckDatosReposicion(string expectedFecha, string expectedMetodoPago,
            string expectedComentario, string expectedPrecioTotal)
        {
            WaitForBeingVisible(fechaReposicion);
            bool result = Comprobar(fechaReposicion, expectedFecha)
                && Comprobar(metodoDePago, expectedMetodoPago)
                && Comprobar(precioTotal, expectedPrecioTotal);

            // El comentario es opcional: solo se comprueba si se espera alguno
            if (expectedComentario != "")
                result = result && Comprobar(comentario, expectedComentario);

            return result;
        }

        // Paso 7: libros repuestos (título, autor, cantidad, precio de reposición)
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, tablaLibros);
        }

        // Compara el texto de un elemento con el esperado y, si no coincide, lo escribe en la salida de la prueba
        // (_output.WriteLine = mensaje que se ve al abrir la prueba en el panel de Testing)
        private bool Comprobar(By campo, string esperado)
        {
            string actual = _driver.FindElement(campo).Text;
            if (!actual.Contains(esperado))
            {
                _output.WriteLine($"Error en {campo}: esperado '{esperado}', actual '{actual}'");
                return false;
            }
            return true;
        }
    }
}