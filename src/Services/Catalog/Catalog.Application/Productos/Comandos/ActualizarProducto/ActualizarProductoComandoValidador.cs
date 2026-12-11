using FluentValidation;

namespace Catalog.Application.Productos.Comandos.ActualizarProducto;

public sealed class ActualizarProductoComandoValidador
    : AbstractValidator<ActualizarProductoComando>
{
    public ActualizarProductoComandoValidador()
    {
        RuleFor(comando => comando.Id)
            .NotEmpty()
            .WithMessage("El identificador del producto es obligatorio.");

        RuleFor(comando => comando.Nombre)
            .NotEmpty()
            .WithMessage("El nombre del producto es obligatorio.")
            .MaximumLength(150)
            .WithMessage("El nombre no puede superar los 150 caracteres.");

        RuleFor(comando => comando.Descripcion)
            .NotEmpty()
            .WithMessage("La descripción del producto es obligatoria.")
            .MaximumLength(1_000)
            .WithMessage("La descripción no puede superar los 1000 caracteres.");

        RuleFor(comando => comando.Precio)
            .GreaterThan(0)
            .WithMessage("El precio debe ser mayor que cero.");

        RuleFor(comando => comando.Categoria)
            .NotEmpty()
            .WithMessage("La categoría del producto es obligatoria.")
            .MaximumLength(100)
            .WithMessage("La categoría no puede superar los 100 caracteres.");

        ReglasDatosTienda.AgregarReglas(
            this,
            comando => comando.Slug,
            comando => comando.ImagenesUrl,
            comando => comando.Tallas,
            comando => comando.Colores,
            comando => comando.Genero);
    }
}
