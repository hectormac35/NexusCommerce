using Catalog.Domain.Excepciones;
using Catalog.Domain.Productos;

namespace Catalog.Domain.UnitTests.Productos;

public sealed class ProductoTests
{
    [Fact]
    public void CrearProducto_ConDatosValidos_DebeCrearProductoActivo()
    {
        var producto = CrearProducto();

        Assert.NotEqual(Guid.Empty, producto.Id);
        Assert.Equal("Teclado mecánico", producto.Nombre);
        Assert.Equal(89.99m, producto.Precio);
        Assert.Equal(10, producto.Stock);
        Assert.True(producto.EstaActivo);
        Assert.True(producto.TieneStock);
        Assert.Null(producto.FechaActualizacionUtc);
    }

    [Fact]
    public void CrearProducto_ConNombreVacio_DebeLanzarExcepcionDominio()
    {
        var excepcion = Assert.Throws<ExcepcionDominio>(() =>
            new Producto(
                Guid.NewGuid(),
                " ",
                "Descripción válida",
                50m,
                5,
                "Periféricos"));

        Assert.Equal(
            "El nombre del producto es obligatorio.",
            excepcion.Message);
    }

    [Fact]
    public void CrearProducto_ConPrecioCero_DebeLanzarExcepcionDominio()
    {
        var excepcion = Assert.Throws<ExcepcionDominio>(() =>
            new Producto(
                Guid.NewGuid(),
                "Producto",
                "Descripción válida",
                0m,
                5,
                "Periféricos"));

        Assert.Equal(
            "El precio del producto debe ser mayor que cero.",
            excepcion.Message);
    }

    [Fact]
    public void CrearProducto_ConStockNegativo_DebeLanzarExcepcionDominio()
    {
        var excepcion = Assert.Throws<ExcepcionDominio>(() =>
            new Producto(
                Guid.NewGuid(),
                "Producto",
                "Descripción válida",
                10m,
                -1,
                "Periféricos"));

        Assert.Equal(
            "El stock no puede ser negativo.",
            excepcion.Message);
    }

    [Fact]
    public void IncrementarStock_ConCantidadValida_DebeAumentarStock()
    {
        var producto = CrearProducto();

        producto.IncrementarStock(5);

        Assert.Equal(15, producto.Stock);
        Assert.NotNull(producto.FechaActualizacionUtc);
    }

    [Fact]
    public void ReducirStock_ConCantidadValida_DebeReducirStock()
    {
        var producto = CrearProducto();

        producto.ReducirStock(4);

        Assert.Equal(6, producto.Stock);
        Assert.True(producto.TieneStock);
        Assert.NotNull(producto.FechaActualizacionUtc);
    }

    [Fact]
    public void ReducirStock_HastaCero_DebeIndicarQueNoTieneStock()
    {
        var producto = CrearProducto();

        producto.ReducirStock(10);

        Assert.Equal(0, producto.Stock);
        Assert.False(producto.TieneStock);
    }

    [Fact]
    public void ReducirStock_PorEncimaDelDisponible_DebeLanzarExcepcionDominio()
    {
        var producto = CrearProducto();

        var excepcion = Assert.Throws<ExcepcionDominio>(() =>
            producto.ReducirStock(11));

        Assert.Equal(
            "No existe stock suficiente. Disponible: 10.",
            excepcion.Message);
    }

    [Fact]
    public void Desactivar_DebeCambiarEstadoAInactivo()
    {
        var producto = CrearProducto();

        producto.Desactivar();

        Assert.False(producto.EstaActivo);
        Assert.NotNull(producto.FechaActualizacionUtc);
    }

    [Fact]
    public void CrearProducto_SinSlug_DebeGenerarloDesdeElNombre()
    {
        var producto = CrearProducto();

        Assert.Equal("teclado-mecanico", producto.Slug);
        Assert.Empty(producto.ImagenesUrl);
        Assert.Empty(producto.Tallas);
        Assert.Empty(producto.Colores);
    }

    [Fact]
    public void CrearProducto_ConSlugInvalido_DebeLanzarExcepcionDominio()
    {
        Assert.Throws<ExcepcionDominio>(() =>
            new Producto(
                Guid.NewGuid(),
                "Chaqueta Aneto",
                "Chaqueta impermeable.",
                389m,
                5,
                "Chaquetas",
                slug: "Chaqueta Aneto"));
    }

    [Fact]
    public void CrearProducto_ConDatosDeTienda_DebeNormalizarlos()
    {
        var producto = new Producto(
            Guid.NewGuid(),
            "Chaqueta Aneto",
            "Chaqueta impermeable.",
            389m,
            5,
            "Chaquetas",
            "chaqueta-aneto",
            ["/imagenes/productos/chaqueta-aneto-1.jpg", "https://cdn.ejemplo.com/foto.jpg", " "],
            [" m", "M", "l"],
            ["Grafito", "grafito", " Naranja señal "]);

        Assert.Equal("chaqueta-aneto", producto.Slug);
        Assert.Equal(2, producto.ImagenesUrl.Count);
        Assert.Equal(new[] { "M", "L" }, producto.Tallas);
        Assert.Equal(new[] { "Grafito", "Naranja señal" }, producto.Colores);
    }

    [Theory]
    [InlineData("imagenes/foto.jpg")]
    [InlineData("//otro-dominio.com/foto.jpg")]
    [InlineData("ftp://servidor/foto.jpg")]
    public void CambiarImagenes_ConRutaInvalida_DebeLanzarExcepcionDominio(
        string ruta)
    {
        var producto = CrearProducto();

        Assert.Throws<ExcepcionDominio>(() =>
            producto.CambiarImagenes([ruta]));
    }

    [Fact]
    public void CambiarImagenes_ConMasDeDiez_DebeLanzarExcepcionDominio()
    {
        var producto = CrearProducto();

        var imagenes = Enumerable.Range(1, 11)
            .Select(numero => $"/imagenes/{numero}.jpg");

        Assert.Throws<ExcepcionDominio>(() =>
            producto.CambiarImagenes(imagenes));
    }

    [Fact]
    public void CrearProducto_SinGenero_DebeSerUnisex()
    {
        Assert.Equal(Generos.Unisex, CrearProducto().Genero);
    }

    [Fact]
    public void CambiarGenero_DebeNormalizarElValor()
    {
        var producto = CrearProducto();

        producto.CambiarGenero("mujer");

        Assert.Equal(Generos.Mujer, producto.Genero);
    }

    [Fact]
    public void CambiarGenero_ConValorDesconocido_DebeLanzarExcepcionDominio()
    {
        var producto = CrearProducto();

        Assert.Throws<ExcepcionDominio>(() => producto.CambiarGenero("niños"));
    }

    [Fact]
    public void CambiarSlug_ConSlugValido_DebeActualizarFecha()
    {
        var producto = CrearProducto();

        producto.CambiarSlug("teclado-compacto");

        Assert.Equal("teclado-compacto", producto.Slug);
        Assert.NotNull(producto.FechaActualizacionUtc);
    }

    [Fact]
    public void AsignarSlugSiFalta_ConSlugYaAsignado_NoDebeCambiarlo()
    {
        var producto = CrearProducto();

        producto.AsignarSlugSiFalta("otro-slug");

        Assert.Equal("teclado-mecanico", producto.Slug);
    }

    private static Producto CrearProducto()
    {
        return new Producto(
            Guid.NewGuid(),
            "Teclado mecánico",
            "Teclado mecánico compacto.",
            89.99m,
            10,
            "Periféricos");
    }
}
