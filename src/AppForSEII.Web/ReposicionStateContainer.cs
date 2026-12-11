// STATECONTAINER del CU2 Reponer libros: guarda el carrito de reposición mientras el usuario pasa
// del Select (pasos 2-4) al Create (pasos 5-6). Sin él, al cambiar de página se perderían los libros elegidos
// Se registra en Program.cs como servicio Scoped = un objeto distinto por cada usuario conectado (cada pestaña)
// Lo usan: SelectLibrosParaReponer.razor (añadir/eliminar) y CreateReposicion.razor (datos, cantidades y POST)
using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class ReposicionStateContainer
    {
        // La reposición que se está preparando: es el mismo ReposicionForCreateDTO que se manda al POST
        // (viene del cliente generado AppForSEIIAPIClient.cs). Empieza con el carrito vacío
        // private set = desde fuera se puede leer y modificar sus campos, pero no sustituir el objeto entero
        public ReposicionForCreateDTO Reposicion { get; private set; } = new ReposicionForCreateDTO()
        {
            ReposicionItems = new List<ReposicionItemDTO>()
        };

        // Paso 3 y FA3: precio total = suma de (precio de reposición x cantidad) de todos los libros del carrito
        // Es una propiedad calculada: no se guarda, se recalcula cada vez que la página la pinta
        // double porque el cliente generado convierte los decimal de la API en double
        public double PrecioTotal
        {
            get { return Reposicion.ReposicionItems.Sum(ri => ri.PrecioReposicion * ri.Cantidad); }
        }
        // Evento: las páginas pueden suscribirse para enterarse de que el carrito ha cambiado
        // Action? = puede ser null si nadie está suscrito
        // Aviso para que las páginas se refresquen cuando cambia el carrito
        public event Action? OnChange;

        // Avisa a los suscritos (?.Invoke = solo si hay alguno)
        private void NotifyStateChanged() => OnChange?.Invoke();

        // Paso 3: añade un libro al carrito de reposición (si no estaba ya)
        // Any = true si ya hay algún item con ese LibroId; así el mismo libro no se repite
        // La cantidad empieza en 2 porque tiene que ser mayor que 1
        // MODIFICAR: si en el examen añaden un dato al libro del carrito, se copia aquí desde el LibroParaReponerDTO
        public void AddLibroAReposicion(LibroParaReponerDTO libro)
        {
            if (!Reposicion.ReposicionItems.Any(ri => ri.LibroId == libro.Id))
            {
                Reposicion.ReposicionItems.Add(new ReposicionItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    PrecioReposicion = libro.PrecioReposicion,
                    Cantidad = 2
                });
                NotifyStateChanged();
            }
        }

        // FA3: quita un libro del carrito de reposición
        public void EliminarLibroDeReposicion(ReposicionItemDTO item)
        {
            Reposicion.ReposicionItems.Remove(item);
            NotifyStateChanged();
        }

        // Vacía todo el carrito de reposición(los datos del usuario se quedan)
        public void VaciarCarrito()
        {
            Reposicion.ReposicionItems.Clear();
            NotifyStateChanged();
        }

       // Paso 7: cuando la reposición ya se ha creado, se empieza una nueva vacía
        // (se borran también los datos del usuario y del pago)
        public void ReposicionProcesada()
        {
            Reposicion = new ReposicionForCreateDTO()
            {
                ReposicionItems = new List<ReposicionItemDTO>()
            };
            NotifyStateChanged();
        }
    }
}