using VetCare.Domain;

namespace VetCare.Domain.Pricing;

/// <summary>Cobra el precio de catálogo sin recargo ni descuento propio.</summary>
public sealed class StandardServiceCharge : ServiceCharge
{
    /// <summary>Inicializa la estrategia estándar.</summary>
    /// <param name="item">Artículo de catálogo.</param>
    /// <param name="quantity">Cantidad aplicada.</param>
    /// <param name="settings">Configuración operativa.</param>
    public StandardServiceCharge(CatalogItem item, int quantity, AppSettings settings)
        : base(item, quantity, settings)
    {
    }

    /// <inheritdoc />
    public override decimal Calculate(CustomerContext context) => ApplyGlobalRules(BaseAmount, context);
}
