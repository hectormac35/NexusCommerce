using FluentValidation;

namespace Catalog.Application.Productos.Consultas.BuscarProductos;

public sealed class BuscarProductosConsultaValidador
    : AbstractValidator<BuscarProductosConsulta>
{
    public BuscarProductosConsultaValidador()
    {
        RuleFor(consulta => consulta.Texto)
            .MaximumLength(BuscarProductosConsulta.LongitudMaximaTexto)
            .WithMessage($"El texto de búsqueda no puede superar los {BuscarProductosConsulta.LongitudMaximaTexto} caracteres.");

        RuleFor(consulta => consulta.Genero)
            .Must(genero => Catalog.Domain.Productos.Generos.Normalizar(genero) is not null)
            .When(consulta => !string.IsNullOrWhiteSpace(consulta.Genero))
            .WithMessage("El género debe ser 'Hombre', 'Mujer' o 'Unisex'.");

        RuleFor(consulta => consulta.Pagina)
            .GreaterThanOrEqualTo(1)
            .WithMessage("La página debe ser 1 o mayor.");

        RuleFor(consulta => consulta.TamanoPagina)
            .InclusiveBetween(1, BuscarProductosConsulta.TamanoPaginaMaximo)
            .WithMessage($"El tamaño de página debe estar entre 1 y {BuscarProductosConsulta.TamanoPaginaMaximo}.");

        RuleFor(consulta => consulta.PrecioMinimo)
            .GreaterThanOrEqualTo(0)
            .When(consulta => consulta.PrecioMinimo.HasValue)
            .WithMessage("El precio mínimo no puede ser negativo.");

        RuleFor(consulta => consulta.PrecioMaximo)
            .GreaterThanOrEqualTo(consulta => consulta.PrecioMinimo!.Value)
            .When(consulta =>
                consulta.PrecioMinimo.HasValue &&
                consulta.PrecioMaximo.HasValue)
            .WithMessage("El precio máximo no puede ser menor que el mínimo.");

        RuleFor(consulta => consulta.Orden)
            .Must(orden => BuscarProductosConsulta.OrdenesAdmitidos.ContainsKey(orden!))
            .When(consulta => !string.IsNullOrWhiteSpace(consulta.Orden))
            .WithMessage("El orden debe ser 'nombre', 'precio-asc', 'precio-desc' o 'novedades'.");
    }
}
