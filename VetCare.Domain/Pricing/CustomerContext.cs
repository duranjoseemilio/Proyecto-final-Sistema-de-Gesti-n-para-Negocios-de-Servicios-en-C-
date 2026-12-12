namespace VetCare.Domain.Pricing;

/// <summary>Datos del cliente y de la orden que influyen en recargos y descuentos escalonados.</summary>
/// <param name="IsMember">El cliente posee membresía vigente.</param>
/// <param name="TotalQuantity">Cantidad total de insumos de la orden.</param>
/// <param name="Urgency">Urgencia de la cita.</param>
/// <param name="IsAfterHours">La cita es fuera de horario normal (noche o fin de semana).</param>
public sealed record CustomerContext(bool IsMember, int TotalQuantity, OrderUrgency Urgency, bool IsAfterHours = false);
