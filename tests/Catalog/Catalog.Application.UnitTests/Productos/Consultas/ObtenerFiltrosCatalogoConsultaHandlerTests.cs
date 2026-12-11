using Catalog.Application.Abstracciones.Persistencia;
using Catalog.Application.Productos.Consultas.ObtenerFiltrosCatalogo;
using NSubstitute;

namespace Catalog.Application.UnitTests.Productos.Consultas;

public sealed class ObtenerFiltrosCatalogoConsultaHandlerTests
{
    [Fact]
    public void OrdenarTallas_DebeSeguirOrdenDeRopaLuegoNumerosYLuegoElResto()
    {
        var tallas = ObtenerFiltrosCatalogoConsultaHandler.OrdenarTallas(
            ["ÚNICA", "42", "XL", "S", "39", "M", "125 CM", "40"]);

        Assert.Equal(
            new[] { "S", "M", "XL", "39", "40", "42", "125 CM", "ÚNICA" },
            tallas);
    }

    [Fact]
    public async Task Handle_DebeAgruparCategoriasYCalcularRangoDePrecios()
    {
        var consulta = Substitute.For<IConsultaProductos>();

        consulta
            .ObtenerDatosFiltrosAsync(Arg.Any<CancellationToken>())
            .Returns(new DatosFiltroProducto[]
            {
                new("Chaquetas", "Hombre", 389m, ["M", "L"], ["Grafito"]),
                new("Chaquetas", "Mujer", 169m, ["S", "M"], ["Negro", "grafito"]),
                new("Calzado", "Unisex", 279m, ["42", "41"], ["Naranja señal"])
            });

        var handler = new ObtenerFiltrosCatalogoConsultaHandler(consulta);

        var filtros = await handler.Handle(
            new ObtenerFiltrosCatalogoConsulta(),
            CancellationToken.None);

        Assert.Equal(2, filtros.Categorias.Count);
        Assert.Contains(filtros.Categorias, categoria =>
            categoria.Nombre == "Chaquetas" && categoria.TotalProductos == 2);
        Assert.Equal(new[] { "S", "M", "L", "41", "42" }, filtros.Tallas);
        Assert.Equal(3, filtros.Colores.Count);
        Assert.Equal(169m, filtros.PrecioMinimo);
        // Cada sección cuenta sus productos más los unisex.
        Assert.Equal(2, filtros.Generos.Single(genero => genero.Nombre == "Hombre").TotalProductos);
        Assert.Equal(2, filtros.Generos.Single(genero => genero.Nombre == "Mujer").TotalProductos);
        Assert.Equal(389m, filtros.PrecioMaximo);
    }

    [Fact]
    public async Task Handle_SinProductos_DebeDevolverFiltrosVacios()
    {
        var consulta = Substitute.For<IConsultaProductos>();

        consulta
            .ObtenerDatosFiltrosAsync(Arg.Any<CancellationToken>())
            .Returns(Array.Empty<DatosFiltroProducto>());

        var handler = new ObtenerFiltrosCatalogoConsultaHandler(consulta);

        var filtros = await handler.Handle(
            new ObtenerFiltrosCatalogoConsulta(),
            CancellationToken.None);

        Assert.Empty(filtros.Categorias);
        Assert.Null(filtros.PrecioMinimo);
        Assert.Null(filtros.PrecioMaximo);
    }
}
