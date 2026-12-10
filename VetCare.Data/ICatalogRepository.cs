using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Operaciones de persistencia del catálogo de servicios e insumos.</summary>
public interface ICatalogRepository
{
    /// <summary>Obtiene todo el catálogo activo e inactivo.</summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Artículos ordenados por código.</returns>
    Task<IReadOnlyList<CatalogItem>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Obtiene los códigos existentes para la reconciliación CSV.</summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Conjunto de códigos en la base de datos.</returns>
    Task<IReadOnlySet<string>> GetCodesAsync(CancellationToken cancellationToken = default);

    /// <summary>Sincroniza una importación CSV dentro de una transacción.</summary>
    /// <param name="upserts">Registros validados a insertar o actualizar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Número de filas afectadas.</returns>
    Task<int> SynchronizeAsync(IEnumerable<CatalogUpsert> upserts, CancellationToken cancellationToken = default);
}
