using Orders.Domain.Excepciones;

namespace Orders.Domain.Pedidos;

/// <summary>
/// Dónde y a quién se entrega el pedido. Es un valor: no tiene identidad propia
/// y no cambia una vez creado (si cambia, se sustituye entera).
/// </summary>
public sealed class DireccionEnvio
{
    public const int MaximoNombre = 100;
    public const int MaximoApellidos = 150;
    public const int MaximoDireccion = 200;
    public const int MaximoCodigoPostal = 10;
    public const int MaximoCiudad = 100;
    public const int MaximoProvincia = 100;
    public const int MaximoTelefono = 20;

    private DireccionEnvio()
    {
    }

    private DireccionEnvio(
        string nombre,
        string apellidos,
        string direccion,
        string codigoPostal,
        string ciudad,
        string provincia,
        string telefono)
    {
        Nombre = nombre;
        Apellidos = apellidos;
        Direccion = direccion;
        CodigoPostal = codigoPostal;
        Ciudad = ciudad;
        Provincia = provincia;
        Telefono = telefono;
    }

    public string Nombre { get; private set; } = string.Empty;

    public string Apellidos { get; private set; } = string.Empty;

    public string Direccion { get; private set; } = string.Empty;

    public string CodigoPostal { get; private set; } = string.Empty;

    public string Ciudad { get; private set; } = string.Empty;

    public string Provincia { get; private set; } = string.Empty;

    public string Telefono { get; private set; } = string.Empty;

    public static DireccionEnvio Crear(
        string nombre,
        string apellidos,
        string direccion,
        string codigoPostal,
        string ciudad,
        string provincia,
        string telefono)
    {
        return new DireccionEnvio(
            Obligatorio(nombre, "nombre", MaximoNombre),
            Obligatorio(apellidos, "apellidos", MaximoApellidos),
            Obligatorio(direccion, "dirección", MaximoDireccion),
            Obligatorio(codigoPostal, "código postal", MaximoCodigoPostal),
            Obligatorio(ciudad, "ciudad", MaximoCiudad),
            Obligatorio(provincia, "provincia", MaximoProvincia),
            Obligatorio(telefono, "teléfono", MaximoTelefono));
    }

    private static string Obligatorio(
        string? valor,
        string campo,
        int maximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ExcepcionDominio(
                $"El campo {campo} de la dirección de envío es obligatorio.");
        }

        string limpio = valor.Trim();

        if (limpio.Length > maximo)
        {
            throw new ExcepcionDominio(
                $"El campo {campo} de la dirección de envío no puede superar los {maximo} caracteres.");
        }

        return limpio;
    }
}
