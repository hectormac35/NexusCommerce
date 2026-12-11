using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders.Domain.Pedidos;

namespace Orders.Infrastructure.Persistence.Configurations;

internal sealed class PedidoConfiguration
    : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("pedidos");

        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(pedido => pedido.ClienteId)
            .HasColumnName("cliente_id")
            .IsRequired();

        builder.Property(pedido => pedido.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(pedido => pedido.FechaCreacionUtc)
            .HasColumnName("fecha_creacion_utc")
            .IsRequired();

        builder.Property(pedido => pedido.FechaActualizacionUtc)
            .HasColumnName("fecha_actualizacion_utc");

        builder.Property(pedido => pedido.FechaCancelacionUtc)
            .HasColumnName("fecha_cancelacion_utc");

        builder.Ignore(pedido => pedido.Total);

        // La dirección va en su propia tabla 1:1: los pedidos antiguos simplemente no tienen fila.
        builder.OwnsOne(pedido => pedido.DireccionEnvio, direccion =>
        {
            direccion.ToTable("direcciones_envio");

            direccion.WithOwner()
                .HasForeignKey("PedidoId");

            direccion.Property<Guid>("PedidoId")
                .HasColumnName("pedido_id");

            direccion.HasKey("PedidoId");

            direccion.Property(d => d.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(DireccionEnvio.MaximoNombre)
                .IsRequired();

            direccion.Property(d => d.Apellidos)
                .HasColumnName("apellidos")
                .HasMaxLength(DireccionEnvio.MaximoApellidos)
                .IsRequired();

            direccion.Property(d => d.Direccion)
                .HasColumnName("direccion")
                .HasMaxLength(DireccionEnvio.MaximoDireccion)
                .IsRequired();

            direccion.Property(d => d.CodigoPostal)
                .HasColumnName("codigo_postal")
                .HasMaxLength(DireccionEnvio.MaximoCodigoPostal)
                .IsRequired();

            direccion.Property(d => d.Ciudad)
                .HasColumnName("ciudad")
                .HasMaxLength(DireccionEnvio.MaximoCiudad)
                .IsRequired();

            direccion.Property(d => d.Provincia)
                .HasColumnName("provincia")
                .HasMaxLength(DireccionEnvio.MaximoProvincia)
                .IsRequired();

            direccion.Property(d => d.Telefono)
                .HasColumnName("telefono")
                .HasMaxLength(DireccionEnvio.MaximoTelefono)
                .IsRequired();
        });

        builder.HasMany(pedido => pedido.Lineas)
            .WithOne()
            .HasForeignKey(linea => linea.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(pedido => pedido.Lineas)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(pedido => pedido.ClienteId);

        builder.HasIndex(pedido => pedido.Estado);

        builder.HasIndex(pedido => pedido.FechaCreacionUtc);
    }
}
