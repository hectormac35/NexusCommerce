using Catalog.Application.Abstracciones.Persistencia;
using MediatR;

namespace Catalog.Application.Productos.Consultas.ObtenerFiltrosCatalogo;

internal sealed class ObtenerFiltrosCatalogoConsultaHandler
    : IRequestHandler<ObtenerFiltrosCatalogoConsulta, FiltrosCatalogoDto>
{
    // Orden natural de las tallas de ropa; el resto va después (números de calzado
    // de menor a mayor y, al final, cualquier otra talla por orden alfabético).
    private static readonly string[] OrdenTallasRopa =
        ["XXS", "XS", "S", "M", "L", "XL", "XXL", "XXXL"];

    private readonly IConsultaProductos _consultaProductos;

    public ObtenerFiltrosCatalogoConsultaHandler(
        IConsultaProductos consultaProductos)
    {
        _consultaProductos = consultaProductos;
    }

    public async Task<FiltrosCatalogoDto> Handle(
        ObtenerFiltrosCatalogoConsulta request,
        CancellationToken cancellationToken)
    {
        var datos = await _consultaProductos.ObtenerDatosFiltrosAsync(
            cancellationToken);

        var categorias = datos
            .GroupBy(dato => dato.Categoria)
            .Select(grupo => new CategoriaFiltroDto(grupo.Key, grupo.Count()))
            .OrderBy(categoria => categoria.Nombre, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();

        // Igual que en la búsqueda: la sección de hombre o de mujer cuenta también lo Unisex.
        var generos = new[] { Catalog.Domain.Productos.Generos.Hombre, Catalog.Domain.Productos.Generos.Mujer }
            .Select(genero => new CategoriaFiltroDto(
                genero,
                datos.Count(dato => dato.Genero == genero || dato.Genero == Catalog.Domain.Productos.Generos.Unisex)))
            .Where(genero => datos.Any(dato => dato.Genero == genero.Nombre))
            .ToArray();

        var tallas = OrdenarTallas(
            datos.SelectMany(dato => dato.Tallas).Distinct(StringComparer.Ordinal));

        var colores = datos
            .SelectMany(dato => dato.Colores)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(color => color, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();

        return new FiltrosCatalogoDto(
            categorias,
            generos,
            tallas,
            colores,
            datos.Count == 0 ? null : datos.Min(dato => dato.Precio),
            datos.Count == 0 ? null : datos.Max(dato => dato.Precio));
    }

    internal static string[] OrdenarTallas(IEnumerable<string> tallas)
    {
        return tallas
            .OrderBy(talla => Grupo(talla))
            .ThenBy(talla => Array.IndexOf(OrdenTallasRopa, talla))
            .ThenBy(talla => decimal.TryParse(
                talla.Replace(',', '.'),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out var numero) ? numero : 0m)
            .ThenBy(talla => talla, StringComparer.Ordinal)
            .ToArray();

        static int Grupo(string talla)
        {
            if (Array.IndexOf(OrdenTallasRopa, talla) >= 0)
            {
                return 0;
            }

            return decimal.TryParse(
                talla.Replace(',', '.'),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out _)
                ? 1
                : 2;
        }
    }
}
