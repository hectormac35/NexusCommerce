using Catalog.Application.Abstracciones.Persistencia;
using MediatR;

namespace Catalog.Application.Productos.Consultas.ObtenerProductoPorSlug;

internal sealed class ObtenerProductoPorSlugConsultaHandler
    : IRequestHandler<ObtenerProductoPorSlugConsulta, ProductoDto?>
{
    private readonly IConsultaProductos _consultaProductos;

    public ObtenerProductoPorSlugConsultaHandler(
        IConsultaProductos consultaProductos)
    {
        _consultaProductos = consultaProductos;
    }

    public async Task<ProductoDto?> Handle(
        ObtenerProductoPorSlugConsulta request,
        CancellationToken cancellationToken)
    {
        var slug = request.Slug?.Trim().ToLowerInvariant();

        if (string.IsNullOrEmpty(slug))
        {
            return null;
        }

        var producto = await _consultaProductos.ObtenerPorSlugAsync(
            slug,
            cancellationToken);

        return producto?.ADto();
    }
}
