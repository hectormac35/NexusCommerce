using MediatR;

namespace Catalog.Application.Productos.Consultas.ObtenerProductoPorSlug;

public sealed record ObtenerProductoPorSlugConsulta(string Slug)
    : IRequest<ProductoDto?>;
