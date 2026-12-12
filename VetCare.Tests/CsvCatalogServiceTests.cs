using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Csv;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias de sanitización, auditoría y reconciliación CSV.</summary>
[TestClass]
public sealed class CsvCatalogServiceTests
{
    /// <summary>El analizador respeta comas dentro de comillas.</summary>
    [TestMethod]
    public void ParseLine_QuotedComma_KeepsSingleField()
    {
        string[] fields = CsvLineParser.ParseLine("SERV-2,\"Consulta, urgencia\",Consulta,750.00,Express,1");

        Assert.AreEqual(6, fields.Length);
        Assert.AreEqual("Consulta, urgencia", fields[1]);
    }

    /// <summary>Un tipo desconocido se importa como Estándar y deja advertencia, no error.</summary>
    [TestMethod]
    public void Import_UnknownKind_ImportsWithWarning()
    {
        const string csv = """
            Codigo,Nombre,Categoria,Precio,Tipo,Activo
            SERV-9,Servicio raro,Consulta,10.00,Premium,1
            SERV-8,Servicio ok,Consulta,10.00,Warranty,1
            """;

        CsvImportResult result = new CsvCatalogService().Import(new StringReader(csv), new HashSet<string>());

        Assert.AreEqual(2, result.Upserts.Count);
        Assert.AreEqual(0, result.Errors.Count);
        Assert.AreEqual(1, result.Warnings.Count);
        Assert.AreEqual(2, result.Warnings[0].LineNumber);
        Assert.AreEqual("Csv.UnknownKind", result.Warnings[0].Message);
        Assert.AreEqual(ServiceKind.Garantia, result.Upserts.Single(u => u.Item.Code == "SERV-8").Item.Kind);
    }

    /// <summary>Los errores se reportan como claves de recurso traducibles.</summary>
    [TestMethod]
    public void Import_Errors_UseLocalizableKeys()
    {
        const string csv = "BAD-1,Precio malo,Insumos,abc,Estandar,1";
        CsvImportResult result = new CsvCatalogService().Import(new StringReader(csv), new HashSet<string>());

        Assert.AreEqual("Csv.InvalidPrice", result.Errors.Single().Message);
        var localizer = new VetCare.Services.Localization.LocalizationService("en");
        Assert.AreEqual("Price must be a non-negative decimal number.", localizer.T(result.Errors.Single().Message));
    }

    /// <summary>Los caracteres de control se eliminan y los espacios se normalizan.</summary>
    [TestMethod]
    public void Sanitize_ControlCharactersAndSpaces_AreNormalized()
    {
        Assert.AreEqual("AB C", CsvSanitizer.Sanitize("A\u0007B   C"));
    }

    /// <summary>Filas corruptas generan errores numerados pero no detienen la importación.</summary>
    [TestMethod]
    public void Import_MixedFile_AuditsErrorsAndReconcilesDuplicates()
    {
        const string csv = """
            Codigo,Nombre,Categoria,Precio,Tipo,Activo
            SERV-1,Consulta,Consulta,100.00,Estandar,1
            SERV-1,Consulta actualizada,Consulta,120.00,Estandar,1
            NEW-1,Insumo,Insumos,10.50,Express,1
            BAD-1,Precio malo,Insumos,abc,Estandar,1
            ,Nombre sin codigo,Insumos,5.00,Estandar,1
            SHORT,Fila corta,Insumos
            """;

        using var reader = new StringReader(csv);
        var importer = new CsvCatalogService();
        CsvImportResult result = importer.Import(reader, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SERV-1" });

        Assert.AreEqual(3, result.Errors.Count);
        Assert.AreEqual(1, result.DuplicateCodesInFile);
        Assert.AreEqual(2, result.Upserts.Count);

        CatalogUpsert existing = result.Upserts.Single(upsert => upsert.Item.Code == "SERV-1");
        Assert.AreEqual(CatalogChangeAction.Update, existing.Action);
        Assert.AreEqual(120m, existing.Item.Price);

        CatalogUpsert inserted = result.Upserts.Single(upsert => upsert.Item.Code == "NEW-1");
        Assert.AreEqual(CatalogChangeAction.Insert, inserted.Action);
        Assert.AreEqual(ServiceKind.Express, inserted.Item.Kind);

        CollectionAssert.AreEqual(new[] { 5, 6, 7 }, result.Errors.Select(error => error.LineNumber).ToArray());
    }

    /// <summary>Precios con separador de miles en comillas se interpretan con cultura invariante.</summary>
    [TestMethod]
    public void Import_ThousandsSeparator_ParsesWithInvariantCulture()
    {
        using var reader = new StringReader("Codigo,Nombre,Categoria,Precio,Tipo,Activo\nSERV-9,\"Vacuna, completa\",Vacunas,\"1,299.50\",Estandar,1");
        CsvImportResult result = new CsvCatalogService().Import(reader, new HashSet<string>(StringComparer.OrdinalIgnoreCase));

        Assert.AreEqual(0, result.Errors.Count);
        Assert.AreEqual(1299.50m, result.Upserts[0].Item.Price);
    }
}
