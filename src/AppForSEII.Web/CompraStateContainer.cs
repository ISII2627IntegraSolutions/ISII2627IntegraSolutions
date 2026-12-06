
using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class CompraStateContainer
    {
        public CompraForCreateDTO Compra { get; private set; } =
            new CompraForCreateDTO()
            {
                CompraItems = new List<CompraItemDTO>()
            };

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddLibroACompra(LibroParaComprarDTO libro)
        {
            if (!Compra.CompraItems.Any(ci => ci.LibroId == libro.Id))
            {
                Compra.CompraItems.Add(new CompraItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Genero = libro.Genero,
                    Editorial = libro.Editorial,
                    PrecioCompra = libro.PrecioCompra,
                    Cantidad = 2
                });

                CalcularPrecioTotal();
            }
        }

        public void CalcularPrecioTotal()
        {
            Compra.PrecioTotal = Compra.CompraItems
                .Sum(ci => ci.PrecioCompra * ci.Cantidad);

            NotifyStateChanged();
        }

        public void EliminarLibroDeCompra(CompraItemDTO item)
        {
            Compra.CompraItems.Remove(item);
            CalcularPrecioTotal();
        }

        public void VaciarCarrito()
        {
            Compra.CompraItems.Clear();
            CalcularPrecioTotal();
        }

        public void CompraProcesada()
        {
            Compra = new CompraForCreateDTO()
            {
                CompraItems = new List<CompraItemDTO>()
            };

            NotifyStateChanged();
        }
    }
}
