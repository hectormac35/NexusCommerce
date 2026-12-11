using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Catalog.Domain.Excepciones;

namespace Catalog.Domain.Productos;

/// <summary>
/// Convierte un texto en un identificador apto para URL
/// ("Chaqueta Aneto GORE-TEX" → "chaqueta-aneto-gore-tex").
/// </summary>
public static partial class GeneradorSlug
{
    public const int LongitudMaxima = 160;

    public static string Generar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ExcepcionDominio(
                "No se puede generar un slug a partir de un texto vacío.");
        }

        // Separa las tildes de sus letras (á → a + ´) para poder quitarlas.
        var descompuesto = texto
            .Trim()
            .ToLowerInvariant()
            .Normalize(NormalizationForm.FormD);

        var constructor = new StringBuilder(descompuesto.Length);

        foreach (var caracter in descompuesto)
        {
            var categoria = CharUnicodeInfo.GetUnicodeCategory(caracter);

            if (categoria == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            constructor.Append(
                caracter is >= 'a' and <= 'z' or >= '0' and <= '9'
                    ? caracter
                    : '-');
        }

        var slug = GuionesRepetidos()
            .Replace(constructor.ToString(), "-")
            .Trim('-');

        if (slug.Length > LongitudMaxima)
        {
            slug = slug[..LongitudMaxima].TrimEnd('-');
        }

        if (slug.Length == 0)
        {
            throw new ExcepcionDominio(
                "El texto no contiene letras ni números con los que generar un slug.");
        }

        return slug;
    }

    public static bool EsValido(string? slug)
    {
        return !string.IsNullOrEmpty(slug)
            && slug.Length <= LongitudMaxima
            && FormatoSlug().IsMatch(slug);
    }

    [GeneratedRegex("-{2,}")]
    private static partial Regex GuionesRepetidos();

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex FormatoSlug();
}
