using Microsoft.EntityFrameworkCore;
using Orders.Infrastructure.Persistence;

namespace Orders.Infrastructure.UnitTests.Persistence;

/// <summary>
/// El servicio aplica las migraciones al arrancar. Si alguien cambia el modelo y olvida
/// la migración, EF lanza una excepción en producción: este test lo detecta antes, en CI.
/// No necesita base de datos: solo compara el modelo con la última instantánea.
/// </summary>
public sealed class MigracionesTests
{
    [Fact]
    public void ElModeloNoTieneCambiosSinMigracion()
    {
        DbContextOptions<OrdersDbContext> opciones = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql("Host=localhost;Database=sin_conexion")
            .Options;

        using var contexto = new OrdersDbContext(opciones);

        Assert.False(
            contexto.Database.HasPendingModelChanges(),
            "Hay cambios en el modelo de pedidos sin migración. Ejecuta: dotnet ef migrations add <Nombre>");
    }

    [Fact]
    public void LaUltimaMigracionEsLaDeDireccionYVariantes()
    {
        DbContextOptions<OrdersDbContext> opciones = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql("Host=localhost;Database=sin_conexion")
            .Options;

        using var contexto = new OrdersDbContext(opciones);

        Assert.EndsWith(
            "_DireccionEnvioYVariantes",
            contexto.Database.GetMigrations().Last());
    }
}
