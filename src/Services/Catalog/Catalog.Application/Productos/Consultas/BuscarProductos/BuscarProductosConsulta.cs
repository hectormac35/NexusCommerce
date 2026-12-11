using Catalog.Application.Abstracciones.Persistencia;
using Catalog.Application.Common.Paginacion;
using MediatR;

namespace Catalog.Application.Productos.Consultas.BuscarProductos;

/// <summary>
/// Búsqueda de la tienda: texto, filtros, orden y paginación.
/// Orden admitido: "nombre" (por defecto), "precio-asc", "precio-desc" o "novedades".
/// </summary>
public sealed record BuscarProductosConsulta(
    string? Texto = null,
    string? Categoria = null,
    string? Talla = null,
    string? Color = null,
    decimal? PrecioMinimo = null,
    decimal? PrecioMaximo = null,
    bool SoloConStock = false,
    string? Orden = null,
    int Pagina = 1,
    int TamanoPagina = BuscarProductosConsulta.TamanoPaginaPorDefecto)
    : IRequest<PaginaResultado<ProductoDto>>
{
    public const int TamanoPaginaPorDefecto = 12;
    public const int TamanoPaginaMaximo = 48;
    public const int LongitudMaximaTexto = 100;

    public static readonly IReadOnlyDictionary<string, OrdenProductos> OrdenesAdmitidos =
        new Dictionary<string, OrdenProductos>(StringComparer.OrdinalIgnoreCase)
        {
            ["nombre"] = OrdenProductos.Nombre,
            ["precio-asc"] = OrdenProductos.PrecioAscendente,
            ["precio-desc"] = OrdenProductos.PrecioDescendente,
            ["novedades"] = OrdenProductos.Novedades
        };
}
