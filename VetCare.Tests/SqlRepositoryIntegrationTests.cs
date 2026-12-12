using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Data.SqlClient;
using VetCare.Data;
using VetCare.Domain;
using VetCare.Services.Scheduling;

namespace VetCare.Tests;

/// <summary>Pruebas de integración reales contra Microsoft SQL Server.</summary>
[TestClass]
[TestCategory("Integration")]
public sealed class SqlRepositoryIntegrationTests
{
    /// <summary>CRUD completo de clientes con baja lógica.</summary>
    [TestMethod]
    public void ClientRepository_CreateReadUpdateDelete_PersistsChanges()
    {
        string? connectionString = IntegrationTestConfiguration.GetConnectionString();
        IntegrationTestConfiguration.SkipWhenMissing(connectionString);

        var repository = new ClientRepository(new SqlConnectionFactory(connectionString!));
        string unique = Guid.NewGuid().ToString("N")[..8];
        int id = 0;

        try
        {
            id = repository.CreateAsync(new Client(0, $"Prueba {unique}", "555-9999", "prueba@example.com", "Av. Test 1", true)).GetAwaiter().GetResult();
            Client? created = repository.GetByIdAsync(id).GetAwaiter().GetResult();

            Assert.IsNotNull(created);
            Assert.AreEqual($"Prueba {unique}", created!.Name);

            bool updated = repository.UpdateAsync(created with { Name = $"Actualizada {unique}" }).GetAwaiter().GetResult();
            Assert.IsTrue(updated);
            Assert.AreEqual($"Actualizada {unique}", repository.GetByIdAsync(id).GetAwaiter().GetResult()?.Name);

            bool deleted = repository.DeleteAsync(id).GetAwaiter().GetResult();
            Assert.IsTrue(deleted);
            Assert.IsFalse(repository.GetByIdAsync(id).GetAwaiter().GetResult()?.IsActive);
        }
        finally
        {
            if (id > 0)
            {
                repository.DeleteAsync(id).GetAwaiter().GetResult();
            }
        }
    }

    /// <summary>Crea una orden transaccionalmente, valida agenda y cambia su estatus.</summary>
    [TestMethod]
    public void OrderRepository_CreateWithTransaction_AndScheduleValidationWorks()
    {
        string? connectionString = IntegrationTestConfiguration.GetConnectionString();
        IntegrationTestConfiguration.SkipWhenMissing(connectionString);

        var factory = new SqlConnectionFactory(connectionString!);
        var repository = new OrderRepository(factory);
        DateTime scheduled = DateTime.Today.AddDays(30).AddHours(9);

        var order = new ServiceOrder(
            0, string.Empty, 1, 1, 1, scheduled, null, ServiceStatus.Pendiente, OrderUrgency.Normal,
            "Prueba de integración", "Creada por MSTest", false,
            new List<OrderDetail>
            {
                new(0, 0, 1, "Consulta general", 1, 450m, 0m, 450m)
            },
            450m, 72m, 522m);

        int id = 0;
        try
        {
            id = repository.CreateAsync(order).GetAwaiter().GetResult();
            ServiceOrder? saved = repository.GetByIdAsync(id).GetAwaiter().GetResult();
            Assert.IsNotNull(saved);
            Assert.IsTrue(saved!.Folio.StartsWith("SO-", StringComparison.Ordinal));
            Assert.AreEqual(1, saved.Details.Count);

            IReadOnlyList<ScheduleSlot> slots = repository.GetScheduleAsync(scheduled.Date, 1, 60).GetAwaiter().GetResult();
            ScheduleSlot candidate = ScheduleSlot.Create(1, scheduled, 60);
            Assert.IsTrue(new ScheduleValidator().HasOverlap(candidate, slots));

            Assert.IsTrue(repository.UpdateStatusAsync(id, ServiceStatus.Finalizada).GetAwaiter().GetResult());
            Assert.IsNotNull(repository.GetByIdAsync(id).GetAwaiter().GetResult()?.FinishedAt);
        }
        finally
        {
            // Limpieza física del registro de prueba para no dejar datos artificiales.
            if (id > 0)
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                using SqlCommand cleanup = connection.CreateCommand();
                cleanup.CommandText = "DELETE FROM dbo.ServiceOrders WHERE Id = @id";
                cleanup.Parameters.AddWithValue("@id", id);
                cleanup.ExecuteNonQuery(); // OrderDetails se eliminan por ON DELETE CASCADE.
            }
        }
    }

    /// <summary>
    /// La revalidación dentro de la transacción rechaza una segunda orden traslapada
    /// para el mismo técnico, y la reprogramación excluye a la propia orden.
    /// </summary>
    [TestMethod]
    public void OrderRepository_OverlapRescheduleAndTransitions_AreEnforced()
    {
        string? connectionString = IntegrationTestConfiguration.GetConnectionString();
        IntegrationTestConfiguration.SkipWhenMissing(connectionString);

        var repository = new OrderRepository(new SqlConnectionFactory(connectionString!));
        DateTime scheduled = DateTime.Today.AddDays(45).AddHours(11);
        var ids = new List<int>();

        ServiceOrder NewOrder(DateTime at) => new(
            0, string.Empty, 1, 1, 2, at, null, ServiceStatus.Pendiente, OrderUrgency.Normal,
            "Prueba de traslape", "MSTest", false,
            new List<OrderDetail> { new(0, 0, 1, "Consulta general", 1, 450m, 0m, 450m) },
            450m, 72m, 522m);

        try
        {
            ids.Add(repository.CreateAsync(NewOrder(scheduled), 60).GetAwaiter().GetResult());

            // 30 minutos después con el mismo técnico: debe rechazarse dentro de la transacción.
            Assert.ThrowsExactly<ScheduleConflictException>(
                () => repository.CreateAsync(NewOrder(scheduled.AddMinutes(30)), 60).GetAwaiter().GetResult());

            // Una hora después (intervalos que sólo se tocan) sí es válida.
            ids.Add(repository.CreateAsync(NewOrder(scheduled.AddMinutes(60)), 60).GetAwaiter().GetResult());

            // Reprogramar la primera 15 minutos más tarde choca con la segunda.
            Assert.ThrowsExactly<ScheduleConflictException>(
                () => repository.RescheduleAsync(ids[0], 2, scheduled.AddMinutes(15), 60).GetAwaiter().GetResult());

            // Reprogramar la primera 30 minutos antes sólo se traslapa consigo misma: se permite.
            Assert.IsTrue(repository.RescheduleAsync(ids[0], 2, scheduled.AddMinutes(-30), 60).GetAwaiter().GetResult());
            Assert.AreEqual(scheduled.AddMinutes(-30), repository.GetByIdAsync(ids[0]).GetAwaiter().GetResult()!.ScheduledAt);

            // Máquina de estados: Pendiente → Finalizada no está permitido.
            Assert.ThrowsExactly<BusinessRuleException>(
                () => repository.UpdateStatusAsync(ids[0], ServiceStatus.Finalizada, ServiceStatus.Pendiente).GetAwaiter().GetResult());

            // Pendiente → En Proceso → Finalizada sí.
            Assert.IsTrue(repository.UpdateStatusAsync(ids[0], ServiceStatus.EnProceso, ServiceStatus.Pendiente).GetAwaiter().GetResult());
            Assert.IsTrue(repository.UpdateStatusAsync(ids[0], ServiceStatus.Finalizada, ServiceStatus.EnProceso).GetAwaiter().GetResult());

            // Concurrencia optimista: el primer cambio funciona; repetirlo con el mismo
            // estatus esperado (ya obsoleto) no actualiza ninguna fila.
            Assert.IsTrue(repository.UpdateStatusAsync(ids[1], ServiceStatus.EnProceso, ServiceStatus.Pendiente).GetAwaiter().GetResult());
            Assert.IsFalse(repository.UpdateStatusAsync(ids[1], ServiceStatus.EnProceso, ServiceStatus.Pendiente).GetAwaiter().GetResult());

            // Una orden en proceso ya no se puede reprogramar.
            Assert.IsFalse(repository.RescheduleAsync(ids[1], 2, scheduled.AddHours(3), 60).GetAwaiter().GetResult());
        }
        finally
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            foreach (int id in ids)
            {
                using SqlCommand cleanup = connection.CreateCommand();
                cleanup.CommandText = "DELETE FROM dbo.ServiceOrders WHERE Id = @id";
                cleanup.Parameters.AddWithValue("@id", id);
                cleanup.ExecuteNonQuery();
            }
        }
    }

    /// <summary>La sincronización CSV inserta códigos nuevos y actualiza precios existentes.</summary>
    [TestMethod]
    public void CatalogRepository_Synchronize_InsertsAndUpdates()
    {
        string? connectionString = IntegrationTestConfiguration.GetConnectionString();
        IntegrationTestConfiguration.SkipWhenMissing(connectionString);

        var repository = new CatalogRepository(new SqlConnectionFactory(connectionString!));
        string code = "TST-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

        try
        {
            // La prueba utiliza únicamente su propio código; no modifica datos semilla.
            var first = new CatalogItem(0, code, "Artículo de prueba", "Pruebas", 12.34m, ServiceKind.Estandar, true);
            int inserted = repository.SynchronizeAsync(new[]
            {
                new CatalogUpsert(first, CatalogChangeAction.Insert)
            }).GetAwaiter().GetResult();
            Assert.AreEqual(1, inserted);

            var updatedItem = first with { Price = 56.78m, Name = "Artículo actualizado" };
            int updated = repository.SynchronizeAsync(new[]
            {
                new CatalogUpsert(updatedItem, CatalogChangeAction.Update)
            }).GetAwaiter().GetResult();
            Assert.AreEqual(1, updated);

            CatalogItem persisted = repository.GetAllAsync().GetAwaiter().GetResult().Single(item => item.Code == code);
            Assert.AreEqual(56.78m, persisted.Price);
            Assert.AreEqual("Artículo actualizado", persisted.Name);
        }
        finally
        {
            // El código generado es exclusivo de esta prueba y se elimina al terminar.
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            using SqlCommand cleanup = connection.CreateCommand();
            cleanup.CommandText = "DELETE FROM dbo.CatalogItems WHERE Code = @code";
            cleanup.Parameters.AddWithValue("@code", code);
            cleanup.ExecuteNonQuery();
        }
    }
}
