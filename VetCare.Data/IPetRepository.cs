using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Operaciones de persistencia de mascotas.</summary>
public interface IPetRepository
{
    /// <summary>Obtiene las mascotas de un cliente.</summary>
    /// <param name="clientId">Identificador del cliente; 0 devuelve todas.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Mascotas encontradas.</returns>
    Task<IReadOnlyList<Pet>> GetByClientAsync(int clientId, CancellationToken cancellationToken = default);

    /// <summary>Inserta una mascota y devuelve su identificador.</summary>
    /// <param name="pet">Datos de la mascota.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Identificador generado.</returns>
    Task<int> CreateAsync(Pet pet, CancellationToken cancellationToken = default);

    /// <summary>Actualiza una mascota.</summary>
    /// <param name="pet">Mascota con los nuevos valores.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se actualizó una fila.</returns>
    Task<bool> UpdateAsync(Pet pet, CancellationToken cancellationToken = default);

    /// <summary>Da de baja lógicamente una mascota.</summary>
    /// <param name="id">Identificador de la mascota.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se actualizó una fila.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
