using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Json;

namespace VetCare.Tests;

/// <summary>Habilita las pruebas de integración sólo cuando hay una BD real configurada.</summary>
internal static class IntegrationTestConfiguration
{
    /// <summary>
    /// Devuelve la cadena de conexión si RunIntegrationTests=true en appsettings.json
    /// o si se define la variable de entorno VETCARE_TEST_CONNECTION.
    /// </summary>
    /// <returns>Cadena de conexión, o null cuando las pruebas deben omitirse.</returns>
    public static string? GetConnectionString()
    {
        string? environmentValue = Environment.GetEnvironmentVariable("VETCARE_TEST_CONNECTION");
        if (!string.IsNullOrWhiteSpace(environmentValue))
        {
            return environmentValue;
        }

        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        AppSettings settings = new JsonSettingsService().Load(path);
        return settings.RunIntegrationTests ? settings.ConnectionString : null;
    }

    /// <summary>Marca la prueba como inconclusa cuando no hay SQL Server disponible.</summary>
    /// <param name="connectionString">Cadena obtenida de la configuración.</param>
    public static void SkipWhenMissing(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Assert.Inconclusive(
                "Prueba de integración omitida. Active RunIntegrationTests en appsettings.json " +
                "o defina la variable de entorno VETCARE_TEST_CONNECTION.");
        }
    }
}
