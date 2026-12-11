namespace Catalog.Application.Abstracciones.Persistencia;

public enum OrdenProductos
{
    Nombre,
    PrecioAscendente,
    PrecioDescendente,
    Novedades
}

/// <summary>Criterios de búsqueda del catálogo; los null no filtran.</summary>
public sealed record FiltroBusquedaProductos(
    string? Texto,
    string? Categoria,
    string? Talla,
    string? Color,
    string? Genero,
    decimal? PrecioMinimo,
    decimal? PrecioMaximo,
    bool SoloConStock,
    OrdenProductos Orden,
    int Pagina,
    int TamanoPagina);

/// <summary>Lo mínimo de cada producto activo para calcular los filtros de la tienda.</summary>
public sealed record DatosFiltroProducto(
    string Categoria,
    string Genero,
    decimal Precio,
    IReadOnlyList<string> Tallas,
    IReadOnlyList<string> Colores);
