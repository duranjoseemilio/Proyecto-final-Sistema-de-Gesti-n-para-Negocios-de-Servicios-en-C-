using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Pricing;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias del recargo por horario y de la fusión de artículos repetidos.</summary>
[TestClass]
public sealed class AfterHoursPricingTests
{
    // Lunes 7 de diciembre de 2026.
    /// <summary>Lunes a las 10:00 (horario normal).</summary>
    private static readonly DateTime MondayMorning = new(2026, 12, 7, 10, 0, 0);
    /// <summary>Lunes a las 19:00 (después del inicio del horario nocturno).</summary>
    private static readonly DateTime MondayNight = new(2026, 12, 7, 19, 0, 0);
    /// <summary>Sábado a las 10:00 (fin de semana).</summary>
    private static readonly DateTime SaturdayMorning = new(2026, 12, 12, 10, 0, 0);

    /// <summary>Crea una configuración de prueba con valores conocidos.</summary>
    private static AppSettings CreateSettings() => new()
    {
        TaxRate = 0.16m,
        ExpressSurchargePercent = 25,
        CriticalUrgencySurchargePercent = 15,
        AfterHoursStartTime = "18:00",
        AfterHoursSurchargePercent = 20,
        WeekendCountsAsAfterHours = true,
        WarrantyDiscountRate = 0.08m,
        MembershipDiscountRate = 0.10m,
        VolumeDiscountThreshold = 5,
        VolumeDiscountRate = 0.05m
    };

    /// <summary>Crea un artículo de catálogo de prueba.</summary>
    private static CatalogItem Item(int id, decimal price, ServiceKind kind = ServiceKind.Estandar)
        => new(id, $"TEST-{id}", $"Artículo {id}", "Pruebas", price, kind, true);

    /// <summary>En horario normal no se aplica recargo.</summary>
    [TestMethod]
    public void Calculate_RegularHours_NoSurcharge()
    {
        OrderQuote quote = new PricingEngine(CreateSettings())
            .Calculate(new[] { new QuoteLine(Item(1, 100m), 1) }, false, OrderUrgency.Normal, MondayMorning);

        Assert.AreEqual(100m, quote.Subtotal);
    }

    /// <summary>Una cita nocturna aplica el recargo por horario.</summary>
    [TestMethod]
    public void Calculate_AfterHours_AppliesSurcharge()
    {
        OrderQuote quote = new PricingEngine(CreateSettings())
            .Calculate(new[] { new QuoteLine(Item(1, 100m), 1) }, false, OrderUrgency.Normal, MondayNight);

        Assert.AreEqual(120m, quote.Subtotal);
        Assert.AreEqual(139.20m, quote.Total);
    }

    /// <summary>El fin de semana cuenta como fuera de horario cuando está habilitado.</summary>
    [TestMethod]
    public void Calculate_Weekend_AppliesSurchargeOnlyWhenEnabled()
    {
        AppSettings settings = CreateSettings();
        var line = new[] { new QuoteLine(Item(1, 100m), 1) };

        Assert.AreEqual(120m, new PricingEngine(settings).Calculate(line, false, OrderUrgency.Normal, SaturdayMorning).Subtotal);

        settings.WeekendCountsAsAfterHours = false;
        Assert.AreEqual(100m, new PricingEngine(settings).Calculate(line, false, OrderUrgency.Normal, SaturdayMorning).Subtotal);
    }

    /// <summary>Polimorfismo: la garantía no paga recargo por horario, el express sí (sobre su propio recargo).</summary>
    [TestMethod]
    public void Calculate_AfterHours_IsPolymorphicByServiceKind()
    {
        var engine = new PricingEngine(CreateSettings());

        OrderQuote warranty = engine.Calculate(
            new[] { new QuoteLine(Item(1, 100m, ServiceKind.Garantia), 1) }, false, OrderUrgency.Normal, MondayNight);
        OrderQuote express = engine.Calculate(
            new[] { new QuoteLine(Item(2, 100m, ServiceKind.Express), 1) }, false, OrderUrgency.Normal, MondayNight);

        Assert.AreEqual(92m, warranty.Subtotal);   // 100 * 0.92, sin recargo nocturno
        Assert.AreEqual(150m, express.Subtotal);   // 100 * 1.25 * 1.20
    }

    /// <summary>Todas las reglas se combinan en el orden documentado.</summary>
    [TestMethod]
    public void Calculate_AllRulesCombined_InDocumentedOrder()
    {
        OrderQuote quote = new PricingEngine(CreateSettings()).Calculate(
            new[] { new QuoteLine(Item(1, 100m), 5) }, isMember: true, OrderUrgency.Critica, MondayNight);

        // 500 * 1.15 (crítica) * 1.20 (horario) * 0.95 (volumen) * 0.90 (membresía) = 589.95
        Assert.AreEqual(589.95m, quote.Subtotal);
    }

    /// <summary>El mismo artículo capturado dos veces se fusiona en una sola línea.</summary>
    [TestMethod]
    public void Calculate_SameItemTwice_IsMergedIntoOneLine()
    {
        CatalogItem item = Item(1, 10m);
        OrderQuote quote = new PricingEngine(CreateSettings()).Calculate(
            new[] { new QuoteLine(item, 2), new QuoteLine(Item(2, 5m), 1), new QuoteLine(item, 3) },
            false, OrderUrgency.Normal);

        Assert.AreEqual(2, quote.Details.Count);
        Assert.AreEqual(5, quote.Details[0].Quantity);
        Assert.AreEqual(1, quote.Details[0].CatalogItemId);
    }

    /// <summary>El horario nocturno empieza exactamente a la hora configurada.</summary>
    [TestMethod]
    public void IsAfterHours_Boundary_StartsExactlyAtConfiguredTime()
    {
        var engine = new PricingEngine(CreateSettings());
        Assert.IsFalse(engine.IsAfterHours(new DateTime(2026, 12, 7, 17, 59, 0)));
        Assert.IsTrue(engine.IsAfterHours(new DateTime(2026, 12, 7, 18, 0, 0)));
    }
}
