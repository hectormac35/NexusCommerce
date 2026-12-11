using Catalog.Domain.Excepciones;

namespace Catalog.Domain.Productos;

public sealed class Producto
{
    private const int LongitudMaximaNombre = 150;
    private const int LongitudMaximaDescripcion = 1_000;
    private const int LongitudMaximaCategoria = 100;
    private const int MaximoImagenes = 10;
    private const int LongitudMaximaUrlImagen = 500;
    private const int MaximoTallas = 20;
    private const int LongitudMaximaTalla = 20;
    private const int MaximoColores = 20;
    private const int LongitudMaximaColor = 40;

    private Producto()
    {
    }

    public Producto(
        Guid id,
        string nombre,
        string descripcion,
        decimal precio,
        int stock,
        string categoria,
        string? slug = null,
        IEnumerable<string>? imagenesUrl = null,
        IEnumerable<string>? tallas = null,
        IEnumerable<string>? colores = null,
        string? genero = null)
    {
        if (id == Guid.Empty)
        {
            throw new ExcepcionDominio(
                "El identificador del producto no puede estar vacío.");
        }

        Id = id;
        CambiarNombre(nombre);
        CambiarDescripcion(descripcion);
        CambiarPrecio(precio);
        CambiarCategoria(categoria);
        EstablecerStock(stock);

        Slug = string.IsNullOrWhiteSpace(slug)
            ? GeneradorSlug.Generar(Nombre)
            : ValidarSlug(slug);

        ImagenesUrl = NormalizarImagenes(imagenesUrl);
        Tallas = NormalizarTallas(tallas);
        Colores = NormalizarColores(colores);
        Genero = ValidarGenero(genero);

        EstaActivo = true;
        FechaCreacionUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Nombre { get; private set; } = string.Empty;

    public string Descripcion { get; private set; } = string.Empty;

    public decimal Precio { get; private set; }

    public int Stock { get; private set; }

    public string Categoria { get; private set; } = string.Empty;

    /// <summary>Identificador legible para la URL de la ficha de producto.</summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>
    /// Rutas de las fotos, absolutas (https://…) o relativas a la web (/imagenes/…).
    /// La primera es la principal.
    /// </summary>
    public IReadOnlyList<string> ImagenesUrl { get; private set; } = [];

    public IReadOnlyList<string> Tallas { get; private set; } = [];

    public IReadOnlyList<string> Colores { get; private set; } = [];

    /// <summary>Hombre, Mujer o Unisex (por defecto).</summary>
    public string Genero { get; private set; } = Generos.Unisex;

    public bool EstaActivo { get; private set; }

    public DateTime FechaCreacionUtc { get; private set; }

    public DateTime? FechaActualizacionUtc { get; private set; }

    public bool TieneStock => Stock > 0;

    public void ActualizarInformacion(
        string nombre,
        string descripcion,
        decimal precio,
        string categoria)
    {
        CambiarNombre(nombre);
        CambiarDescripcion(descripcion);
        CambiarPrecio(precio);
        CambiarCategoria(categoria);
        MarcarComoActualizado();
    }

    public void CambiarSlug(string slug)
    {
        Slug = ValidarSlug(slug);
        MarcarComoActualizado();
    }

    /// <summary>
    /// Para productos guardados antes de que existiera el slug.
    /// </summary>
    public void AsignarSlugSiFalta(string slug)
    {
        if (string.IsNullOrEmpty(Slug))
        {
            Slug = ValidarSlug(slug);
        }
    }

    public void CambiarImagenes(IEnumerable<string> imagenesUrl)
    {
        ImagenesUrl = NormalizarImagenes(imagenesUrl);
        MarcarComoActualizado();
    }

    public void CambiarTallas(IEnumerable<string> tallas)
    {
        Tallas = NormalizarTallas(tallas);
        MarcarComoActualizado();
    }

    public void CambiarColores(IEnumerable<string> colores)
    {
        Colores = NormalizarColores(colores);
        MarcarComoActualizado();
    }

    public void CambiarGenero(string genero)
    {
        Genero = ValidarGenero(genero);
        MarcarComoActualizado();
    }

    public void IncrementarStock(int cantidad)
    {
        ValidarCantidadPositiva(cantidad);

        checked
        {
            Stock += cantidad;
        }

        MarcarComoActualizado();
    }

    public void ReducirStock(int cantidad)
    {
        ValidarCantidadPositiva(cantidad);

        if (cantidad > Stock)
        {
            throw new ExcepcionDominio(
                $"No existe stock suficiente. Disponible: {Stock}.");
        }

        Stock -= cantidad;
        MarcarComoActualizado();
    }

    public void Activar()
    {
        EstaActivo = true;
        MarcarComoActualizado();
    }

    public void Desactivar()
    {
        EstaActivo = false;
        MarcarComoActualizado();
    }

    private void CambiarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ExcepcionDominio(
                "El nombre del producto es obligatorio.");
        }

        nombre = nombre.Trim();

        if (nombre.Length > LongitudMaximaNombre)
        {
            throw new ExcepcionDominio(
                $"El nombre no puede superar los {LongitudMaximaNombre} caracteres.");
        }

        Nombre = nombre;
    }

    private void CambiarDescripcion(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new ExcepcionDominio(
                "La descripción del producto es obligatoria.");
        }

        descripcion = descripcion.Trim();

        if (descripcion.Length > LongitudMaximaDescripcion)
        {
            throw new ExcepcionDominio(
                $"La descripción no puede superar los {LongitudMaximaDescripcion} caracteres.");
        }

        Descripcion = descripcion;
    }

    private void CambiarPrecio(decimal precio)
    {
        if (precio <= 0)
        {
            throw new ExcepcionDominio(
                "El precio del producto debe ser mayor que cero.");
        }

        Precio = decimal.Round(
            precio,
            2,
            MidpointRounding.AwayFromZero);
    }

    private void EstablecerStock(int stock)
    {
        if (stock < 0)
        {
            throw new ExcepcionDominio(
                "El stock no puede ser negativo.");
        }

        Stock = stock;
    }

    private void CambiarCategoria(string categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
        {
            throw new ExcepcionDominio(
                "La categoría del producto es obligatoria.");
        }

        categoria = categoria.Trim();

        if (categoria.Length > LongitudMaximaCategoria)
        {
            throw new ExcepcionDominio(
                $"La categoría no puede superar los {LongitudMaximaCategoria} caracteres.");
        }

        Categoria = categoria;
    }

    private static string ValidarGenero(string? genero)
    {
        if (string.IsNullOrWhiteSpace(genero))
        {
            return Generos.Unisex;
        }

        return Generos.Normalizar(genero)
            ?? throw new ExcepcionDominio(
                $"El género debe ser {string.Join(", ", Generos.Todos)}.");
    }

    private static string ValidarSlug(string slug)
    {
        slug = slug?.Trim() ?? string.Empty;

        if (!GeneradorSlug.EsValido(slug))
        {
            throw new ExcepcionDominio(
                "El slug solo puede contener minúsculas sin tildes, números y guiones " +
                $"(por ejemplo, chaqueta-aneto) y no puede superar los {GeneradorSlug.LongitudMaxima} caracteres.");
        }

        return slug;
    }

    private static string[] NormalizarImagenes(IEnumerable<string>? imagenesUrl)
    {
        var imagenes = NormalizarLista(imagenesUrl, ignorarMayusculas: false);

        if (imagenes.Length > MaximoImagenes)
        {
            throw new ExcepcionDominio(
                $"Un producto no puede tener más de {MaximoImagenes} imágenes.");
        }

        foreach (var imagen in imagenes)
        {
            if (imagen.Length > LongitudMaximaUrlImagen)
            {
                throw new ExcepcionDominio(
                    $"La ruta de una imagen no puede superar los {LongitudMaximaUrlImagen} caracteres.");
            }

            if (!EsRutaImagenValida(imagen))
            {
                throw new ExcepcionDominio(
                    $"La imagen '{imagen}' debe ser una URL http(s) o una ruta que empiece por '/'.");
            }
        }

        return imagenes;
    }

    private static string[] NormalizarTallas(IEnumerable<string>? tallas)
    {
        // Las tallas se guardan en mayúsculas (s → S) para que los filtros coincidan.
        var normalizadas = NormalizarLista(
            tallas?.Select(talla => talla?.Trim().ToUpperInvariant() ?? string.Empty),
            ignorarMayusculas: false);

        ValidarLista(normalizadas, MaximoTallas, LongitudMaximaTalla, "tallas", "talla");

        return normalizadas;
    }

    private static string[] NormalizarColores(IEnumerable<string>? colores)
    {
        var normalizados = NormalizarLista(colores, ignorarMayusculas: true);

        ValidarLista(normalizados, MaximoColores, LongitudMaximaColor, "colores", "color");

        return normalizados;
    }

    private static string[] NormalizarLista(
        IEnumerable<string>? valores,
        bool ignorarMayusculas)
    {
        if (valores is null)
        {
            return [];
        }

        return valores
            .Where(valor => !string.IsNullOrWhiteSpace(valor))
            .Select(valor => valor.Trim())
            .Distinct(ignorarMayusculas
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal)
            .ToArray();
    }

    private static void ValidarLista(
        string[] valores,
        int maximoElementos,
        int longitudMaxima,
        string nombrePlural,
        string nombreSingular)
    {
        if (valores.Length > maximoElementos)
        {
            throw new ExcepcionDominio(
                $"Un producto no puede tener más de {maximoElementos} {nombrePlural}.");
        }

        if (valores.Any(valor => valor.Length > longitudMaxima))
        {
            throw new ExcepcionDominio(
                $"Cada {nombreSingular} puede tener como máximo {longitudMaxima} caracteres.");
        }
    }

    private static bool EsRutaImagenValida(string ruta)
    {
        if (ruta.StartsWith('/') && !ruta.StartsWith("//", StringComparison.Ordinal))
        {
            return true;
        }

        return Uri.TryCreate(ruta, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
    }

    private static void ValidarCantidadPositiva(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ExcepcionDominio(
                "La cantidad debe ser mayor que cero.");
        }
    }

    private void MarcarComoActualizado()
    {
        FechaActualizacionUtc = DateTime.UtcNow;
    }
}
