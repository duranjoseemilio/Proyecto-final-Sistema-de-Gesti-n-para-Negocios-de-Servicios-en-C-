using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Csv;

namespace VetCare.Tests;

/// <summary>Pruebas de integración de lectura/escritura de archivos CSV reales.</summary>
[TestClass]
[TestCategory("Integration")]
public sealed class CsvFileIntegrationTests
{
    /// <summary>El archivo de ejemplo se audita línea por línea sin detenerse ante filas malas.</summary>
    [TestMethod]
    public void Import_SampleFile_AuditsAndReconciles()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "samples", "catalogo.csv");
        Assert.IsTrue(File.Exists(path), "No se encontró samples/catalogo.csv en el directorio de salida.");

        using var reader = new StreamReader(path, System.Text.Encoding.UTF8);
        CsvImportResult result = new CsvCatalogService().Import(
            reader, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SERV-001" });

        Assert.IsTrue(result.ProcessedLines >= 10);
        Assert.AreEqual(3, result.Errors.Count);
        Assert.AreEqual(2, result.DuplicateCodesInFile);
        Assert.AreEqual(95.50m, result.Upserts.Single(u => u.Item.Code == "INSU-004").Item.Price);
        Assert.AreEqual(1299.50m, result.Upserts.Single(u => u.Item.Code == "SERV-006").Item.Price);
    }

    /// <summary>La exportación genera un CSV con encabezado y filas escapadas.</summary>
    [TestMethod]
    public void Export_ClosedOrders_WritesHeaderAndRows()
    {
        var orders = new[]
        {
            new OrderSummary(1, "SO-20261126-001", DateTime.Today, DateTime.Today,
                "María, López", "Luna", "Dra. Ruiz", ServiceStatus.Finalizada,
                OrderUrgency.Normal, "Chequeo, general", 1, 450m, 72m, 522m)
        };

        using var writer = new StringWriter();
        int exported = new CsvExportService().ExportClosedOrders(orders, writer, "MXN");
        string csv = writer.ToString();

        Assert.AreEqual(1, exported);
        // El encabezado debe ser exacto (sin espacios sobrantes como el antiguo " Tecnico").
        string header = csv.Split(Environment.NewLine)[0];
        Assert.AreEqual(CsvExportService.ClosedOrdersHeader, header);
        Assert.IsFalse(header.Contains(", ", StringComparison.Ordinal));
        StringAssert.Contains(csv, "\"María, López\"");
        StringAssert.Contains(csv, "SO-20261126-001");
    }
}
