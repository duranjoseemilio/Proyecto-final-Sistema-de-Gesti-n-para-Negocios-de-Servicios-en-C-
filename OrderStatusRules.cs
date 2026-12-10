namespace VetCare.Domain;

/// <summary>
/// Máquina de estados de una orden de servicio. Define qué cambios de estatus
/// son válidos para evitar, por ejemplo, finalizar una orden ya cancelada.
/// </summary>
/// <remarks>
/// Flujo permitido:
/// Pendiente → En Proceso → Finalizada, y Pendiente / En Proceso → Cancelada.
/// Finalizada y Cancelada son estados terminales.
/// </remarks>
public static class OrderStatusRules
{
    /// <summary>Indica si se permite pasar de un estatus a otro.</summary>
    /// <param name="from">Estatus actual.</param>
    /// <param name="to">Estatus solicitado.</param>
    /// <returns>Verdadero si la transición es válida.</returns>
    public static bool CanTransition(ServiceStatus from, ServiceStatus to) => (from, to) switch
    {
        (ServiceStatus.Pendiente, ServiceStatus.EnProceso) => true,
        (ServiceStatus.Pendiente, ServiceStatus.Cancelada) => true,
        (ServiceStatus.EnProceso, ServiceStatus.Finalizada) => true,
        (ServiceStatus.EnProceso, ServiceStatus.Cancelada) => true,
        _ => false
    };

    /// <summary>Indica si una orden todavía ocupa la agenda (no está cerrada ni cancelada).</summary>
    /// <param name="status">Estatus de la orden.</param>
    /// <returns>Verdadero para Pendiente y En Proceso.</returns>
    public static bool IsActive(ServiceStatus status)
        => status is ServiceStatus.Pendiente or ServiceStatus.EnProceso;

    /// <summary>Indica si la orden puede reprogramarse (sólo antes de iniciar la atención).</summary>
    /// <param name="status">Estatus de la orden.</param>
    /// <returns>Verdadero únicamente para Pendiente.</returns>
    public static bool CanReschedule(ServiceStatus status) => status == ServiceStatus.Pendiente;
}
