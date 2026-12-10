using Microsoft.Data.SqlClient;
using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Repositorio del catálogo; la sincronización CSV se hace con SqlTransaction.</summary>
public sealed class CatalogRepository : ICatalogRepository
{
    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _factory;

    /// <summary>Inicializa el repositorio.</summary>
    /// <param name="factory">Fábrica de conexiones.</param>
    public CatalogRepository(SqlConnectionFactory factory) => _factory = factory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<CatalogItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
SELECT Id, Code, Name, ISNULL(Category, ''), Price, Kind, IsActive
FROM dbo.CatalogItems
ORDER BY Code";

        var items = new List<CatalogItem>();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new CatalogItem(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetDecimal(4),
                ParseKind(reader.GetString(5)),
                reader.GetBoolean(6)));
        }

        return items;
    }

    /// <inheritdoc />
    public async Task<IReadOnlySet<string>> GetCodesAsync(CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Code FROM dbo.CatalogItems";

        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            codes.Add(reader.GetString(0));
        }

        return codes;
    }

    /// <inheritdoc />
    public async Task<int> SynchronizeAsync(IEnumerable<CatalogUpsert> upserts, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(upserts);

        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlTransaction transaction = connection.BeginTransaction();
        int affectedRows = 0;

        try
        {
            foreach (CatalogUpsert upsert in upserts)
            {
                CatalogItem item = upsert.Item;
                if (upsert.Action == CatalogChangeAction.Update)
                {
                    using SqlCommand update = connection.CreateCommand();
                    update.Transaction = transaction;
                    update.CommandText = @"
UPDATE dbo.CatalogItems
SET Name = @name, Category = @category, Price = @price, Kind = @kind,
    IsActive = @active, UpdatedAt = SYSDATETIME()
WHERE Code = @code";
                    AddParameters(update, item);
                    int rows = await update.ExecuteNonQueryAsync(cancellationToken);

                    if (rows == 0)
                    {
                        // El código desapareció entre la lectura y la escritura: se inserta.
                        affectedRows += await InsertAsync(connection, transaction, item, cancellationToken);
                    }
                    else
                    {
                        affectedRows += rows;
                    }
                }
                else
                {
                    affectedRows += await InsertAsync(connection, transaction, item, cancellationToken);
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return affectedRows;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>Inserta un artículo dentro de la transacción indicada.</summary>
    /// <param name="connection">Conexión abierta.</param>
    /// <param name="transaction">Transacción activa.</param>
    /// <param name="item">Artículo a insertar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Filas afectadas (siempre 1).</returns>
    private static async Task<int> InsertAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        CatalogItem item,
        CancellationToken cancellationToken)
    {
        using SqlCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"
INSERT dbo.CatalogItems (Code, Name, Category, Price, Kind, IsActive, UpdatedAt)
VALUES (@code, @name, @category, @price, @kind, @active, SYSDATETIME())";
        AddParameters(command, item);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>Agrega los parámetros SQL de un artículo de catálogo (consulta parametrizada).</summary>
    private static void AddParameters(SqlCommand command, CatalogItem item)
    {
        command.Parameters.AddWithValue("@code", item.Code);
        command.Parameters.AddWithValue("@name", item.Name);
        command.Parameters.AddWithValue("@category", string.IsNullOrWhiteSpace(item.Category) ? DBNull.Value : (object)item.Category);
        command.Parameters.AddWithValue("@price", item.Price);
        command.Parameters.AddWithValue("@kind", item.Kind.ToString());
        command.Parameters.AddWithValue("@active", item.IsActive);
    }

    /// <summary>Convierte el texto almacenado en la BD al tipo de servicio; Estándar si no se reconoce.</summary>
    private static ServiceKind ParseKind(string value)
        => Enum.TryParse<ServiceKind>(value, ignoreCase: true, out ServiceKind kind) ? kind : ServiceKind.Estandar;
}
