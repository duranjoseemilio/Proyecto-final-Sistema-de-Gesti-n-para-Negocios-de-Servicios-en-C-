using System.Globalization;
using Microsoft.Data.SqlClient;
using VetCare.Domain;

namespace VetCare.Data;

/// <summary>
/// Repositorio de órdenes. La creación de una orden con sus detalles usa una
/// transacción explícita (<see cref="SqlTransaction"/>) para garantizar atomicidad.
/// </summary>
public sealed class OrderRepository : IOrderRepository
{
    private const string SelectSummarySql = @"
SELECT o.Id, o.Folio, o.ScheduledAt, o.FinishedAt,
       c.Name AS ClientName, p.Name AS PetName, t.Name AS TechnicianName,
       o.Status, o.Urgency, o.Diagnosis,
       (SELECT COUNT(*) FROM dbo.OrderDetails d WHERE d.OrderId = o.Id) AS DetailsCount,
       o.Subtotal, o.Tax, o.Total
FROM dbo.ServiceOrders o
INNER JOIN dbo.Clients c ON c.Id = o.ClientId
INNER JOIN dbo.Pets p ON p.Id = o.PetId
INNER JOIN dbo.Technicians t ON t.Id = o.TechnicianId
WHERE 1 = 1";

    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _factory;

    /// <summary>Inicializa el repositorio.</summary>
    /// <param name="factory">Fábrica de conexiones.</param>
    public OrderRepository(SqlConnectionFactory factory) => _factory = factory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderSummary>> GetAllAsync(
        ServiceStatus? status = null,
        DateTime? date = null,
        CancellationToken cancellationToken = default)
    {
        string sql = SelectSummarySql;
        if (status.HasValue)
        {
            sql += " AND o.Status = @status";
        }

        if (date.HasValue)
        {
            sql += " AND o.ScheduledAt >= @from AND o.ScheduledAt < @to";
        }

        sql += " ORDER BY o.ScheduledAt DESC, o.Id DESC";

        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        if (status.HasValue)
        {
            command.Parameters.AddWithValue("@status", status.Value.ToString());
        }

        if (date.HasValue)
        {
            command.Parameters.AddWithValue("@from", date.Value.Date);
            command.Parameters.AddWithValue("@to", date.Value.Date.AddDays(1));
        }

        var orders = new List<OrderSummary>();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            orders.Add(new OrderSummary(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetDateTime(2),
                reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                ParseStatus(reader.GetString(7)),
                ParseUrgency(reader.GetString(8)),
                reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                reader.GetInt32(10),
                reader.GetDecimal(11),
                reader.GetDecimal(12),
                reader.GetDecimal(13)));
        }

        return orders;
    }

    /// <inheritdoc />
    public async Task<ServiceOrder?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);

        ServiceOrder? order = null;
        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = @"
SELECT Id, Folio, ClientId, PetId, TechnicianId, ScheduledAt, FinishedAt,
       Status, Urgency, Diagnosis, ISNULL(Notes, ''), IsMember, Subtotal, Tax, Total
FROM dbo.ServiceOrders
WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                order = new ServiceOrder(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4),
                    reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    ParseStatus(reader.GetString(7)),
                    ParseUrgency(reader.GetString(8)),
                    reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                    reader.GetString(10),
                    reader.GetBoolean(11),
                    Array.Empty<OrderDetail>(),
                    reader.GetDecimal(12),
                    reader.GetDecimal(13),
                    reader.GetDecimal(14));
            }
        }

        if (order is null)
        {
            return null;
        }

        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = @"
SELECT d.Id, d.OrderId, d.CatalogItemId, i.Name, d.Quantity, d.UnitPrice, d.Discount, d.Subtotal
FROM dbo.OrderDetails d
INNER JOIN dbo.CatalogItems i ON i.Id = d.CatalogItemId
WHERE d.OrderId = @id
ORDER BY d.Id";
            command.Parameters.AddWithValue("@id", id);

            var details = new List<OrderDetail>();
            using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                details.Add(new OrderDetail(
                    reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetString(3),
                    reader.GetInt32(4), reader.GetDecimal(5), reader.GetDecimal(6), reader.GetDecimal(7)));
            }

            return order with { Details = details };
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ScheduleSlot>> GetScheduleAsync(
        DateTime date,
        int? technicianId,
        int durationMinutes = 60,
        CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
SELECT Id, TechnicianId, ScheduledAt
FROM dbo.ServiceOrders
WHERE ScheduledAt >= @from AND ScheduledAt < @to
  AND Status IN (N'Pendiente', N'EnProceso')
  AND (@technicianId IS NULL OR TechnicianId = @technicianId)";
        // Se incluye el día anterior: una cita de las 23:30 puede invadir el día consultado.
        command.Parameters.AddWithValue("@from", date.Date.AddDays(-1));
        command.Parameters.AddWithValue("@to", date.Date.AddDays(1));
        command.Parameters.AddWithValue("@technicianId", technicianId.HasValue ? (object)technicianId.Value : DBNull.Value);

        var slots = new List<ScheduleSlot>();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            slots.Add(ScheduleSlot.Create(
                reader.GetInt32(1),
                reader.GetDateTime(2),
                durationMinutes,
                reader.GetInt32(0)));
        }

        return slots;
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(ServiceOrder order, int durationMinutes = 60, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            // Revalidación dentro de la transacción: evita que dos recepcionistas
            // agenden el mismo horario entre la validación en pantalla y el INSERT.
            await EnsureNoOverlapAsync(
                connection, transaction, order.TechnicianId, order.ScheduledAt, durationMinutes, null, cancellationToken);

            string folio = await GenerateFolioAsync(connection, transaction, order.ScheduledAt, cancellationToken);
            int orderId;

            using (SqlCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"
INSERT dbo.ServiceOrders
 (Folio, ClientId, PetId, TechnicianId, ScheduledAt, FinishedAt, Status, Urgency,
  Diagnosis, Notes, Subtotal, Tax, Total, IsMember, CreatedAt)
VALUES
 (@folio, @clientId, @petId, @technicianId, @scheduledAt, @finishedAt, @status, @urgency,
  @diagnosis, @notes, @subtotal, @tax, @total, @isMember, SYSDATETIME());
SELECT SCOPE_IDENTITY();";
                command.Parameters.AddWithValue("@folio", folio);
                command.Parameters.AddWithValue("@clientId", order.ClientId);
                command.Parameters.AddWithValue("@petId", order.PetId);
                command.Parameters.AddWithValue("@technicianId", order.TechnicianId);
                command.Parameters.AddWithValue("@scheduledAt", order.ScheduledAt);
                command.Parameters.AddWithValue("@finishedAt", order.FinishedAt.HasValue ? (object)order.FinishedAt.Value : DBNull.Value);
                command.Parameters.AddWithValue("@status", order.Status.ToString());
                command.Parameters.AddWithValue("@urgency", order.Urgency.ToString());
                command.Parameters.AddWithValue("@diagnosis", string.IsNullOrWhiteSpace(order.Diagnosis) ? DBNull.Value : (object)order.Diagnosis);
                command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(order.Notes) ? DBNull.Value : (object)order.Notes);
                command.Parameters.AddWithValue("@subtotal", order.Subtotal);
                command.Parameters.AddWithValue("@tax", order.Tax);
                command.Parameters.AddWithValue("@total", order.Total);
                command.Parameters.AddWithValue("@isMember", order.IsMember);
                orderId = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
            }

            foreach (OrderDetail detail in order.Details)
            {
                using SqlCommand command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"
INSERT dbo.OrderDetails (OrderId, CatalogItemId, Quantity, UnitPrice, Discount, Subtotal)
VALUES (@orderId, @catalogItemId, @quantity, @unitPrice, @discount, @subtotal)";
                command.Parameters.AddWithValue("@orderId", orderId);
                command.Parameters.AddWithValue("@catalogItemId", detail.CatalogItemId);
                command.Parameters.AddWithValue("@quantity", detail.Quantity);
                command.Parameters.AddWithValue("@unitPrice", detail.UnitPrice);
                command.Parameters.AddWithValue("@discount", detail.Discount);
                command.Parameters.AddWithValue("@subtotal", detail.Subtotal);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return orderId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> UpdateStatusAsync(
        int id,
        ServiceStatus status,
        ServiceStatus? expectedStatus = null,
        CancellationToken cancellationToken = default)
    {
        if (expectedStatus.HasValue && !OrderStatusRules.CanTransition(expectedStatus.Value, status))
        {
            throw new BusinessRuleException("Msg.InvalidTransition");
        }

        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
UPDATE dbo.ServiceOrders
SET Status = @status,
    FinishedAt = CASE
        WHEN @status = N'Finalizada' AND FinishedAt IS NULL THEN SYSDATETIME()
        ELSE FinishedAt
    END
WHERE Id = @id
  AND (@expected IS NULL OR Status = @expected)";
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@status", status.ToString());
        command.Parameters.AddWithValue("@expected", expectedStatus.HasValue ? expectedStatus.Value.ToString() : DBNull.Value);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    /// <inheritdoc />
    public async Task<bool> RescheduleAsync(
        int id,
        int technicianId,
        DateTime newStart,
        int durationMinutes = 60,
        CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _factory.Create();
        await connection.OpenAsync(cancellationToken);
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            // La propia orden se excluye para que no se detecte a sí misma como conflicto.
            await EnsureNoOverlapAsync(connection, transaction, technicianId, newStart, durationMinutes, id, cancellationToken);

            using SqlCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
UPDATE dbo.ServiceOrders
SET ScheduledAt = @scheduledAt, TechnicianId = @technicianId
WHERE Id = @id AND Status = N'Pendiente'";
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@technicianId", technicianId);
            command.Parameters.AddWithValue("@scheduledAt", newStart);
            bool updated = await command.ExecuteNonQueryAsync(cancellationToken) == 1;

            await transaction.CommitAsync(cancellationToken);
            return updated;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>
    /// Verifica, dentro de la transacción, que el técnico no tenga otra cita activa
    /// que se traslape con [inicio, inicio + duración). Usa UPDLOCK + HOLDLOCK para
    /// bloquear el rango consultado hasta el COMMIT y evitar condiciones de carrera.
    /// </summary>
    /// <param name="connection">Conexión abierta.</param>
    /// <param name="transaction">Transacción activa.</param>
    /// <param name="technicianId">Técnico evaluado.</param>
    /// <param name="start">Inicio propuesto.</param>
    /// <param name="durationMinutes">Duración de la cita.</param>
    /// <param name="excludeOrderId">Orden a ignorar (reprogramación) o null.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <exception cref="ScheduleConflictException">Si existe un traslape.</exception>
    private static async Task EnsureNoOverlapAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int technicianId,
        DateTime start,
        int durationMinutes,
        int? excludeOrderId,
        CancellationToken cancellationToken)
    {
        using SqlCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        // Dos intervalos [S, S+d) y [N, N+d) se traslapan si S < N+d y S+d > N.
        command.CommandText = @"
SELECT COUNT(*)
FROM dbo.ServiceOrders WITH (UPDLOCK, HOLDLOCK)
WHERE TechnicianId = @technicianId
  AND Status IN (N'Pendiente', N'EnProceso')
  AND (@excludeId IS NULL OR Id <> @excludeId)
  AND ScheduledAt < @newEnd
  AND DATEADD(MINUTE, @duration, ScheduledAt) > @newStart";
        command.Parameters.AddWithValue("@technicianId", technicianId);
        command.Parameters.AddWithValue("@excludeId", excludeOrderId.HasValue ? excludeOrderId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@newStart", start);
        command.Parameters.AddWithValue("@newEnd", start.AddMinutes(durationMinutes));
        command.Parameters.AddWithValue("@duration", durationMinutes);

        int conflicts = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken), CultureInfo.InvariantCulture);
        if (conflicts > 0)
        {
            throw new ScheduleConflictException();
        }
    }

    /// <summary>Genera un folio único por día usando el último consecutivo de la BD.</summary>
    /// <param name="connection">Conexión abierta.</param>
    /// <param name="transaction">Transacción activa.</param>
    /// <param name="scheduledAt">Fecha de la cita.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Folio con formato SO-aaaaMMdd-NNN.</returns>
    private static async Task<string> GenerateFolioAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        DateTime scheduledAt,
        CancellationToken cancellationToken)
    {
        string prefix = $"SO-{scheduledAt:yyyyMMdd}-";
        using SqlCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"
SELECT TOP 1 Folio FROM dbo.ServiceOrders
WHERE Folio LIKE @prefix
ORDER BY Id DESC";
        command.Parameters.AddWithValue("@prefix", prefix + "%");

        int next = 1;
        object? result = await command.ExecuteScalarAsync(cancellationToken);
        if (result is string lastFolio && lastFolio.Length > prefix.Length
            && int.TryParse(lastFolio.Substring(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int lastNumber))
        {
            next = lastNumber + 1;
        }

        return prefix + next.ToString("D3", CultureInfo.InvariantCulture);
    }

    /// <summary>Convierte el texto almacenado en la BD al enum de estatus.</summary>
    /// <param name="value">Valor de la columna Status.</param>
    /// <returns>Estatus correspondiente; Pendiente si no se reconoce.</returns>
    private static ServiceStatus ParseStatus(string value)
        => Enum.TryParse<ServiceStatus>(value, ignoreCase: true, out ServiceStatus status) ? status : ServiceStatus.Pendiente;

    /// <summary>Convierte el texto almacenado en la BD al enum de urgencia.</summary>
    /// <param name="value">Valor de la columna Urgency.</param>
    /// <returns>Urgencia correspondiente; Normal si no se reconoce.</returns>
    private static OrderUrgency ParseUrgency(string value)
        => Enum.TryParse<OrderUrgency>(value, ignoreCase: true, out OrderUrgency urgency) ? urgency : OrderUrgency.Normal;
}
