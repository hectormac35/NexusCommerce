using FluentValidation;
using Orders.Domain.Pedidos;

namespace Orders.Application.Pedidos.Commands.CreateOrder;

public sealed class CreateOrderCommandValidator
    : AbstractValidator<CreateOrderCommand>
{
    public const int MaximoLineas = 50;
    public const int MaximoUnidadesPorLinea = 100;

    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .NotEmpty();

        RuleFor(x => x.Lineas)
            .NotEmpty()
            .Must(lineas => lineas.Count <= MaximoLineas)
            .WithMessage($"Un pedido no puede tener más de {MaximoLineas} líneas.");

        RuleForEach(x => x.Lineas)
            .ChildRules(linea =>
            {
                linea.RuleFor(x => x.ProductoId)
                    .NotEmpty();

                linea.RuleFor(x => x.Cantidad)
                    .InclusiveBetween(1, MaximoUnidadesPorLinea);

                linea.RuleFor(x => x.Talla)
                    .MaximumLength(LineaPedido.MaximoTalla);

                linea.RuleFor(x => x.Color)
                    .MaximumLength(LineaPedido.MaximoColor);
            });

        RuleFor(x => x.DireccionEnvio!)
            .ChildRules(direccion =>
            {
                direccion.RuleFor(x => x.Nombre)
                    .NotEmpty()
                    .MaximumLength(DireccionEnvio.MaximoNombre);

                direccion.RuleFor(x => x.Apellidos)
                    .NotEmpty()
                    .MaximumLength(DireccionEnvio.MaximoApellidos);

                direccion.RuleFor(x => x.Direccion)
                    .NotEmpty()
                    .MaximumLength(DireccionEnvio.MaximoDireccion);

                direccion.RuleFor(x => x.CodigoPostal)
                    .NotEmpty()
                    .Matches(@"^\d{4,10}$")
                    .WithMessage("El código postal solo puede tener cifras.");

                direccion.RuleFor(x => x.Ciudad)
                    .NotEmpty()
                    .MaximumLength(DireccionEnvio.MaximoCiudad);

                direccion.RuleFor(x => x.Provincia)
                    .NotEmpty()
                    .MaximumLength(DireccionEnvio.MaximoProvincia);

                direccion.RuleFor(x => x.Telefono)
                    .NotEmpty()
                    .Matches(@"^\+?\d{6,15}$")
                    .WithMessage("El teléfono solo puede tener cifras (y un + inicial).");
            })
            .When(x => x.DireccionEnvio is not null);
    }
}
