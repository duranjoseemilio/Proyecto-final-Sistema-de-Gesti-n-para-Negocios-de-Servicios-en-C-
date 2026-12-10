using Microsoft.Data.SqlClient;
using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Repositorio de lectura de técnicos.</summary>
public sealed class TechnicianRepository : ITechnicianRepository
{
    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _factory;

    /// <summary>Inicializa el repositorio.</summary>
    /// <param name="factory">Fábrica de conexiones.</param>
    public TechnicianRepository(SqlConnectionFactory factory) => _factory = factory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Technician>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Name, Specialty, IsActive FROM dbo.Technicians WHERE IsActive = 1 ORDER BY Name";

        var technicians = new List<Technician>();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            technicians.Add(new Technician(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                reader.GetBoolean(3)));
        }

        return technicians;
    }
}
