using VetCare.Domain;

namespace VetCare.Domain.Pricing;

/// <summary>Aplica el descuento de los servicios cubiertos por garantía.</summary>
public sealed class WarrantyServiceCharge : ServiceCharge
{
    /// <summary>Inicializa la estrategia con garantía.</summary>
    /// <param name="item">Artículo de catálogo.</param>
    /// <param name="quantity">Cantidad aplicada.</param>
    /// <param name="settings">Configuración operativa.</param>
    public WarrantyServiceCharge(CatalogItem item, int quantity, AppSettings settings)
        : base(item, quantity, settings)
    {
    }

    /// <summary>Un servicio en garantía no paga recargo por horario: la clínica absorbe el costo.</summary>
    protected override bool AppliesAfterHoursSurcharge => false;

    /// <inheritdoc />
    public override decimal Calculate(CustomerContext context)
    {
        decimal withDiscount = BaseAmount * (1m - Settings.WarrantyDiscountRate);
        return ApplyGlobalRules(withDiscount, context);
    }
}
