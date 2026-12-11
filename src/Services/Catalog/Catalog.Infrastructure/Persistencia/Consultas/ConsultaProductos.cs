using Catalog.Application.Abstracciones.Persistencia;
using Catalog.Domain.Productos;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistencia.Consultas;

internal sealed class ConsultaProductos : IConsultaProductos
{
    private readonly CatalogoDbContext _contexto;

    public ConsultaProductos(CatalogoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyCollection<Producto>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default)
    {
        return await _contexto.Productos
            .AsNoTracking()
            .Where(producto => producto.EstaActivo)
            .OrderBy(producto => producto.Nombre)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<Producto?> ObtenerPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _contexto.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                producto =>
                    producto.Id == id &&
                    producto.EstaActivo,
                cancellationToken);
    }

    public async Task<Producto?> ObtenerPorSlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return await _contexto.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                producto =>
                    producto.Slug == slug &&
                    producto.EstaActivo,
                cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Producto> Productos, int Total)> BuscarAsync(
        FiltroBusquedaProductos filtro,
        CancellationToken cancellationToken = default)
    {
        var consulta = _contexto.Productos
            .AsNoTracking()
            .Where(producto => producto.EstaActivo);

        if (filtro.Texto is not null)
        {
            var patron = $"%{EscaparPatronLike(filtro.Texto)}%";

            consulta = consulta.Where(producto =>
                EF.Functions.ILike(producto.Nombre, patron, CaracterEscape) ||
                EF.Functions.ILike(producto.Descripcion, patron, CaracterEscape) ||
                EF.Functions.ILike(producto.Categoria, patron, CaracterEscape));
        }

        if (filtro.Categoria is not null)
        {
            var categoria = EscaparPatronLike(filtro.Categoria);

            consulta = consulta.Where(producto =>
                EF.Functions.ILike(producto.Categoria, categoria, CaracterEscape));
        }

        if (filtro.Talla is not null)
        {
            var talla = filtro.Talla;

            consulta = consulta.Where(producto =>
                producto.Tallas.Contains(talla));
        }

        if (filtro.Color is not null)
        {
            var color = filtro.Color;

            consulta = consulta.Where(producto =>
                producto.Colores.Contains(color));
        }

        if (filtro.Genero is not null)
        {
            var genero = filtro.Genero;

            // La sección de hombre o de mujer incluye también los productos Unisex.
            consulta = genero == Generos.Unisex
                ? consulta.Where(producto => producto.Genero == Generos.Unisex)
                : consulta.Where(producto =>
                    producto.Genero == genero || producto.Genero == Generos.Unisex);
        }

        if (filtro.PrecioMinimo.HasValue)
        {
            var precioMinimo = filtro.PrecioMinimo.Value;

            consulta = consulta.Where(producto =>
                producto.Precio >= precioMinimo);
        }

        if (filtro.PrecioMaximo.HasValue)
        {
            var precioMaximo = filtro.PrecioMaximo.Value;

            consulta = consulta.Where(producto =>
                producto.Precio <= precioMaximo);
        }

        if (filtro.SoloConStock)
        {
            consulta = consulta.Where(producto =>
                producto.Stock > 0);
        }

        var total = await consulta.CountAsync(cancellationToken);

        // El Id al final hace el orden estable para que la paginación no repita productos.
        var ordenada = filtro.Orden switch
        {
            OrdenProductos.PrecioAscendente => consulta
                .OrderBy(producto => producto.Precio)
                .ThenBy(producto => producto.Id),

            OrdenProductos.PrecioDescendente => consulta
                .OrderByDescending(producto => producto.Precio)
                .ThenBy(producto => producto.Id),

            OrdenProductos.Novedades => consulta
                .OrderByDescending(producto => producto.FechaCreacionUtc)
                .ThenBy(producto => producto.Id),

            _ => consulta
                .OrderBy(producto => producto.Nombre)
                .ThenBy(producto => producto.Id)
        };

        var productos = await ordenada
            .Skip((filtro.Pagina - 1) * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .ToArrayAsync(cancellationToken);

        return (productos, total);
    }

    public async Task<IReadOnlyCollection<DatosFiltroProducto>> ObtenerDatosFiltrosAsync(
        CancellationToken cancellationToken = default)
    {
        // El catálogo es pequeño: se traen solo estas columnas y se agrega en memoria.
        return await _contexto.Productos
            .AsNoTracking()
            .Where(producto => producto.EstaActivo)
            .Select(producto => new DatosFiltroProducto(
                producto.Categoria,
                producto.Genero,
                producto.Precio,
                producto.Tallas,
                producto.Colores))
            .ToArrayAsync(cancellationToken);
    }

    private const string CaracterEscape = "\\";

    private static string EscaparPatronLike(string texto)
    {
        return texto
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}
