using Catalog.Application.Productos.Consultas.BuscarProductos;

namespace Catalog.Application.UnitTests.Productos.Consultas;

public sealed class BuscarProductosConsultaValidadorTests
{
    private readonly BuscarProductosConsultaValidador _validador = new();

    [Fact]
    public void Validar_SinParametros_DebeSerValida()
    {
        var resultado = _validador.Validate(new BuscarProductosConsulta());

        Assert.True(resultado.IsValid);
    }

    [Theory]
    [InlineData("nombre")]
    [InlineData("PRECIO-ASC")]
    [InlineData("precio-desc")]
    [InlineData("novedades")]
    public void Validar_ConOrdenAdmitido_DebeSerValida(string orden)
    {
        var resultado = _validador.Validate(
            new BuscarProductosConsulta(Orden: orden));

        Assert.True(resultado.IsValid);
    }

    [Fact]
    public void Validar_ConOrdenDesconocido_DebeFallar()
    {
        var resultado = _validador.Validate(
            new BuscarProductosConsulta(Orden: "popularidad"));

        Assert.Contains(
            resultado.Errors,
            error => error.PropertyName == nameof(BuscarProductosConsulta.Orden));
    }

    [Theory]
    [InlineData(0, 12)]
    [InlineData(1, 0)]
    [InlineData(1, 49)]
    public void Validar_ConPaginacionFueraDeRango_DebeFallar(
        int pagina,
        int tamanoPagina)
    {
        var resultado = _validador.Validate(
            new BuscarProductosConsulta(
                Pagina: pagina,
                TamanoPagina: tamanoPagina));

        Assert.False(resultado.IsValid);
    }

    [Theory]
    [InlineData("Hombre", true)]
    [InlineData("mujer", true)]
    [InlineData("Unisex", true)]
    [InlineData("niños", false)]
    public void Validar_Genero(string genero, bool esValida)
    {
        var resultado = _validador.Validate(
            new BuscarProductosConsulta(Genero: genero));

        Assert.Equal(esValida, resultado.IsValid);
    }

    [Fact]
    public void Validar_ConPrecioMaximoMenorQueMinimo_DebeFallar()
    {
        var resultado = _validador.Validate(
            new BuscarProductosConsulta(
                PrecioMinimo: 200m,
                PrecioMaximo: 100m));

        Assert.Contains(
            resultado.Errors,
            error => error.PropertyName == nameof(BuscarProductosConsulta.PrecioMaximo));
    }
}
