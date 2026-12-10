using VetCare.Domain;
using VetCare.Services.Json;
using VetCare.Services.Localization;

namespace VetCare.UI;

/// <summary>Punto de entrada de la aplicación de escritorio.</summary>
internal static class Program
{
    /// <summary>
    /// Inicia WinForms, instala los manejadores globales de errores y carga la
    /// configuración del usuario antes de mostrar el formulario principal.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        string settingsDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "VetCareManager");
        Directory.CreateDirectory(settingsDirectory);
        string settingsPath = Path.Combine(settingsDirectory, "appsettings.json");

        // En el primer arranque, copia el archivo de valores iniciales desde la carpeta de instalación.
        // Program Files es de sólo lectura para usuarios estándar; por eso la copia editable vive en %AppData%.
        if (!File.Exists(settingsPath))
        {
            string packagedSettings = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(packagedSettings))
            {
                File.Copy(packagedSettings, settingsPath, overwrite: false);
            }
        }

        var settingsService = new JsonSettingsService();
        AppSettings settings = settingsService.Load(settingsPath);
        var messages = new LocalizationService(settings.Language);

        // Red de seguridad: cualquier excepción no controlada en el hilo de UI se
        // muestra al usuario sin cerrar la aplicación.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpected(messages, e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception exception)
            {
                ShowUnexpected(messages, exception);
            }
        };

        Application.Run(new MainForm(settingsService, settings, settingsPath));
    }

    /// <summary>Muestra un mensaje traducido para un error no previsto.</summary>
    /// <param name="messages">Proveedor de idioma.</param>
    /// <param name="exception">Excepción capturada.</param>
    private static void ShowUnexpected(LocalizationService messages, Exception exception)
    {
        string text = exception is BusinessRuleException rule
            ? messages.T(rule.ResourceKey)
            : $"{messages.T("Msg.UnexpectedError")}{Environment.NewLine}{Environment.NewLine}{exception.Message}";

        MessageBox.Show(text, "VetCareManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
