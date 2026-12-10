using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Operaciones de lectura de técnicos disponibles.</summary>
public interface ITechnicianRepository
{
    /// <summary>Obtiene los técnicos activos.</summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Técnicos activos.</returns>
    Task<IReadOnlyList<Technician>> GetActiveAsync(CancellationToken cancellationToken = default);
}
