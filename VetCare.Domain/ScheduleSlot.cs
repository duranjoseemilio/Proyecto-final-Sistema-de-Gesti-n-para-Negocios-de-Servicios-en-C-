namespace VetCare.Domain;

/// <summary>Intervalo ocupado por una cita en la agenda de un técnico.</summary>
/// <param name="TechnicianId">Técnico dueño del intervalo.</param>
/// <param name="Start">Inicio del intervalo.</param>
/// <param name="End">Fin del intervalo.</param>
/// <param name="OrderId">Orden que ocupa el intervalo; null cuando es la propuesta.</param>
public sealed record ScheduleSlot(int TechnicianId, DateTime Start, DateTime End, int? OrderId)
{
    /// <summary>Crea un intervalo a partir de la hora de inicio y su duración en minutos.</summary>
    /// <param name="technicianId">Técnico evaluado.</param>
    /// <param name="start">Inicio propuesto.</param>
    /// <param name="durationMinutes">Duración de la cita.</param>
    /// <param name="orderId">Orden que se reprograma, si aplica.</param>
    /// <returns>Nuevo intervalo con el fin calculado.</returns>
    public static ScheduleSlot Create(int technicianId, DateTime start, int durationMinutes, int? orderId = null)
        => new(technicianId, start, start.AddMinutes(durationMinutes), orderId);
}
