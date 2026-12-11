using Catalog.Domain.Productos;

namespace Catalog.Application.Productos;

internal static class ProductoMapeo
{
    public static ProductoDto ADto(this Producto producto)
    {
        return new ProductoDto(
            producto.Id,
            producto.Nombre,
            producto.Descripcion,
            producto.Precio,
            producto.Stock,
            producto.Categoria,
            producto.EstaActivo,
            producto.TieneStock,
            producto.Slug,
            producto.ImagenesUrl,
            producto.Tallas,
            producto.Colores,
            producto.Genero);
    }
}
