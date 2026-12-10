using Microsoft.Data.SqlClient;

namespace VetCare.Data;

/// <summary>Crea conexiones a SQL Server a partir de la cadena configurada en JSON.</summary>
public sealed class SqlConnectionFactory
{
    /// <summary>Cadena de conexión leída de appsettings.json.</summary>
    private readonly string _connectionString;

    /// <summary>Inicializa la fábrica con la cadena de conexión vigente.</summary>
    /// <param name="connectionString">Cadena de conexión de Microsoft SQL Server.</param>
    public SqlConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    /// <summary>Devuelve una nueva conexión; el llamador debe disponerla con using.</summary>
    /// <returns>Nueva instancia de <see cref="SqlConnection"/>.</returns>
    public SqlConnection Create() => new(_connectionString);

    /// <summary>Comprueba que la conexión y las credenciales sean válidas.</summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    public async Task TestAsync(CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = Create();
        await connection.OpenAsync(cancellationToken);
    }
}
