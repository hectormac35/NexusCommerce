namespace Catalog.Api.Contratos.Productos;

public sealed record CrearProductoSolicitud(
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    string Categoria,
    string? Slug = null,
    IReadOnlyList<string>? ImagenesUrl = null,
    IReadOnlyList<string>? Tallas = null,
    IReadOnlyList<string>? Colores = null,
    string? Genero = null);
