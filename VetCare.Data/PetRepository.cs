using Microsoft.Data.SqlClient;
using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Repositorio ADO.NET de mascotas.</summary>
public sealed class PetRepository : IPetRepository
{
    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _factory;

    /// <summary>Inicializa el repositorio.</summary>
    /// <param name="factory">Fábrica de conexiones.</param>
    public PetRepository(SqlConnectionFactory factory) => _factory = factory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Pet>> GetByClientAsync(int clientId, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
SELECT Id, ClientId, Name, Species, Breed, BirthDate, IsActive
FROM dbo.Pets
WHERE @clientId = 0 OR ClientId = @clientId
ORDER BY Name";
        command.Parameters.AddWithValue("@clientId", clientId);

        var pets = new List<Pet>();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            pets.Add(MapPet(reader));
        }

        return pets;
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(Pet pet, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
INSERT dbo.Pets (ClientId, Name, Species, Breed, BirthDate, IsActive)
VALUES (@clientId, @name, @species, @breed, @birthDate, @active);
SELECT SCOPE_IDENTITY();";
        AddPetParameters(command, pet);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Pet pet, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
UPDATE dbo.Pets
SET ClientId = @clientId, Name = @name, Species = @species, Breed = @breed,
    BirthDate = @birthDate, IsActive = @active
WHERE Id = @id";
        command.Parameters.AddWithValue("@id", pet.Id);
        AddPetParameters(command, pet);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE dbo.Pets SET IsActive = 0 WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    /// <summary>Convierte la fila actual del lector en una mascota del dominio.</summary>
    private static Pet MapPet(SqlDataReader reader)
        => new(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetString(2),
            reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
            reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
            reader.IsDBNull(5) ? null : DateOnly.FromDateTime(reader.GetDateTime(5)),
            reader.GetBoolean(6));

    /// <summary>Agrega los parámetros SQL de una mascota; los campos opcionales vacíos se guardan como NULL.</summary>
    private static void AddPetParameters(SqlCommand command, Pet pet)
    {
        command.Parameters.AddWithValue("@clientId", pet.ClientId);
        command.Parameters.AddWithValue("@name", pet.Name);
        command.Parameters.AddWithValue("@species", string.IsNullOrWhiteSpace(pet.Species) ? DBNull.Value : (object)pet.Species);
        command.Parameters.AddWithValue("@breed", string.IsNullOrWhiteSpace(pet.Breed) ? DBNull.Value : (object)pet.Breed);
        command.Parameters.AddWithValue("@birthDate", pet.BirthDate.HasValue ? (object)pet.BirthDate.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);
        command.Parameters.AddWithValue("@active", pet.IsActive);
    }
}
