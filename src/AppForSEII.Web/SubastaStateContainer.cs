// StateContainer del CU3: guarda la lista de pujas mientras el cliente pasa del select al create
// Se registra en Program.cs como servicio Scoped (uno por cada usuario conectado)
using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class SubastaStateContainer
    {
        // La subasta que se está preparando: empieza con la lista de pujas vacía
        public SubastaForCreateDTO Subasta { get; private set; } = new SubastaForCreateDTO()
        {
            SubastaItems = new List<SubastaItemDTO>()
        };

        // Precio total = suma de las pujas de la lista
        public double PrecioTotal
        {
            get { return Subasta.SubastaItems.Sum(si => si.PrecioPuja); }
        }

        // Aviso para que las páginas se refresquen cuando cambia la lista
        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        // Paso 3: añade un libro a la lista de pujas (si no estaba ya)
        public void AddLibroASubasta(LibroParaSubastarDTO libro)
        {
            if (!Subasta.SubastaItems.Any(si => si.LibroId == libro.Id))
            {
                Subasta.SubastaItems.Add(new SubastaItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    Editorial = libro.Editorial
                });
                NotifyStateChanged();
            }
        }

        // FA3: quita un libro de la lista de pujas
        public void EliminarLibroDeSubasta(SubastaItemDTO item)
        {
            Subasta.SubastaItems.Remove(item);
            NotifyStateChanged();
        }

        // Vacía toda la lista de pujas
        public void VaciarListaDePujas()
        {
            Subasta.SubastaItems.Clear();
            NotifyStateChanged();
        }

        // Cuando la subasta ya se ha creado, se empieza una nueva vacía
        public void SubastaProcesada()
        {
            Subasta = new SubastaForCreateDTO()
            {
                SubastaItems = new List<SubastaItemDTO>()
            };
            NotifyStateChanged();
        }
    }
}