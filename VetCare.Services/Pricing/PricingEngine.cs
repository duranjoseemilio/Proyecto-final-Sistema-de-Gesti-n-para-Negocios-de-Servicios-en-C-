using VetCare.Domain;
using VetCare.Domain.Pricing;
using VetCare.Services.Scheduling;

namespace VetCare.Services.Pricing;

/// <summary>Línea a cotizar: artículo de catálogo más cantidad solicitada.</summary>
/// <param name="Item">Artículo de catálogo.</param>
/// <param name="Quantity">Cantidad del artículo.</param>
public sealed record QuoteLine(CatalogItem Item, int Quantity);

/// <summary>Resultado de cotizar una orden completa.</summary>
/// <param name="Details">Líneas con precio neto y descuento calculados.</param>
/// <param name="Subtotal">Suma de líneas.</param>
/// <param name="Tax">Impuesto configurado.</param>
/// <param name="Total">Subtotal más impuesto.</param>
public sealed record OrderQuote(
    IReadOnlyList<OrderDetail> Details,
    decimal Subtotal,
    decimal Tax,
    decimal Total);

/// <summary>
/// Orquesta el motor polimórfico: elige la subclase de <see cref="ServiceCharge"/>
/// según el tipo de artículo y aplica descuentos escalonados y el impuesto global.
/// </summary>
public sealed class PricingEngine
{
    /// <summary>Parámetros de impuestos, recargos y descuentos leídos del JSON.</summary>
    private readonly AppSettings _settings;

    /// <summary>Inicializa el motor con la configuración vigente.</summary>
    /// <param name="settings">Parámetros leídos desde appsettings.json.</param>
    public PricingEngine(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;
    }

    /// <summary>Calcula el importe de todas las líneas y el total de la orden.</summary>
    /// <param name="lines">Servicios e insumos solicitados.</param>
    /// <param name="isMember">Indica si el cliente tiene membresía.</param>
    /// <param name="urgency">Urgencia de la cita.</param>
    /// <param name="scheduledAt">Fecha y hora de la cita (para el recargo por horario); null = sin recargo.</param>
    /// <returns>Cotización detallada.</returns>
    public OrderQuote Calculate(IEnumerable<QuoteLine> lines, bool isMember, OrderUrgency urgency, DateTime? scheduledAt = null)
    {
        // Un mismo artículo capturado varias veces se fusiona en una sola línea:
        // la tabla OrderDetails exige (OrderId, CatalogItemId) único.
        List<QuoteLine> materialized = MergeDuplicates(lines);
        int totalQuantity = materialized.Sum(line => line.Quantity);
        bool afterHours = scheduledAt.HasValue && IsAfterHours(scheduledAt.Value);
        var context = new CustomerContext(isMember, totalQuantity, urgency, afterHours);
        var details = new List<OrderDetail>();

        foreach (QuoteLine line in materialized)
        {
            ServiceCharge charge = line.Item.Kind switch
            {
                ServiceKind.Express => new ExpressServiceCharge(line.Item, line.Quantity, _settings),
                ServiceKind.Garantia => new WarrantyServiceCharge(line.Item, line.Quantity, _settings),
                _ => new StandardServiceCharge(line.Item, line.Quantity, _settings)
            };

            decimal net = charge.Calculate(context);
            decimal listAmount = decimal.Round(line.Item.Price * line.Quantity, 2, MidpointRounding.AwayFromZero);
            decimal discount = Math.Max(0m, decimal.Round(listAmount - net, 2, MidpointRounding.AwayFromZero));

            details.Add(new OrderDetail(
                0, 0, line.Item.Id, line.Item.Name, line.Quantity,
                line.Item.Price, discount, net));
        }

        decimal subtotal = decimal.Round(details.Sum(detail => detail.Subtotal), 2, MidpointRounding.AwayFromZero);
        decimal tax = decimal.Round(subtotal * _settings.TaxRate, 2, MidpointRounding.AwayFromZero);

        return new OrderQuote(details, subtotal, tax, decimal.Round(subtotal + tax, 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Indica si una cita cae fuera del horario normal: a partir de
    /// <see cref="AppSettings.AfterHoursStartTime"/> o en fin de semana (si está habilitado).
    /// </summary>
    /// <param name="scheduledAt">Fecha y hora de la cita.</param>
    /// <returns>Verdadero si aplica el recargo por horario.</returns>
    public bool IsAfterHours(DateTime scheduledAt)
    {
        if (_settings.WeekendCountsAsAfterHours
            && scheduledAt.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return true;
        }

        return ScheduleValidator.TryParseTime(_settings.AfterHoursStartTime, out TimeOnly start)
            && TimeOnly.FromDateTime(scheduledAt) >= start;
    }

    /// <summary>Agrupa las líneas por artículo sumando cantidades y conservando el orden de captura.</summary>
    /// <param name="lines">Líneas originales (puede ser null).</param>
    /// <returns>Líneas sin artículos repetidos.</returns>
    public static List<QuoteLine> MergeDuplicates(IEnumerable<QuoteLine>? lines)
        => (lines ?? Enumerable.Empty<QuoteLine>())
            .GroupBy(line => line.Item.Id)
            .Select(group => group.First() with { Quantity = group.Sum(line => line.Quantity) })
            .ToList();
}
