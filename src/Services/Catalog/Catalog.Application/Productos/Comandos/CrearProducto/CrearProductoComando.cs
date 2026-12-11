using Catalog.Application.Common.Results;
using MediatR;

namespace Catalog.Application.Productos.Comandos.CrearProducto;

/// <summary>
/// Slug, imágenes, tallas y colores son opcionales: sin slug se genera a partir del nombre.
/// </summary>
public sealed record CrearProductoComando(
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    string Categoria,
    string? Slug = null,
    IReadOnlyList<string>? ImagenesUrl = null,
    IReadOnlyList<string>? Tallas = null,
    IReadOnlyList<string>? Colores = null,
    string? Genero = null)
    : IRequest<Resultado<Guid>>;
