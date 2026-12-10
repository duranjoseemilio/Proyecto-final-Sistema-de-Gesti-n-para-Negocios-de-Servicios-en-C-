namespace VetCare.Domain;

/// <summary>Fila desnormalizada usada por el tablero de auditoría y los reportes.</summary>
/// <param name="Id">Identificador de la orden.</param>
/// <param name="Folio">Folio de la orden.</param>
/// <param name="ScheduledAt">Fecha y hora programada.</param>
/// <param name="FinishedAt">Fecha y hora de cierre.</param>
/// <param name="ClientName">Nombre del cliente.</param>
/// <param name="PetName">Nombre de la mascota.</param>
/// <param name="TechnicianName">Nombre del técnico.</param>
/// <param name="Status">Estatus de la orden.</param>
/// <param name="Urgency">Urgencia de la orden.</param>
/// <param name="Diagnosis">Diagnóstico.</param>
/// <param name="DetailsCount">Número de servicios e insumos aplicados.</param>
/// <param name="Subtotal">Subtotal de la orden.</param>
/// <param name="Tax">Impuesto de la orden.</param>
/// <param name="Total">Total de la orden.</param>
public sealed record OrderSummary(
    int Id,
    string Folio,
    DateTime ScheduledAt,
    DateTime? FinishedAt,
    string ClientName,
    string PetName,
    string TechnicianName,
    ServiceStatus Status,
    OrderUrgency Urgency,
    string Diagnosis,
    int DetailsCount,
    decimal Subtotal,
    decimal Tax,
    decimal Total)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos.</summary>
    public OrderSummary() : this(
        0, string.Empty, DateTime.Now, null, string.Empty, string.Empty, string.Empty,
        ServiceStatus.Pendiente, OrderUrgency.Normal, string.Empty, 0, 0m, 0m, 0m)
    {
    }
}
