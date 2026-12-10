using Microsoft.Data.SqlClient;
using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Repositorio ADO.NET de clientes; todas las consultas son parametrizadas.</summary>
public sealed class ClientRepository : IClientRepository
{
    private const string SelectSql = @"
SELECT Id, Name, Phone, Email, [Address], IsActive
FROM dbo.Clients";

    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _factory;

    /// <summary>Inicializa el repositorio con la fábrica de conexiones.</summary>
    /// <param name="factory">Fábrica de conexiones a SQL Server.</param>
    public ClientRepository(SqlConnectionFactory factory) => _factory = factory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Client>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        bool hasSearch = !string.IsNullOrWhiteSpace(search);
        string sql = SelectSql;
        if (hasSearch)
        {
            sql += " WHERE Name LIKE @search OR Phone LIKE @search OR Email LIKE @search";
        }

        sql += " ORDER BY Name";

        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        if (hasSearch)
        {
            command.Parameters.AddWithValue("@search", $"%{search}%");
        }

        var clients = new List<Client>();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            clients.Add(new Client(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                reader.GetBoolean(5)));
        }

        return clients;
    }

    /// <inheritdoc />
    public async Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = SelectSql + " WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new Client(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
            reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
            reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
            reader.GetBoolean(5));
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(Client client, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
INSERT dbo.Clients (Name, Phone, Email, [Address], IsActive, CreatedAt)
VALUES (@name, @phone, @email, @address, @active, SYSDATETIME());
SELECT SCOPE_IDENTITY();";
        AddClientParameters(command, client);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Client client, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
UPDATE dbo.Clients
SET Name = @name, Phone = @phone, Email = @email, [Address] = @address, IsActive = @active
WHERE Id = @id";
        command.Parameters.AddWithValue("@id", client.Id);
        AddClientParameters(command, client);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE dbo.Clients SET IsActive = 0 WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    /// <summary>Agrega los parámetros SQL de un cliente; los campos opcionales vacíos se guardan como NULL.</summary>
    private static void AddClientParameters(SqlCommand command, Client client)
    {
        command.Parameters.AddWithValue("@name", client.Name);
        command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(client.Phone) ? DBNull.Value : (object)client.Phone);
        command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(client.Email) ? DBNull.Value : (object)client.Email);
        command.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(client.Address) ? DBNull.Value : (object)client.Address);
        command.Parameters.AddWithValue("@active", client.IsActive);
    }
}
