using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Services.Json;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias de lectura y escritura de appsettings.json.</summary>
[TestClass]
public sealed class JsonSettingsServiceTests
{
    /// <summary>Guardar y cargar conserva todos los parámetros operativos.</summary>
    [TestMethod]
    public void SaveAndLoad_RoundTrip_PreservesSettings()
    {
        string directory = Path.Combine(Path.GetTempPath(), "vetcare-tests-" + Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, "appsettings.json");
        var service = new JsonSettingsService();

        try
        {
            service.Save(new Domain.AppSettings
            {
                BusinessName = "Vet Test",
                TaxRate = 0.12m,
                OpenTime = "09:00",
                CloseTime = "18:00",
                Currency = "USD",
                Language = "en",
                ConnectionString = "Server=test;Database=Test;",
                ExpressSurchargePercent = 30,
                VolumeDiscountThreshold = 4
            }, path);

            var loaded = service.Load(path);

            Assert.AreEqual("Vet Test", loaded.BusinessName);
            Assert.AreEqual(0.12m, loaded.TaxRate);
            Assert.AreEqual("USD", loaded.Currency);
            Assert.AreEqual("en", loaded.Language);
            Assert.AreEqual(30, loaded.ExpressSurchargePercent);
            Assert.AreEqual(4, loaded.VolumeDiscountThreshold);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    /// <summary>Un archivo inexistente devuelve una configuración segura por defecto.</summary>
    [TestMethod]
    public void Load_MissingFile_ReturnsDefaults()
    {
        var settings = new JsonSettingsService().Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));

        Assert.IsNotNull(settings);
        Assert.AreEqual("es", settings.Language);
        Assert.IsTrue(settings.TaxRate > 0m);
    }
}
