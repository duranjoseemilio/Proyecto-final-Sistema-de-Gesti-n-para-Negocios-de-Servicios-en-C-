using VetCare.Domain;

namespace VetCare.Data;

/// <summary>Operaciones de persistencia de órdenes y agenda.</summary>
public interface IOrderRepository
{
    /// <summary>Obtiene órdenes desnormalizadas para el tablero y reportes.</summary>
    /// <param name="status">Filtro opcional de estatus.</param>
    /// <param name="date">Filtro opcional de día programado.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Resumen de órdenes.</returns>
    Task<IReadOnlyList<OrderSummary>> GetAllAsync(ServiceStatus? status = null, DateTime? date = null, CancellationToken cancellationToken = default);

    /// <summary>Obtiene una orden completa con sus líneas de detalle.</summary>
    /// <param name="id">Identificador de la orden.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Orden completa o null.</returns>
    Task<ServiceOrder?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene los intervalos ocupados que pueden afectar una fecha (incluye el día
    /// anterior para detectar citas que cruzan la medianoche).
    /// </summary>
    /// <param name="date">Día a consultar.</param>
    /// <param name="technicianId">Técnico; null para todos.</param>
    /// <param name="durationMinutes">Duración asumida de cada cita.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Intervalos ocupados.</returns>
    Task<IReadOnlyList<ScheduleSlot>> GetScheduleAsync(DateTime date, int? technicianId, int durationMinutes = 60, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea una orden y sus detalles en una sola transacción. Antes de insertar
    /// vuelve a validar el traslape dentro de la transacción con bloqueo de rango,
    /// para que dos usuarios simultáneos no puedan ocupar el mismo horario.
    /// </summary>
    /// <param name="order">Orden a persistir.</param>
    /// <param name="durationMinutes">Duración de la cita en minutos.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Identificador de la orden creada.</returns>
    /// <exception cref="ScheduleConflictException">Si el técnico ya tiene una cita traslapada.</exception>
    Task<int> CreateAsync(ServiceOrder order, int durationMinutes = 60, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia el estatus de una orden. Si se indica <paramref name="expectedStatus"/>,
    /// valida la transición con <see cref="OrderStatusRules"/> y aplica concurrencia
    /// optimista (sólo actualiza si el estatus en la BD sigue siendo el esperado).
    /// </summary>
    /// <param name="id">Identificador de la orden.</param>
    /// <param name="status">Nuevo estatus.</param>
    /// <param name="expectedStatus">Estatus actual conocido por la interfaz.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se actualizó una fila.</returns>
    /// <exception cref="BusinessRuleException">Si la transición no está permitida.</exception>
    Task<bool> UpdateStatusAsync(int id, ServiceStatus status, ServiceStatus? expectedStatus = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reprograma una orden pendiente a una nueva fecha/hora y técnico, validando
    /// el traslape dentro de la transacción y excluyendo a la propia orden.
    /// </summary>
    /// <param name="id">Orden a reprogramar.</param>
    /// <param name="technicianId">Técnico asignado.</param>
    /// <param name="newStart">Nueva fecha y hora.</param>
    /// <param name="durationMinutes">Duración de la cita.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se reprogramó; falso si la orden ya no está pendiente.</returns>
    /// <exception cref="ScheduleConflictException">Si el nuevo horario se traslapa.</exception>
    Task<bool> RescheduleAsync(int id, int technicianId, DateTime newStart, int durationMinutes = 60, CancellationToken cancellationToken = default);
}
