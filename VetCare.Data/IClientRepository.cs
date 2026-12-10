using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Operaciones de persistencia de clientes.</summary>
public interface IClientRepository
{
    /// <summary>Obtiene clientes, opcionalmente filtrados por texto.</summary>
    /// <param name="search">Texto a buscar en nombre, teléfono o correo.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Clientes coincidentes.</returns>
    Task<IReadOnlyList<Client>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);

    /// <summary>Obtiene un cliente por identificador.</summary>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Cliente o null.</returns>
    Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Inserta un cliente y devuelve su identificador.</summary>
    /// <param name="client">Datos del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Identificador generado.</returns>
    Task<int> CreateAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>Actualiza un cliente existente.</summary>
    /// <param name="client">Cliente con los nuevos valores.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se actualizó una fila.</returns>
    Task<bool> UpdateAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>Da de baja lógicamente un cliente.</summary>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se actualizó una fila.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
