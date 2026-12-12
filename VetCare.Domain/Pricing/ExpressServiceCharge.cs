using VetCare.Domain;

namespace VetCare.Domain.Pricing;

/// <summary>Aplica el recargo por atención rápida configurado en JSON.</summary>
public sealed class ExpressServiceCharge : ServiceCharge
{
    /// <summary>Inicializa la estrategia express.</summary>
    /// <param name="item">Artículo de catálogo.</param>
    /// <param name="quantity">Cantidad aplicada.</param>
    /// <param name="settings">Configuración operativa.</param>
    public ExpressServiceCharge(CatalogItem item, int quantity, AppSettings settings)
        : base(item, quantity, settings)
    {
    }

    /// <inheritdoc />
    public override decimal Calculate(CustomerContext context)
    {
        decimal withSurcharge = BaseAmount * (1m + (Settings.ExpressSurchargePercent / 100m));
        return ApplyGlobalRules(withSurcharge, context);
    }
}
