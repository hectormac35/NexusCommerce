using Catalog.Domain.Productos;
using FluentValidation;

namespace Catalog.Application.Productos.Comandos;

/// <summary>
/// Reglas comunes a crear y actualizar productos para los datos que usa la tienda:
/// slug, imágenes, tallas y colores. Todos son opcionales.
/// </summary>
internal static class ReglasDatosTienda
{
    public static void AgregarReglas<T>(
        AbstractValidator<T> validador,
        Func<T, string?> slug,
        Func<T, IReadOnlyList<string>?> imagenesUrl,
        Func<T, IReadOnlyList<string>?> tallas,
        Func<T, IReadOnlyList<string>?> colores,
        Func<T, string?> genero)
    {
        validador.RuleFor(comando => genero(comando))
            .Must(valor => Generos.Normalizar(valor) is not null)
            .When(comando => genero(comando) is not null)
            .OverridePropertyName("Genero")
            .WithMessage($"El género debe ser {string.Join(", ", Generos.Todos)}.");

        validador.RuleFor(comando => slug(comando))
            .Must(GeneradorSlug.EsValido)
            .When(comando => slug(comando) is not null)
            .OverridePropertyName("Slug")
            .WithMessage(
                "El slug solo puede contener minúsculas sin tildes, números y guiones, " +
                $"y no puede superar los {GeneradorSlug.LongitudMaxima} caracteres.");

        validador.RuleFor(comando => imagenesUrl(comando))
            .Must(imagenes => imagenes!.Count <= 10)
            .When(comando => imagenesUrl(comando) is not null)
            .OverridePropertyName("ImagenesUrl")
            .WithMessage("Un producto no puede tener más de 10 imágenes.");

        validador.RuleForEach(comando => imagenesUrl(comando) ?? Array.Empty<string>())
            .Must(EsRutaImagenValida)
            .WithMessage("Cada imagen debe ser una URL http(s) o una ruta que empiece por '/'.")
            .MaximumLength(500)
            .WithMessage("La ruta de cada imagen puede tener como máximo 500 caracteres.")
            .OverridePropertyName("ImagenesUrl");

        validador.RuleFor(comando => tallas(comando))
            .Must(lista => lista!.Count <= 20)
            .When(comando => tallas(comando) is not null)
            .OverridePropertyName("Tallas")
            .WithMessage("Un producto no puede tener más de 20 tallas.");

        validador.RuleForEach(comando => tallas(comando) ?? Array.Empty<string>())
            .NotEmpty()
            .WithMessage("Las tallas no pueden estar vacías.")
            .MaximumLength(20)
            .WithMessage("Cada talla puede tener como máximo 20 caracteres.")
            .OverridePropertyName("Tallas");

        validador.RuleFor(comando => colores(comando))
            .Must(lista => lista!.Count <= 20)
            .When(comando => colores(comando) is not null)
            .OverridePropertyName("Colores")
            .WithMessage("Un producto no puede tener más de 20 colores.");

        validador.RuleForEach(comando => colores(comando) ?? Array.Empty<string>())
            .NotEmpty()
            .WithMessage("Los colores no pueden estar vacíos.")
            .MaximumLength(40)
            .WithMessage("Cada color puede tener como máximo 40 caracteres.")
            .OverridePropertyName("Colores");
    }

    private static bool EsRutaImagenValida(string? ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            return false;
        }

        ruta = ruta.Trim();

        if (ruta.StartsWith('/') && !ruta.StartsWith("//", StringComparison.Ordinal))
        {
            return true;
        }

        return Uri.TryCreate(ruta, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
    }
}
