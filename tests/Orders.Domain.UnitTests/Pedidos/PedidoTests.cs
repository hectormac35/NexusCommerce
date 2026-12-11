using Orders.Domain.Excepciones;
using Orders.Domain.Pedidos;

namespace Orders.Domain.UnitTests.Pedidos;

public sealed class PedidoTests
{
    [Fact]
    public void Crear_ConClienteValido_CreaPedidoPendiente()
    {
        Guid clienteId = Guid.NewGuid();

        Pedido pedido = Pedido.Crear(clienteId);

        Assert.NotEqual(Guid.Empty, pedido.Id);
        Assert.Equal(clienteId, pedido.ClienteId);
        Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
        Assert.Empty(pedido.Lineas);
        Assert.Equal(0m, pedido.Total);
    }

    [Fact]
    public void Crear_ConClienteVacio_LanzaExcepcion()
    {
        Action accion = () => Pedido.Crear(Guid.Empty);

        Assert.Throws<ExcepcionDominio>(accion);
    }

    [Fact]
    public void AgregarLinea_ConDatosValidos_CalculaElTotal()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());

        pedido.AgregarLinea(
            Guid.NewGuid(),
            "Teclado mecánico",
            79.99m,
            2);

        Assert.Single(pedido.Lineas);
        Assert.Equal(159.98m, pedido.Total);
    }

    [Fact]
    public void AgregarMismoProducto_IncrementaLaCantidad()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());
        Guid productoId = Guid.NewGuid();

        pedido.AgregarLinea(
            productoId,
            "Ratón inalámbrico",
            39.50m,
            1);

        pedido.AgregarLinea(
            productoId,
            "Ratón inalámbrico",
            39.50m,
            2);

        LineaPedido linea = Assert.Single(pedido.Lineas);

        Assert.Equal(3, linea.Cantidad);
        Assert.Equal(118.50m, pedido.Total);
    }

    [Fact]
    public void Confirmar_SinProductos_LanzaExcepcion()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());

        Action accion = pedido.Confirmar;

        Assert.Throws<ExcepcionDominio>(accion);
        Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
    }

    [Fact]
    public void Confirmar_ConProductos_CambiaElEstado()
    {
        Pedido pedido = CrearPedidoConProducto();

        pedido.Confirmar();

        Assert.Equal(EstadoPedido.Confirmado, pedido.Estado);
    }

    [Fact]
    public void FlujoCompleto_CambiaLosEstadosEnOrden()
    {
        Pedido pedido = CrearPedidoConProducto();

        pedido.Confirmar();
        pedido.IniciarPreparacion();
        pedido.MarcarComoEnviado();
        pedido.MarcarComoEntregado();

        Assert.Equal(EstadoPedido.Entregado, pedido.Estado);
    }

    [Fact]
    public void MarcarComoEnviado_DesdePendiente_LanzaExcepcion()
    {
        Pedido pedido = CrearPedidoConProducto();

        Action accion = pedido.MarcarComoEnviado;

        Assert.Throws<ExcepcionDominio>(accion);
        Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
    }

    [Fact]
    public void Cancelar_PedidoConfirmado_CambiaElEstado()
    {
        Pedido pedido = CrearPedidoConProducto();
        pedido.Confirmar();

        pedido.Cancelar();

        Assert.Equal(EstadoPedido.Cancelado, pedido.Estado);
        Assert.NotNull(pedido.FechaCancelacionUtc);
    }

    [Fact]
    public void Cancelar_PedidoEnviado_LanzaExcepcion()
    {
        Pedido pedido = CrearPedidoConProducto();
        pedido.Confirmar();
        pedido.IniciarPreparacion();
        pedido.MarcarComoEnviado();

        Action accion = pedido.Cancelar;

        Assert.Throws<ExcepcionDominio>(accion);
        Assert.Equal(EstadoPedido.Enviado, pedido.Estado);
    }

    [Fact]
    public void AgregarLinea_DespuesDeConfirmar_LanzaExcepcion()
    {
        Pedido pedido = CrearPedidoConProducto();
        pedido.Confirmar();

        Action accion = () => pedido.AgregarLinea(
            Guid.NewGuid(),
            "Monitor",
            250m,
            1);

        Assert.Throws<ExcepcionDominio>(accion);
    }

    [Fact]
    public void AgregarMismoProducto_EnOtraTalla_CreaOtraLinea()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());
        Guid productoId = Guid.NewGuid();

        pedido.AgregarLinea(productoId, "Chaqueta Aneto", 189m, 1, "M", "Rojo");
        pedido.AgregarLinea(productoId, "Chaqueta Aneto", 189m, 1, "L", "Rojo");
        pedido.AgregarLinea(productoId, "Chaqueta Aneto", 189m, 2, " M ", "Rojo");

        Assert.Equal(2, pedido.Lineas.Count);
        LineaPedido tallaM = Assert.Single(pedido.Lineas, linea => linea.Talla == "M");
        Assert.Equal(3, tallaM.Cantidad);
        Assert.Equal("Rojo", tallaM.Color);
        Assert.Equal(756m, pedido.Total);
    }

    [Fact]
    public void AgregarLinea_ConTallaYColorVacios_LosGuardaComoNull()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());

        pedido.AgregarLinea(Guid.NewGuid(), "Bastones", 129m, 1, " ", "");

        LineaPedido linea = Assert.Single(pedido.Lineas);
        Assert.Null(linea.Talla);
        Assert.Null(linea.Color);
    }

    [Fact]
    public void EliminarLinea_SoloQuitaLaVarianteIndicada()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());
        Guid productoId = Guid.NewGuid();
        pedido.AgregarLinea(productoId, "Chaqueta Aneto", 189m, 1, "M");
        pedido.AgregarLinea(productoId, "Chaqueta Aneto", 189m, 1, "L");

        pedido.EliminarLinea(productoId, "M");

        LineaPedido restante = Assert.Single(pedido.Lineas);
        Assert.Equal("L", restante.Talla);
    }

    [Fact]
    public void EstablecerDireccionEnvio_GuardaLosDatosLimpios()
    {
        Pedido pedido = CrearPedidoConProducto();

        pedido.EstablecerDireccionEnvio(CrearDireccion(nombre: "  Héctor "));

        Assert.NotNull(pedido.DireccionEnvio);
        Assert.Equal("Héctor", pedido.DireccionEnvio.Nombre);
        Assert.Equal("50001", pedido.DireccionEnvio.CodigoPostal);
    }

    [Fact]
    public void EstablecerDireccionEnvio_DespuesDeConfirmar_LanzaExcepcion()
    {
        Pedido pedido = CrearPedidoConProducto();
        pedido.Confirmar();

        Action accion = () => pedido.EstablecerDireccionEnvio(CrearDireccion());

        Assert.Throws<ExcepcionDominio>(accion);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CrearDireccion_SinNombre_LanzaExcepcion(string nombre)
    {
        Action accion = () => CrearDireccion(nombre: nombre);

        Assert.Throws<ExcepcionDominio>(accion);
    }

    [Fact]
    public void CrearDireccion_DemasiadoLarga_LanzaExcepcion()
    {
        Action accion = () => CrearDireccion(direccion: new string('a', DireccionEnvio.MaximoDireccion + 1));

        Assert.Throws<ExcepcionDominio>(accion);
    }

    private static DireccionEnvio CrearDireccion(
        string nombre = "Héctor",
        string direccion = "Calle Mayor 1")
    {
        return DireccionEnvio.Crear(
            nombre,
            "Macarrilla",
            direccion,
            "50001",
            "Zaragoza",
            "Zaragoza",
            "600000000");
    }

    private static Pedido CrearPedidoConProducto()
    {
        Pedido pedido = Pedido.Crear(Guid.NewGuid());

        pedido.AgregarLinea(
            Guid.NewGuid(),
            "Teclado mecánico",
            79.99m,
            1);

        return pedido;
    }
}
