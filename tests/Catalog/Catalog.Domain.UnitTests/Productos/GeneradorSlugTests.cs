using Catalog.Domain.Excepciones;
using Catalog.Domain.Productos;

namespace Catalog.Domain.UnitTests.Productos;

public sealed class GeneradorSlugTests
{
    [Theory]
    [InlineData("Chaqueta Aneto GORE-TEX Pro", "chaqueta-aneto-gore-tex-pro")]
    [InlineData("  Saco Ibón -10 °C  ", "saco-ibon-10-c")]
    [InlineData("Peña Oroel 2P", "pena-oroel-2p")]
    [InlineData("Mochila   Aneto -- 45 L", "mochila-aneto-45-l")]
    public void Generar_DebeQuitarTildesEspaciosYSimbolos(
        string texto,
        string esperado)
    {
        Assert.Equal(esperado, GeneradorSlug.Generar(texto));
    }

    [Fact]
    public void Generar_ConTextoMuyLargo_DebeCortarloSinGuionFinal()
    {
        var texto = string.Join(" ", Enumerable.Repeat("montana", 40));

        var slug = GeneradorSlug.Generar(texto);

        Assert.True(slug.Length <= GeneradorSlug.LongitudMaxima);
        Assert.False(slug.EndsWith('-'));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("!!! ???")]
    public void Generar_SinLetrasNiNumeros_DebeLanzarExcepcionDominio(
        string texto)
    {
        Assert.Throws<ExcepcionDominio>(() => GeneradorSlug.Generar(texto));
    }

    [Theory]
    [InlineData("chaqueta-aneto", true)]
    [InlineData("bota-42", true)]
    [InlineData("Chaqueta-Aneto", false)]
    [InlineData("chaqueta--aneto", false)]
    [InlineData("-chaqueta", false)]
    [InlineData("chaqueta aneto", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void EsValido_DebeAceptarSoloMinusculasNumerosYGuiones(
        string? slug,
        bool esperado)
    {
        Assert.Equal(esperado, GeneradorSlug.EsValido(slug));
    }
}
