namespace VetCare.Domain;

/// <summary>Orden de servicio clínico con su lista de servicios e insumos.</summary>
/// <param name="Id">Identificador de la orden.</param>
/// <param name="Folio">Folio legible generado por la aplicación.</param>
/// <param name="ClientId">Cliente dueño de la mascota.</param>
/// <param name="PetId">Mascota atendida.</param>
/// <param name="TechnicianId">Técnico asignado.</param>
/// <param name="ScheduledAt">Fecha y hora de la cita.</param>
/// <param name="FinishedAt">Fecha y hora de finalización, si aplica.</param>
/// <param name="Status">Estatus actual de la orden.</param>
/// <param name="Urgency">Nivel de urgencia.</param>
/// <param name="Diagnosis">Diagnóstico descrito por el técnico.</param>
/// <param name="Notes">Notas adicionales de la atención.</param>
/// <param name="IsMember">Indica si el cliente tiene membresía.</param>
/// <param name="Details">Servicios e insumos aplicados.</param>
/// <param name="Subtotal">Suma de líneas antes de impuestos.</param>
/// <param name="Tax">Impuesto calculado.</param>
/// <param name="Total">Subtotal más impuesto.</param>
public sealed record ServiceOrder(
    int Id,
    string Folio,
    int ClientId,
    int PetId,
    int TechnicianId,
    DateTime ScheduledAt,
    DateTime? FinishedAt,
    ServiceStatus Status,
    OrderUrgency Urgency,
    string Diagnosis,
    string Notes,
    bool IsMember,
    IReadOnlyList<OrderDetail> Details,
    decimal Subtotal,
    decimal Tax,
    decimal Total)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos.</summary>
    public ServiceOrder() : this(
        0, string.Empty, 0, 0, 0, DateTime.Now, null, ServiceStatus.Pendiente,
        OrderUrgency.Normal, string.Empty, string.Empty, false,
        Array.Empty<OrderDetail>(), 0m, 0m, 0m)
    {
    }
}
