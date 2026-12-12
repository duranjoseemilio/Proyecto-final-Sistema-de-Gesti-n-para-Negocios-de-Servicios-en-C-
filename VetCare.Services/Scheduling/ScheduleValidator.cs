using System.Globalization;
using VetCare.Domain;

namespace VetCare.Services.Scheduling;

/// <summary>
/// Algoritmo de validación de no-solapamiento de agenda. Dos intervalos se
/// consideran en conflicto cuando comparten técnico y se cortan estrictamente;
/// que uno termine exactamente cuando el otro empieza NO es solapamiento.
/// También valida que la cita completa quede dentro del horario de atención.
/// </summary>
public sealed class ScheduleValidator
{
    /// <summary>Duración por defecto de una cita clínica.</summary>
    public const int DefaultDurationMinutes = 60;

    /// <summary>Indica si el intervalo propuesto choca con alguna cita existente.</summary>
    /// <param name="candidate">Intervalo propuesto.</param>
    /// <param name="existing">Citas ya registradas.</param>
    /// <returns>Verdadero si existe al menos un solapamiento.</returns>
    public bool HasOverlap(ScheduleSlot candidate, IEnumerable<ScheduleSlot> existing)
        => FindConflicts(candidate, existing).Count > 0;

    /// <summary>
    /// Devuelve todas las citas que se traslapan con la propuesta. Se excluye la
    /// propia orden cuando se está reprogramando (para no detectarse a sí misma).
    /// </summary>
    /// <param name="candidate">Intervalo propuesto.</param>
    /// <param name="existing">Citas ya registradas.</param>
    /// <returns>Lista de intervalos conflictivos.</returns>
    public IReadOnlyList<ScheduleSlot> FindConflicts(ScheduleSlot candidate, IEnumerable<ScheduleSlot> existing)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(existing);

        var conflicts = new List<ScheduleSlot>();
        foreach (ScheduleSlot slot in existing)
        {
            if (slot.TechnicianId != candidate.TechnicianId)
            {
                continue;
            }

            // Al reprogramar, la orden actual no cuenta como conflicto.
            if (candidate.OrderId.HasValue && slot.OrderId == candidate.OrderId)
            {
                continue;
            }

            // Intervalos semiabiertos [inicio, fin): A y B se traslapan si
            // A empieza antes de que B termine y B empieza antes de que A termine.
            if (slot.Start < candidate.End && candidate.Start < slot.End)
            {
                conflicts.Add(slot);
            }
        }

        return conflicts;
    }

    /// <summary>Construye el intervalo propuesto usando la duración indicada.</summary>
    /// <param name="technicianId">Técnico evaluado.</param>
    /// <param name="start">Inicio de la cita.</param>
    /// <param name="durationMinutes">Duración en minutos.</param>
    /// <param name="orderId">Orden que se reprograma, si aplica.</param>
    /// <returns>Intervalo listo para validar.</returns>
    public ScheduleSlot BuildCandidate(int technicianId, DateTime start, int durationMinutes = DefaultDurationMinutes, int? orderId = null)
    {
        if (durationMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMinutes), "La duración debe ser positiva.");
        }

        return ScheduleSlot.Create(technicianId, start, durationMinutes, orderId);
    }

    /// <summary>
    /// Verifica que la cita completa (inicio y fin) quede dentro del horario de
    /// atención configurado y que no cruce la medianoche.
    /// </summary>
    /// <param name="candidate">Intervalo propuesto.</param>
    /// <param name="openTime">Hora de apertura en formato HH:mm.</param>
    /// <param name="closeTime">Hora de cierre en formato HH:mm.</param>
    /// <returns>Verdadero si la cita cabe en el horario; también si el horario configurado es inválido.</returns>
    public bool IsWithinBusinessHours(ScheduleSlot candidate, string? openTime, string? closeTime)
    {
        ArgumentNullException.ThrowIfNull(candidate);

        if (!TryParseTime(openTime, out TimeOnly open) || !TryParseTime(closeTime, out TimeOnly close) || open >= close)
        {
            // Un horario mal configurado no debe bloquear la operación diaria;
            // el panel de configuración ya impide guardarlo así.
            return true;
        }

        // La cita debe terminar el mismo día en que empieza (no cruza medianoche);
        // como el cierre siempre es anterior a las 24:00, esto también la descarta.
        if (candidate.End.Date != candidate.Start.Date)
        {
            return false;
        }

        return TimeOnly.FromDateTime(candidate.Start) >= open
            && TimeOnly.FromDateTime(candidate.End) <= close;
    }

    /// <summary>Convierte un texto HH:mm a <see cref="TimeOnly"/> con cultura invariante.</summary>
    /// <param name="value">Texto a convertir.</param>
    /// <param name="time">Hora resultante.</param>
    /// <returns>Verdadero si el formato es válido.</returns>
    public static bool TryParseTime(string? value, out TimeOnly time)
        => TimeOnly.TryParseExact(
            value?.Trim(), new[] { "HH:mm", "H:mm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
}
