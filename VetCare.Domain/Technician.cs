namespace VetCare.Domain;

/// <summary>Técnico o especialista al que se asignan las citas.</summary>
/// <param name="Id">Identificador del técnico.</param>
/// <param name="Name">Nombre completo.</param>
/// <param name="Specialty">Especialidad clínica.</param>
/// <param name="IsActive">Disponibilidad del técnico.</param>
public sealed record Technician(int Id, string Name, string Specialty, bool IsActive)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos.</summary>
    public Technician() : this(0, string.Empty, string.Empty, true)
    {
    }
}
