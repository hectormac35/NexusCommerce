using Catalog.Domain.Productos;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistencia.Inicializacion;

public static class InicializadorCatalogo
{
    private static readonly string[] TallasRopaHombre = ["S", "M", "L", "XL", "XXL"];
    private static readonly string[] TallasRopaMujer = ["XS", "S", "M", "L", "XL"];
    private static readonly string[] TallasCalzadoHombre = ["40", "41", "42", "43", "44", "45", "46"];
    private static readonly string[] TallasCalzadoMujer = ["36", "37", "38", "39", "40", "41", "42"];
    private static readonly string[] TallaUnica = ["ÚNICA"];

    public static async Task InicializarAsync(
        CatalogoDbContext contexto,
        CancellationToken cancellationToken = default)
    {
        await contexto.Database.MigrateAsync(cancellationToken);

        await AsignarSlugsPendientesAsync(contexto, cancellationToken);

        await AgregarProductosDeEjemploAsync(contexto, cancellationToken);
    }

    /// <summary>
    /// Los productos creados antes de añadir el slug llegan con él vacío:
    /// se genera a partir del nombre, sin repetir ninguno existente.
    /// </summary>
    private static async Task AsignarSlugsPendientesAsync(
        CatalogoDbContext contexto,
        CancellationToken cancellationToken)
    {
        var sinSlug = await contexto.Productos
            .Where(producto => producto.Slug == string.Empty)
            .ToListAsync(cancellationToken);

        if (sinSlug.Count == 0)
        {
            return;
        }

        var usados = (await contexto.Productos
                .Where(producto => producto.Slug != string.Empty)
                .Select(producto => producto.Slug)
                .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.Ordinal);

        foreach (var producto in sinSlug)
        {
            var baseSlug = GeneradorSlug.Generar(producto.Nombre);
            var slug = baseSlug;

            for (var sufijo = 2; usados.Contains(slug); sufijo++)
            {
                slug = $"{baseSlug}-{sufijo}";
            }

            producto.AsignarSlugSiFalta(slug);
            usados.Add(slug);
        }

        await contexto.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Añade los productos de ejemplo que falten (por Id), así también llegan
    /// a bases de datos que ya tenían el catálogo anterior. Los de la versión
    /// anterior, que no tenían género, se convierten en su versión de hombre.
    /// </summary>
    private static async Task AgregarProductosDeEjemploAsync(
        CatalogoDbContext contexto,
        CancellationToken cancellationToken)
    {
        var productos = CrearProductosDeEjemplo();
        var ids = productos.Select(producto => producto.Id).ToArray();

        var existentes = await contexto.Productos
            .Where(producto => ids.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id, cancellationToken);

        foreach (var semilla in productos)
        {
            if (!existentes.TryGetValue(semilla.Id, out var existente))
            {
                await contexto.Productos.AddAsync(semilla, cancellationToken);
                continue;
            }

            if (existente.Genero != semilla.Genero)
            {
                existente.ActualizarInformacion(
                    semilla.Nombre,
                    semilla.Descripcion,
                    existente.Precio,
                    existente.Categoria);
                existente.CambiarSlug(semilla.Slug);
                existente.CambiarImagenes(semilla.ImagenesUrl);
                existente.CambiarTallas(semilla.Tallas);
                existente.CambiarGenero(semilla.Genero);
            }
        }

        await contexto.SaveChangesAsync(cancellationToken);
    }

    // Las imágenes son rutas de la web de la tienda (carpeta public/imagenes/productos):
    // <slug>-1.jpg es la foto principal y <slug>-2.jpg la foto en uso.
    // La ropa y el calzado tienen versión de hombre (Id n) y de mujer (Id 100 + n).
    private static Producto[] CrearProductosDeEjemplo() =>
    [
        // Chaquetas
        .. RopaPorGenero(1, "Chaqueta Aneto GORE-TEX Pro",
            "Chaqueta impermeable de tres capas para alpinismo invernal. Capucha compatible con casco, cremalleras de ventilación bajo los brazos y refuerzos en hombros para la mochila.",
            389.00m, 18, "Chaquetas", ["Grafito", "Naranja señal"]),
        .. RopaPorGenero(2, "Chaqueta Cierzo Softshell",
            "Softshell cortavientos y transpirable para días fríos y secos. Tejido elástico en cuatro direcciones y tratamiento repelente al agua.",
            169.00m, 25, "Chaquetas", ["Negro", "Azul glaciar"]),
        .. RopaPorGenero(3, "Plumífero Monte Perdido 800",
            "Plumón de 800 cuin con certificado RDS, muy compresible. Pensado para reuniones, vivacs y paradas en alta montaña.",
            299.00m, 14, "Chaquetas", ["Grafito", "Hielo"]),
        .. RopaPorGenero(4, "Chaqueta Posets Híbrida",
            "Aislamiento sintético en el torso y laterales elásticos. Abriga en marcha sin acumular sudor: ideal para esquí de travesía.",
            219.00m, 20, "Chaquetas", ["Verde musgo", "Negro"]),
        .. RopaPorGenero(5, "Chaleco Collarada Térmico",
            "Chaleco ligero con relleno sintético que conserva el calor aunque se moje. Se guarda en su propio bolsillo.",
            119.00m, 30, "Chaquetas", ["Negro", "Naranja señal"]),

        // Pantalones
        .. RopaPorGenero(6, "Pantalón Balaitús Alpine",
            "Pantalón de alpinismo con paneles de softshell, refuerzos anticortes en los tobillos y tirantes desmontables.",
            249.00m, 16, "Pantalones", ["Grafito", "Negro"]),
        .. RopaPorGenero(7, "Pantalón Ordesa Trekking",
            "Pantalón técnico de trekking, ligero y elástico, con bolsillos de cremallera y bajos ajustables.",
            99.00m, 35, "Pantalones", ["Verde musgo", "Grafito"]),
        .. RopaPorGenero(8, "Malla Añisclo Trail",
            "Malla de trail running con bolsillos a la cintura para geles y móvil. Tejido de secado rápido.",
            69.00m, 40, "Pantalones", ["Negro"]),

        // Calzado
        .. CalzadoPorGenero(9, "Bota Vignemale GTX",
            "Bota de montaña de caña alta con membrana impermeable y suela Vibram. Admite crampones semiautomáticos.",
            279.00m, 22, ["Grafito", "Naranja señal"]),
        .. CalzadoPorGenero(10, "Zapatilla Moncayo Trail",
            "Zapatilla de trail para terreno técnico, con placa protectora y suela de tacos de 5 mm para barro y piedra.",
            149.00m, 30, ["Negro", "Azul glaciar"]),
        .. CalzadoPorGenero(11, "Bota Midi Ligera",
            "Bota de trekking ligera y transpirable para rutas de varios días por senderos bien marcados.",
            179.00m, 24, ["Verde musgo", "Grafito"]),

        // Mochilas (unisex)
        Crear(12, "Mochila Aneto 45 L",
            "Mochila de alpinismo con portapiolets, anillas para crampones y espalda ajustable. Tapa desmontable.",
            199.00m, 15, "Mochilas", ["M", "L"], ["Grafito", "Naranja señal"]),
        Crear(13, "Mochila Cierzo 28 L",
            "Mochila de día con espalda ventilada, funda impermeable integrada y compartimento para bolsa de hidratación.",
            119.00m, 28, "Mochilas", TallaUnica, ["Negro", "Azul glaciar"]),
        Crear(14, "Chaleco de hidratación Trail 12",
            "Chaleco de carrera de 12 litros con dos bidones flexibles de 500 ml y bolsillos frontales.",
            129.00m, 20, "Mochilas", ["S", "M", "L"], ["Negro"]),

        // Acampada (unisex)
        Crear(15, "Tienda Peña Oroel 2P",
            "Tienda de dos plazas de cuatro estaciones, autoportante y con dos ábsides. Aguanta viento fuerte.",
            449.00m, 8, "Acampada", TallaUnica, ["Naranja señal"]),
        Crear(16, "Saco Ibón -10 °C",
            "Saco de plumón con temperatura de confort de -4 °C y límite de -10 °C. Capucha anatómica y collarín térmico.",
            329.00m, 12, "Acampada", ["M", "L"], ["Grafito"]),
        Crear(17, "Esterilla Collado Air",
            "Esterilla hinchable con aislamiento térmico (R-Value 4,5) para acampar en nieve. Incluye bolsa hinchadora.",
            139.00m, 18, "Acampada", TallaUnica, ["Azul glaciar"]),

        // Accesorios (unisex)
        Crear(18, "Bastones Carbono Posets",
            "Bastones plegables de carbono, 280 g por unidad, con empuñadura de corcho y rosetas de nieve.",
            129.00m, 26, "Accesorios", ["115 CM", "125 CM", "135 CM"], ["Negro"]),
        Crear(19, "Frontal Lumbre 600",
            "Linterna frontal de 600 lúmenes recargable por USB-C, con luz roja y bloqueo de encendido.",
            59.00m, 45, "Accesorios", TallaUnica, ["Negro", "Naranja señal"]),
        Crear(20, "Guantes Tozal Alpine",
            "Guantes impermeables con forro extraíble y palma de cuero de cabra para manejar piolet y cuerda.",
            89.00m, 32, "Accesorios", ["S", "M", "L", "XL"], ["Negro"])
    ];

    private static Producto[] RopaPorGenero(
        int numero, string nombre, string descripcion, decimal precio, int stock,
        string categoria, string[] colores) =>
    [
        Crear(numero, $"{nombre} Hombre", $"{descripcion} Patrón de hombre.",
            precio, stock, categoria, TallasRopaHombre, colores, Generos.Hombre),
        Crear(100 + numero, $"{nombre} Mujer", $"{descripcion} Patrón de mujer.",
            precio, stock, categoria, TallasRopaMujer, colores, Generos.Mujer)
    ];

    private static Producto[] CalzadoPorGenero(
        int numero, string nombre, string descripcion, decimal precio, int stock,
        string[] colores) =>
    [
        Crear(numero, $"{nombre} Hombre", $"{descripcion} Horma de hombre.",
            precio, stock, "Calzado", TallasCalzadoHombre, colores, Generos.Hombre),
        Crear(100 + numero, $"{nombre} Mujer", $"{descripcion} Horma de mujer.",
            precio, stock, "Calzado", TallasCalzadoMujer, colores, Generos.Mujer)
    ];

    private static Producto Crear(
        int numero,
        string nombre,
        string descripcion,
        decimal precio,
        int stock,
        string categoria,
        string[] tallas,
        string[] colores,
        string genero = Generos.Unisex)
    {
        var slug = GeneradorSlug.Generar(nombre);

        return new Producto(
            Guid.Parse($"6d0c1a5e-3b7f-4c2a-9e10-{numero:D12}"),
            nombre,
            descripcion,
            precio,
            stock,
            categoria,
            slug,
            [$"/imagenes/productos/{slug}-1.jpg", $"/imagenes/productos/{slug}-2.jpg"],
            tallas,
            colores,
            genero);
    }
}
