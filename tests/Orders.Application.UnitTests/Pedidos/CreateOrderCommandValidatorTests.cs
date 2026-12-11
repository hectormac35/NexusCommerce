using Orders.Application.Pedidos.Commands.CreateOrder;

namespace Orders.Application.UnitTests.Pedidos;

public sealed class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validador = new();

    [Fact]
    public void Valida_PedidoCorrecto()
    {
        var comando = new CreateOrderCommand(Guid.NewGuid(), [new(Guid.NewGuid(), 2)]);

        Assert.True(_validador.Validate(comando).IsValid);
    }

    [Fact]
    public void Rechaza_PedidoSinLineas()
    {
        var comando = new CreateOrderCommand(Guid.NewGuid(), []);

        Assert.False(_validador.Validate(comando).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(CreateOrderCommandValidator.MaximoUnidadesPorLinea + 1)]
    public void Rechaza_CantidadesFueraDeRango(int cantidad)
    {
        var comando = new CreateOrderCommand(Guid.NewGuid(), [new(Guid.NewGuid(), cantidad)]);

        Assert.False(_validador.Validate(comando).IsValid);
    }

    [Fact]
    public void Rechaza_DemasiadasLineas()
    {
        var lineas = Enumerable
            .Range(0, CreateOrderCommandValidator.MaximoLineas + 1)
            .Select(_ => new CreateOrderItemRequest(Guid.NewGuid(), 1))
            .ToList();

        Assert.False(_validador.Validate(new CreateOrderCommand(Guid.NewGuid(), lineas)).IsValid);
    }

    [Fact]
    public void Valida_PedidoConTallaColorYDireccion()
    {
        var comando = new CreateOrderCommand(
            Guid.NewGuid(),
            [new(Guid.NewGuid(), 1, "M", "Rojo")],
            DireccionValida());

        Assert.True(_validador.Validate(comando).IsValid);
    }

    [Fact]
    public void Rechaza_TallaDemasiadoLarga()
    {
        var comando = new CreateOrderCommand(
            Guid.NewGuid(),
            [new(Guid.NewGuid(), 1, new string('X', 21))]);

        Assert.False(_validador.Validate(comando).IsValid);
    }

    [Theory]
    [InlineData("50A01", "600000000")]
    [InlineData("50001", "600-abc")]
    [InlineData("", "600000000")]
    public void Rechaza_DireccionConFormatoIncorrecto(string codigoPostal, string telefono)
    {
        var comando = new CreateOrderCommand(
            Guid.NewGuid(),
            [new(Guid.NewGuid(), 1)],
            DireccionValida() with { CodigoPostal = codigoPostal, Telefono = telefono });

        Assert.False(_validador.Validate(comando).IsValid);
    }

    [Fact]
    public void Rechaza_DireccionSinNombre()
    {
        var comando = new CreateOrderCommand(
            Guid.NewGuid(),
            [new(Guid.NewGuid(), 1)],
            DireccionValida() with { Nombre = " " });

        Assert.False(_validador.Validate(comando).IsValid);
    }

    private static DireccionEnvioRequest DireccionValida()
    {
        return new DireccionEnvioRequest(
            "Héctor",
            "Macarrilla",
            "Calle Mayor 1",
            "50001",
            "Zaragoza",
            "Zaragoza",
            "+34600000000");
    }
}
