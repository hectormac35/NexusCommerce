using Catalog.Api.Contratos.Productos;
using Catalog.Application.Common.Errors;
using Catalog.Application.Productos;
using Catalog.Application.Productos.Comandos.CrearProducto;
using Catalog.Application.Productos.Comandos.DesactivarProducto;
using Catalog.Application.Productos.Comandos.ActualizarProducto;
using Catalog.Application.Common.Paginacion;
using Catalog.Application.Productos.Consultas.BuscarProductos;
using Catalog.Application.Productos.Consultas.ObtenerFiltrosCatalogo;
using Catalog.Application.Productos.Consultas.ObtenerProductoPorId;
using Catalog.Application.Productos.Consultas.ObtenerProductoPorSlug;
using Catalog.Application.Productos.Consultas.ObtenerProductos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("api/catalogo/productos")]
public sealed class ProductosController : ControllerBase
{
    private readonly ISender _sender;

    public ProductosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<ProductoDto>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ProductoDto>>>
        ObtenerTodos(CancellationToken cancellationToken)
    {
        var productos = await _sender.Send(
            new ObtenerProductosConsulta(),
            cancellationToken);

        return Ok(productos);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> ObtenerPorId(
        Guid id,
        CancellationToken cancellationToken)
    {
        var producto = await _sender.Send(
            new ObtenerProductoPorIdConsulta(id),
            cancellationToken);

        return producto is null
            ? NotFound()
            : Ok(producto);
    }

    /// <summary>
    /// Búsqueda paginada para la tienda. Todos los parámetros son opcionales.
    /// Ejemplo: /api/catalogo/productos/buscar?categoria=Chaquetas&amp;talla=M&amp;orden=precio-asc&amp;pagina=1
    /// </summary>
    [HttpGet("buscar")]
    [ProducesResponseType<PaginaResultado<ProductoDto>>(
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginaResultado<ProductoDto>>> Buscar(
        [FromQuery(Name = "q")] string? texto,
        [FromQuery] string? categoria,
        [FromQuery] string? talla,
        [FromQuery] string? color,
        [FromQuery] string? genero,
        [FromQuery] decimal? precioMin,
        [FromQuery] decimal? precioMax,
        [FromQuery] bool conStock = false,
        [FromQuery] string? orden = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = BuscarProductosConsulta.TamanoPaginaPorDefecto,
        CancellationToken cancellationToken = default)
    {
        var resultado = await _sender.Send(
            new BuscarProductosConsulta(
                texto,
                categoria,
                talla,
                color,
                genero,
                precioMin,
                precioMax,
                conStock,
                orden,
                pagina,
                tamanoPagina),
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("slug/{slug}")]
    [ProducesResponseType<ProductoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> ObtenerPorSlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var producto = await _sender.Send(
            new ObtenerProductoPorSlugConsulta(slug),
            cancellationToken);

        return producto is null
            ? NotFound()
            : Ok(producto);
    }

    /// <summary>Categorías, tallas, colores y rango de precios para los filtros de la tienda.</summary>
    [HttpGet("~/api/catalogo/filtros")]
    [ProducesResponseType<FiltrosCatalogoDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<FiltrosCatalogoDto>> ObtenerFiltros(
        CancellationToken cancellationToken)
    {
        var filtros = await _sender.Send(
            new ObtenerFiltrosCatalogoConsulta(),
            cancellationToken);

        return Ok(filtros);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ProducesResponseType<CrearProductoRespuesta>(
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CrearProductoRespuesta>> Crear(
        CrearProductoSolicitud solicitud,
        CancellationToken cancellationToken)
    {
        var comando = new CrearProductoComando(
            solicitud.Nombre,
            solicitud.Descripcion,
            solicitud.Precio,
            solicitud.Stock,
            solicitud.Categoria,
            solicitud.Slug,
            solicitud.ImagenesUrl,
            solicitud.Tallas,
            solicitud.Colores,
            solicitud.Genero);

        var resultado = await _sender.Send(
            comando,
            cancellationToken);

        if (resultado.EsFallo)
        {
            var problema = new ProblemDetails
            {
                Status = resultado.Error.Tipo switch
                {
                    TipoError.Conflicto =>
                        StatusCodes.Status409Conflict,

                    TipoError.Validacion =>
                        StatusCodes.Status400BadRequest,

                    _ => StatusCodes.Status500InternalServerError
                },
                Title = resultado.Error.Codigo,
                Detail = resultado.Error.Mensaje,
                Instance = HttpContext.Request.Path
            };

            return StatusCode(problema.Status.Value, problema);
        }

        var respuesta = new CrearProductoRespuesta(
            resultado.Valor);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = resultado.Valor },
            respuesta);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(
        Guid id,
        ActualizarProductoSolicitud solicitud,
        CancellationToken cancellationToken)
    {
        var comando = new ActualizarProductoComando(
            id,
            solicitud.Nombre,
            solicitud.Descripcion,
            solicitud.Precio,
            solicitud.Categoria,
            solicitud.Slug,
            solicitud.ImagenesUrl,
            solicitud.Tallas,
            solicitud.Colores,
            solicitud.Genero);

        var resultado = await _sender.Send(
            comando,
            cancellationToken);

        if (resultado.EsExitoso)
        {
            return NoContent();
        }

        var problema = new ProblemDetails
        {
            Status = resultado.Error.Tipo switch
            {
                TipoError.NoEncontrado =>
                    StatusCodes.Status404NotFound,

                TipoError.Conflicto =>
                    StatusCodes.Status409Conflict,

                TipoError.Validacion =>
                    StatusCodes.Status400BadRequest,

                _ => StatusCodes.Status500InternalServerError
            },
            Title = resultado.Error.Codigo,
            Detail = resultado.Error.Mensaje,
            Instance = HttpContext.Request.Path
        };

        return StatusCode(
            problema.Status.Value,
            problema);
    }


    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(
        Guid id,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(
            new DesactivarProductoComando(id),
            cancellationToken);

        if (resultado.EsExitoso)
        {
            return NoContent();
        }

        var problema = new ProblemDetails
        {
            Status = resultado.Error.Tipo switch
            {
                TipoError.NoEncontrado =>
                    StatusCodes.Status404NotFound,

                _ => StatusCodes.Status500InternalServerError
            },
            Title = resultado.Error.Codigo,
            Detail = resultado.Error.Mensaje,
            Instance = HttpContext.Request.Path
        };

        return StatusCode(
            problema.Status.Value,
            problema);
    }

}
