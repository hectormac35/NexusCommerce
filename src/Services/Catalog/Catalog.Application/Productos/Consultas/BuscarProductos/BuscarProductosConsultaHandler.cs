using Catalog.Application.Abstracciones.Persistencia;
using Catalog.Application.Common.Paginacion;
using MediatR;

namespace Catalog.Application.Productos.Consultas.BuscarProductos;

internal sealed class BuscarProductosConsultaHandler
    : IRequestHandler<BuscarProductosConsulta, PaginaResultado<ProductoDto>>
{
    private readonly IConsultaProductos _consultaProductos;

    public BuscarProductosConsultaHandler(
        IConsultaProductos consultaProductos)
    {
        _consultaProductos = consultaProductos;
    }

    public async Task<PaginaResultado<ProductoDto>> Handle(
        BuscarProductosConsulta request,
        CancellationToken cancellationToken)
    {
        var orden = string.IsNullOrWhiteSpace(request.Orden)
            ? OrdenProductos.Nombre
            : BuscarProductosConsulta.OrdenesAdmitidos[request.Orden.Trim()];

        var filtro = new FiltroBusquedaProductos(
            Limpiar(request.Texto),
            Limpiar(request.Categoria),
            Limpiar(request.Talla)?.ToUpperInvariant(),
            Limpiar(request.Color),
            Catalog.Domain.Productos.Generos.Normalizar(request.Genero),
            request.PrecioMinimo,
            request.PrecioMaximo,
            request.SoloConStock,
            orden,
            request.Pagina,
            request.TamanoPagina);

        var (productos, total) = await _consultaProductos.BuscarAsync(
            filtro,
            cancellationToken);

        return PaginaResultado<ProductoDto>.Crear(
            productos
                .Select(producto => producto.ADto())
                .ToArray(),
            request.Pagina,
            request.TamanoPagina,
            total);
    }

    private static string? Limpiar(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim();
    }
}
