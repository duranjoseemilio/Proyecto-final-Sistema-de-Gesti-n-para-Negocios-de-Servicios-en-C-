using System.Text.Json;
using VetCare.Domain;

namespace VetCare.Services.Json;

/// <summary>Lectura y escritura de la configuración operativa en appsettings.json.</summary>
public sealed class JsonSettingsService
{
    /// <summary>Opciones de serialización: JSON indentado y nombres sin distinción de mayúsculas.</summary>
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Carga la configuración desde la ruta indicada. Si el archivo no existe o
    /// está dañado, devuelve valores seguros para que la aplicación pueda arrancar.
    /// </summary>
    /// <param name="path">Ruta absoluta del archivo JSON.</param>
    /// <returns>Configuración cargada o valores por defecto.</returns>
    public AppSettings Load(string path)
    {
        if (!File.Exists(path))
        {
            return new AppSettings();
        }

        try
        {
            using var stream = File.OpenRead(path);
            return JsonSerializer.Deserialize<AppSettings>(stream, SerializerOptions) ?? new AppSettings();
        }
        catch (JsonException)
        {
            return new AppSettings();
        }
    }

    /// <summary>
    /// Crea una copia independiente de la configuración (serializa y deserializa),
    /// útil para editar valores sin alterar la configuración vigente hasta validarlos.
    /// </summary>
    /// <param name="settings">Configuración original.</param>
    /// <returns>Copia profunda.</returns>
    public AppSettings Clone(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        string json = JsonSerializer.Serialize(settings, SerializerOptions);
        return JsonSerializer.Deserialize<AppSettings>(json, SerializerOptions) ?? new AppSettings();
    }

    /// <summary>Guarda la configuración, creando el directorio si es necesario.</summary>
    /// <param name="settings">Configuración a persistir.</param>
    /// <param name="path">Ruta absoluta del archivo JSON.</param>
    public void Save(AppSettings settings, string path)
    {
        ArgumentNullException.ThrowIfNull(settings);

        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var stream = File.Create(path);
        JsonSerializer.Serialize(stream, settings, SerializerOptions);
    }
}
