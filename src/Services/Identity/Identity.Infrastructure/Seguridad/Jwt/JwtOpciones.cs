namespace Identity.Infrastructure.Seguridad.Jwt;

internal sealed class JwtOpciones
{
    public const string Seccion = "Jwt";

    public string Emisor { get; init; } = string.Empty;

    public string Audiencia { get; init; } = string.Empty;

    public string Clave { get; init; } = string.Empty;

    // Valores por defecto para que un entorno sin configurar (p. ej. producción) no emita
    // tokens que caducan en el mismo segundo en que se crean.
    public int DuracionAccessTokenMinutos { get; init; } = 15;

    public int DuracionRefreshTokenDias { get; init; } = 7;
}
