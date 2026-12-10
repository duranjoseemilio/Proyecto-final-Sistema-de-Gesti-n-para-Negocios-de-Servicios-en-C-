using VetCare.Domain;

namespace VetCare.Domain.Pricing;

/// <summary>
/// Clase base del motor polimórfico de cálculo. Cada subclase aplica su regla
/// particular y después delega en <see cref="ApplyGlobalRules"/> los recargos y
/// descuentos escalonados leídos desde appsettings.json.
/// </summary>
public abstract class ServiceCharge
{
    /// <summary>Inicializa la estrategia de precio.</summary>
    /// <param name="item">Artículo de catálogo.</param>
    /// <param name="quantity">Cantidad aplicada.</param>
    /// <param name="settings">Parámetros dinámicos de configuración.</param>
    protected ServiceCharge(CatalogItem item, int quantity, AppSettings settings)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "La cantidad debe ser mayor a cero.");
        }

        Item = item;
        Quantity = quantity;
        Settings = settings;
    }

    /// <summary>Artículo de catálogo que se está cobrando.</summary>
    public CatalogItem Item { get; }

    /// <summary>Cantidad solicitada del artículo.</summary>
    public int Quantity { get; }

    /// <summary>Configuración operativa vigente.</summary>
    protected AppSettings Settings { get; }

    /// <summary>Importe antes de cualquier recargo o descuento.</summary>
    protected decimal BaseAmount => decimal.Round(Item.Price * Quantity, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Indica si este tipo de servicio paga el recargo por horario. Las subclases
    /// pueden sobrescribirlo (por ejemplo, la garantía no lo cobra).
    /// </summary>
    protected virtual bool AppliesAfterHoursSurcharge => true;

    /// <summary>Calcula el importe final de la línea.</summary>
    /// <param name="context">Contexto de membresía, volumen y urgencia.</param>
    /// <returns>Importe redondeado a dos decimales, nunca negativo.</returns>
    public abstract decimal Calculate(CustomerContext context);

    /// <summary>
    /// Aplica, en orden, recargo por urgencia crítica, recargo por horario,
    /// descuento por volumen y descuento por membresía. El orden importa porque
    /// cada regla se aplica sobre el resultado de la anterior (escalonado).
    /// </summary>
    /// <param name="amount">Importe resultante de la regla específica de la subclase.</param>
    /// <param name="context">Contexto del cliente y de la orden.</param>
    /// <returns>Importe ajustado y redondeado.</returns>
    protected decimal ApplyGlobalRules(decimal amount, CustomerContext context)
    {
        decimal result = amount;

        if (context.Urgency == OrderUrgency.Critica)
        {
            result *= 1m + (Settings.CriticalUrgencySurchargePercent / 100m);
        }

        // Recargo por horario: sólo si la cita es nocturna/fin de semana y el tipo de servicio lo admite.
        if (context.IsAfterHours && AppliesAfterHoursSurcharge)
        {
            result *= 1m + (Settings.AfterHoursSurchargePercent / 100m);
        }

        // El descuento por volumen se activa al superar (o igualar) el umbral de insumos.
        if (context.TotalQuantity >= Settings.VolumeDiscountThreshold && Settings.VolumeDiscountThreshold > 0)
        {
            result *= 1m - Settings.VolumeDiscountRate;
        }

        if (context.IsMember)
        {
            result *= 1m - Settings.MembershipDiscountRate;
        }

        return Math.Max(0m, decimal.Round(result, 2, MidpointRounding.AwayFromZero));
    }
}
