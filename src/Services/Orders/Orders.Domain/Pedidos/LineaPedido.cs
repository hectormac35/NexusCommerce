using Orders.Domain.Excepciones;

namespace Orders.Domain.Pedidos;

public sealed class LineaPedido
{
    public const int MaximoTalla = 20;
    public const int MaximoColor = 40;

    private LineaPedido()
    {
    }

    internal LineaPedido(
        Guid productoId,
        string nombreProducto,
        decimal precioUnitario,
        int cantidad,
        string? talla = null,
        string? color = null)
    {
        if (productoId == Guid.Empty)
        {
            throw new ExcepcionDominio(
                "El identificador del producto es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(nombreProducto))
        {
            throw new ExcepcionDominio(
                "El nombre del producto es obligatorio.");
        }

        if (precioUnitario <= 0)
        {
            throw new ExcepcionDominio(
                "El precio unitario debe ser mayor que cero.");
        }

        if (cantidad <= 0)
        {
            throw new ExcepcionDominio(
                "La cantidad debe ser mayor que cero.");
        }

        Id = Guid.NewGuid();
        ProductoId = productoId;
        NombreProducto = nombreProducto.Trim();
        PrecioUnitario = precioUnitario;
        Cantidad = cantidad;
        Talla = Normalizar(talla, "talla", MaximoTalla);
        Color = Normalizar(color, "color", MaximoColor);
    }

    public Guid Id { get; private set; }

    public Guid PedidoId { get; private set; }

    public Guid ProductoId { get; private set; }

    public string NombreProducto { get; private set; } = string.Empty;

    public decimal PrecioUnitario { get; private set; }

    public int Cantidad { get; private set; }

    /// <summary>Talla elegida, si el producto tiene tallas.</summary>
    public string? Talla { get; private set; }

    /// <summary>Color elegido, si el producto tiene varios colores.</summary>
    public string? Color { get; private set; }

    public decimal Subtotal => PrecioUnitario * Cantidad;

    internal void IncrementarCantidad(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ExcepcionDominio(
                "La cantidad que se desea añadir debe ser mayor que cero.");
        }

        Cantidad += cantidad;
    }

    /// <summary>
    /// Talla y color vacíos se guardan como null y se comparan sin espacios,
    /// para que «M» y « M » sean la misma variante.
    /// </summary>
    internal static string? Normalizar(
        string? valor,
        string campo,
        int maximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        string limpio = valor.Trim();

        if (limpio.Length > maximo)
        {
            throw new ExcepcionDominio(
                $"El campo {campo} no puede superar los {maximo} caracteres.");
        }

        return limpio;
    }

    internal bool EsVariante(
        Guid productoId,
        string? talla,
        string? color)
    {
        return ProductoId == productoId
            && string.Equals(Talla, talla, StringComparison.Ordinal)
            && string.Equals(Color, color, StringComparison.Ordinal);
    }
}
