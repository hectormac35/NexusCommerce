using Catalog.Application.Common.Results;
using MediatR;

namespace Catalog.Application.Productos.Comandos.ActualizarProducto;

/// <summary>
/// Slug, imágenes, tallas y colores son opcionales: si llegan a null se dejan como están.
/// El slug no cambia al renombrar el producto para no romper enlaces ya publicados.
/// </summary>
public sealed record ActualizarProductoComando(
    Guid Id,
    string Nombre,
    string Descripcion,
    decimal Precio,
    string Categoria,
    string? Slug = null,
    IReadOnlyList<string>? ImagenesUrl = null,
    IReadOnlyList<string>? Tallas = null,
    IReadOnlyList<string>? Colores = null,
    string? Genero = null)
    : IRequest<Resultado>;
