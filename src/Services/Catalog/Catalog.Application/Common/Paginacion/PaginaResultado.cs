namespace Catalog.Application.Common.Paginacion;

public sealed record PaginaResultado<T>(
    IReadOnlyCollection<T> Elementos,
    int Pagina,
    int TamanoPagina,
    int TotalElementos,
    int TotalPaginas)
{
    public static PaginaResultado<T> Crear(
        IReadOnlyCollection<T> elementos,
        int pagina,
        int tamanoPagina,
        int totalElementos)
    {
        var totalPaginas = totalElementos == 0
            ? 0
            : (int)Math.Ceiling(totalElementos / (double)tamanoPagina);

        return new PaginaResultado<T>(
            elementos,
            pagina,
            tamanoPagina,
            totalElementos,
            totalPaginas);
    }
}
