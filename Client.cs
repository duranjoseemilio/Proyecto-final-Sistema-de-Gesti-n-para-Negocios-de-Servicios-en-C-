namespace VetCare.Domain;

/// <summary>Cliente (dueño) de una o más mascotas.</summary>
/// <param name="Id">Identificador autogenerado por SQL Server.</param>
/// <param name="Name">Nombre completo del cliente.</param>
/// <param name="Phone">Teléfono de contacto.</param>
/// <param name="Email">Correo electrónico.</param>
/// <param name="Address">Dirección postal.</param>
/// <param name="IsActive">Indica si el cliente está dado de alta lógicamente.</param>
public sealed record Client(
    int Id,
    string Name,
    string Phone,
    string Email,
    string Address,
    bool IsActive)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos de WinForms.</summary>
    public Client() : this(0, string.Empty, string.Empty, string.Empty, string.Empty, true)
    {
    }
}
