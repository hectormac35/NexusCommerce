using Catalog.Domain.Productos;

namespace Catalog.Application.Abstracciones.Persistencia;

public interface IConsultaProductos
{
    Task<IReadOnlyCollection<Producto>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default);

    Task<Producto?> ObtenerPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Producto?> ObtenerPorSlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyCollection<Producto> Productos, int Total)> BuscarAsync(
        FiltroBusquedaProductos filtro,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<DatosFiltroProducto>> ObtenerDatosFiltrosAsync(
        CancellationToken cancellationToken = default);
}
