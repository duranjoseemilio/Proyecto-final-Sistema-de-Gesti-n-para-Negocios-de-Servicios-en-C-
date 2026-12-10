namespace VetCare.Domain;

/// <summary>Mascota perteneciente a un cliente; entidad de atención del negocio.</summary>
/// <param name="Id">Identificador de la mascota.</param>
/// <param name="ClientId">Cliente dueño de la mascota.</param>
/// <param name="Name">Nombre de la mascota.</param>
/// <param name="Species">Especie (perro, gato, ave, etc.).</param>
/// <param name="Breed">Raza o variedad.</param>
/// <param name="BirthDate">Fecha de nacimiento, si se conoce.</param>
/// <param name="IsActive">Baja lógica de la mascota.</param>
public sealed record Pet(
    int Id,
    int ClientId,
    string Name,
    string Species,
    string Breed,
    DateOnly? BirthDate,
    bool IsActive)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos.</summary>
    public Pet() : this(0, 0, string.Empty, string.Empty, string.Empty, null, true)
    {
    }
}
