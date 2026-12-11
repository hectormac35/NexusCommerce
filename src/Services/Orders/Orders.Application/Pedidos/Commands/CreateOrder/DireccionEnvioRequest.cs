namespace Orders.Application.Pedidos.Commands.CreateOrder;

public sealed record DireccionEnvioRequest(
    string Nombre,
    string Apellidos,
    string Direccion,
    string CodigoPostal,
    string Ciudad,
    string Provincia,
    string Telefono);
