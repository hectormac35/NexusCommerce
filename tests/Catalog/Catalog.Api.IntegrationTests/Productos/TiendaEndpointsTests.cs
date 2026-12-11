using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Catalog.Api.IntegrationTests.Infraestructura;

namespace Catalog.Api.IntegrationTests.Productos;

/// <summary>
/// Endpoints públicos que usa la tienda Moncayo Outdoor: búsqueda, ficha por slug y filtros.
/// Se apoyan en los productos de ejemplo que carga el inicializador.
/// </summary>
[Collection(ColeccionCatalogoApi.Nombre)]
public sealed class TiendaEndpointsTests
{
    private readonly HttpClient _cliente;

    public TiendaEndpointsTests(
        CatalogoApiFixture fixture)
    {
        _cliente = fixture.Cliente;
    }

    [Fact]
    public async Task Buscar_SinParametros_DebeDevolverPrimeraPaginaDeDoce()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/productos/buscar");

        var raiz = contenido.RootElement;

        Assert.Equal(1, raiz.GetProperty("pagina").GetInt32());
        Assert.Equal(12, raiz.GetProperty("tamanoPagina").GetInt32());
        Assert.True(raiz.GetProperty("totalElementos").GetInt32() >= 20);
        Assert.Equal(12, raiz.GetProperty("elementos").GetArrayLength());
    }

    [Fact]
    public async Task Buscar_PorCategoriaYTalla_DebeDevolverSoloCoincidencias()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/productos/buscar?categoria=calzado&talla=42&tamanoPagina=48");

        var elementos = contenido.RootElement
            .GetProperty("elementos")
            .EnumerateArray()
            .ToArray();

        Assert.NotEmpty(elementos);

        Assert.All(elementos, producto =>
        {
            Assert.Equal(
                "Calzado",
                producto.GetProperty("categoria").GetString());

            Assert.Contains(
                "42",
                producto.GetProperty("tallas")
                    .EnumerateArray()
                    .Select(talla => talla.GetString()));
        });
    }

    [Fact]
    public async Task Buscar_PorTexto_DebeIgnorarMayusculas()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/productos/buscar?q=ANETO");

        var nombres = contenido.RootElement
            .GetProperty("elementos")
            .EnumerateArray()
            .Select(producto => producto.GetProperty("nombre").GetString())
            .ToArray();

        Assert.Contains("Chaqueta Aneto GORE-TEX Pro Hombre", nombres);
        Assert.Contains("Chaqueta Aneto GORE-TEX Pro Mujer", nombres);
        Assert.Contains("Mochila Aneto 45 L", nombres);
    }

    [Fact]
    public async Task Buscar_OrdenadoPorPrecioAscendente_DebeVenirOrdenado()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/productos/buscar?orden=precio-asc&tamanoPagina=48");

        var precios = contenido.RootElement
            .GetProperty("elementos")
            .EnumerateArray()
            .Select(producto => producto.GetProperty("precio").GetDecimal())
            .ToArray();

        Assert.Equal(precios.Order().ToArray(), precios);
    }

    [Fact]
    public async Task Buscar_ConParametrosInvalidos_DebeDevolverBadRequest()
    {
        var respuesta = await _cliente.GetAsync(
            "/api/catalogo/productos/buscar?pagina=0&orden=popularidad");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task ObtenerPorSlug_ConProductoDeEjemplo_DebeDevolverFicha()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/productos/slug/bota-vignemale-gtx-mujer");

        var raiz = contenido.RootElement;

        Assert.Equal("Bota Vignemale GTX Mujer", raiz.GetProperty("nombre").GetString());
        Assert.Equal("bota-vignemale-gtx-mujer", raiz.GetProperty("slug").GetString());
        Assert.Equal("Mujer", raiz.GetProperty("genero").GetString());
        Assert.Equal(2, raiz.GetProperty("imagenesUrl").GetArrayLength());
    }

    [Fact]
    public async Task Buscar_PorGeneroMujer_DebeIncluirMujerYUnisex()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/productos/buscar?genero=mujer&tamanoPagina=48");

        var generos = contenido.RootElement
            .GetProperty("elementos")
            .EnumerateArray()
            .Select(producto => producto.GetProperty("genero").GetString())
            .ToArray();

        Assert.Contains("Mujer", generos);
        Assert.Contains("Unisex", generos);
        Assert.DoesNotContain("Hombre", generos);
    }

    [Fact]
    public async Task Buscar_ConGeneroInvalido_DebeDevolverBadRequest()
    {
        var respuesta = await _cliente.GetAsync(
            "/api/catalogo/productos/buscar?genero=ninos");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task ObtenerPorSlug_Inexistente_DebeDevolverNotFound()
    {
        var respuesta = await _cliente.GetAsync(
            "/api/catalogo/productos/slug/no-existe-este-producto");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task CrearProducto_ConDatosDeTienda_DebeConsultarsePorSlug()
    {
        var sufijo = Guid.NewGuid().ToString("N");
        var slug = $"gorro-moncayo-{sufijo}";

        var peticion = new
        {
            nombre = $"Gorro Moncayo {sufijo}",
            descripcion = "Gorro de lana merino.",
            precio = 29.90m,
            stock = 10,
            categoria = "Accesorios",
            slug,
            imagenesUrl = new[] { $"/imagenes/productos/{slug}-1.jpg" },
            tallas = new[] { "única" },
            colores = new[] { "Grafito" },
            genero = "mujer"
        };

        var respuestaCreacion = await _cliente.PostAsJsonAsync(
            "/api/catalogo/productos",
            peticion);

        Assert.Equal(HttpStatusCode.Created, respuestaCreacion.StatusCode);

        using var contenido = await ObtenerJsonAsync(
            $"/api/catalogo/productos/slug/{slug}");

        Assert.Equal(
            "ÚNICA",
            contenido.RootElement
                .GetProperty("tallas")[0]
                .GetString());

        Assert.Equal(
            "Mujer",
            contenido.RootElement
                .GetProperty("genero")
                .GetString());
    }

    [Fact]
    public async Task ObtenerFiltros_DebeIncluirCategoriasTallasYPrecios()
    {
        using var contenido = await ObtenerJsonAsync(
            "/api/catalogo/filtros");

        var raiz = contenido.RootElement;

        var categorias = raiz.GetProperty("categorias")
            .EnumerateArray()
            .Select(categoria => categoria.GetProperty("nombre").GetString())
            .ToArray();

        Assert.Contains("Chaquetas", categorias);
        Assert.Contains("Calzado", categorias);
        Assert.Contains("M", raiz.GetProperty("tallas")
            .EnumerateArray()
            .Select(talla => talla.GetString()));
        Assert.True(raiz.GetProperty("precioMinimo").GetDecimal() > 0);

        var generos = raiz.GetProperty("generos")
            .EnumerateArray()
            .Select(genero => genero.GetProperty("nombre").GetString())
            .ToArray();

        Assert.Equal(new[] { "Hombre", "Mujer" }, generos);
    }

    private async Task<JsonDocument> ObtenerJsonAsync(string ruta)
    {
        var respuesta = await _cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        return JsonDocument.Parse(
            await respuesta.Content.ReadAsStringAsync());
    }
}
