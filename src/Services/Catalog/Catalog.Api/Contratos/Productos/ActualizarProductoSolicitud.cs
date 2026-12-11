namespace Catalog.Api.Contratos.Productos;

public sealed record ActualizarProductoSolicitud(
    string Nombre,
    string Descripcion,
    decimal Precio,
    string Categoria,
    string? Slug = null,
    IReadOnlyList<string>? ImagenesUrl = null,
    IReadOnlyList<string>? Tallas = null,
    IReadOnlyList<string>? Colores = null,
    string? Genero = null);
