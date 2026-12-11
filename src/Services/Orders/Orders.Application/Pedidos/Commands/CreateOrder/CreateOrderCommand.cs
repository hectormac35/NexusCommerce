using Orders.Application.Abstractions.Messaging;

namespace Orders.Application.Pedidos.Commands.CreateOrder;

/// <param name="ClienteId">Sale del token JWT del usuario, no del cuerpo de la petición.</param>
/// <param name="DireccionEnvio">Opcional para no romper a los clientes que aún no la envían.</param>
public sealed record CreateOrderCommand(
    Guid ClienteId,
    IReadOnlyCollection<CreateOrderItemRequest> Lineas,
    DireccionEnvioRequest? DireccionEnvio = null)
    : ICommand<CreateOrderResponse>;
