namespace Catalog.Domain.Productos;

/// <summary>Para quién está pensado un producto: la tienda tiene secciones de hombre y de mujer.</summary>
public static class Generos
{
    public const string Hombre = "Hombre";
    public const string Mujer = "Mujer";
    public const string Unisex = "Unisex";

    public static readonly IReadOnlyList<string> Todos = [Hombre, Mujer, Unisex];

    /// <summary>Devuelve el valor con su forma oficial ("mujer" → "Mujer") o null si no es válido.</summary>
    public static string? Normalizar(string? genero)
    {
        if (string.IsNullOrWhiteSpace(genero))
        {
            return null;
        }

        return Todos.FirstOrDefault(valor =>
            string.Equals(valor, genero.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
