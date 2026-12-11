using MediatR;

namespace Catalog.Application.Productos.Consultas.ObtenerFiltrosCatalogo;

/// <summary>
/// Opciones para construir los filtros de la tienda (categorías, tallas, colores
/// y rango de precios) a partir de los productos activos.
/// </summary>
public sealed record ObtenerFiltrosCatalogoConsulta
    : IRequest<FiltrosCatalogoDto>;

public sealed record FiltrosCatalogoDto(
    IReadOnlyCollection<CategoriaFiltroDto> Categorias,
    IReadOnlyCollection<CategoriaFiltroDto> Generos,
    IReadOnlyCollection<string> Tallas,
    IReadOnlyCollection<string> Colores,
    decimal? PrecioMinimo,
    decimal? PrecioMaximo);

public sealed record CategoriaFiltroDto(
    string Nombre,
    int TotalProductos);
