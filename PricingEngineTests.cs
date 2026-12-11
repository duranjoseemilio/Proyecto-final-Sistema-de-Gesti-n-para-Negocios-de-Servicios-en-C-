using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Pricing;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias del motor polimórfico y descuentos escalonados.</summary>
[TestClass]
public sealed class PricingEngineTests
{
    /// <summary>Crea una configuración de prueba con valores conocidos.</summary>
    private static AppSettings CreateSettings() => new()
    {
        TaxRate = 0.16m,
        ExpressSurchargePercent = 25,
        CriticalUrgencySurchargePercent = 15,
        WarrantyDiscountRate = 0.08m,
        MembershipDiscountRate = 0.10m,
        VolumeDiscountThreshold = 5,
        VolumeDiscountRate = 0.05m
    };

    /// <summary>Crea un artículo de catálogo de prueba.</summary>
    private static CatalogItem Item(decimal price, ServiceKind kind = ServiceKind.Estandar)
        => new(1, "TEST-1", "Servicio de prueba", "Pruebas", price, kind, true);

    /// <summary>Una línea estándar calcula impuesto sobre el precio de catálogo.</summary>
    [TestMethod]
    public void Calculate_StandardService_AppliesTaxOnly()
    {
        var engine = new PricingEngine(CreateSettings());
        OrderQuote quote = engine.Calculate(
            new[] { new QuoteLine(Item(100m), 1) }, isMember: false, OrderUrgency.Normal);

        Assert.AreEqual(100m, quote.Subtotal);
        Assert.AreEqual(16m, quote.Tax);
        Assert.AreEqual(116m, quote.Total);
    }

    /// <summary>Express aplica el recargo configurado antes del impuesto.</summary>
    [TestMethod]
    public void Calculate_ExpressService_AppliesSurcharge()
    {
        var engine = new PricingEngine(CreateSettings());
        OrderQuote quote = engine.Calculate(
            new[] { new QuoteLine(Item(100m, ServiceKind.Express), 1) }, false, OrderUrgency.Normal);

        Assert.AreEqual(125m, quote.Subtotal);
        Assert.AreEqual(20m, quote.Tax);
        Assert.AreEqual(145m, quote.Total);
    }

    /// <summary>Garantía aplica su propio descuento antes de los descuentos globales.</summary>
    [TestMethod]
    public void Calculate_WarrantyService_AppliesWarrantyDiscount()
    {
        var engine = new PricingEngine(CreateSettings());
        OrderQuote quote = engine.Calculate(
            new[] { new QuoteLine(Item(100m, ServiceKind.Garantia), 1) }, false, OrderUrgency.Normal);

        Assert.AreEqual(92m, quote.Subtotal);
        Assert.AreEqual(106.72m, quote.Total);
    }

    /// <summary>La membresía se aplica como descuento escalonado y se refleja en la línea.</summary>
    [TestMethod]
    public void Calculate_MemberDiscount_IsReflectedInDetail()
    {
        var engine = new PricingEngine(CreateSettings());
        OrderQuote quote = engine.Calculate(
            new[] { new QuoteLine(Item(100m), 1) }, isMember: true, OrderUrgency.Normal);

        Assert.AreEqual(90m, quote.Subtotal);
        Assert.AreEqual(10m, quote.Details[0].Discount);
        Assert.AreEqual(104.40m, quote.Total);
    }

    /// <summary>Volumen, urgencia crítica y membresía se combinan en orden.</summary>
    [TestMethod]
    public void Calculate_TieredDiscountsAndCriticalUrgency_AreCombined()
    {
        var engine = new PricingEngine(CreateSettings());
        OrderQuote quote = engine.Calculate(
            new[] { new QuoteLine(Item(100m), 5) }, isMember: true, OrderUrgency.Critica);

        // 500 * 1.15 (crítica) * 0.95 (volumen) * 0.90 (membresía) = 491.625 -> 491.63
        Assert.AreEqual(491.63m, quote.Subtotal);
        Assert.AreEqual(78.66m, quote.Tax);
        Assert.AreEqual(570.29m, quote.Total);
    }

    /// <summary>Una cantidad inválida se rechaza en la jerarquía de precios.</summary>
    [TestMethod]
    public void Calculate_QuantityZero_Throws()
    {
        var engine = new PricingEngine(CreateSettings());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            engine.Calculate(new[] { new QuoteLine(Item(100m), 0) }, false, OrderUrgency.Normal));
    }
}
