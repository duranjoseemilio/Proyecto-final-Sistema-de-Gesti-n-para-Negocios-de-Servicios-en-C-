using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Localization;

namespace VetCare.Tests;

/// <summary>Pruebas del cambio de idioma dinámico y de los textos de enum.</summary>
[TestClass]
public sealed class LocalizationServiceTests
{
    /// <summary>
    /// Cada clave tiene texto en ambos idiomas y el mismo número de marcadores {n},
    /// para que ningún mensaje quede vacío o sin traducir al cambiar de idioma.
    /// </summary>
    [TestMethod]
    public void AllKeys_HaveBothLanguagesWithSamePlaceholders()
    {
        foreach (string key in LocalizationService.Keys)
        {
            (string Es, string En) texts = LocalizationService.GetTexts(key)!.Value;
            Assert.IsFalse(string.IsNullOrWhiteSpace(texts.Es), $"Falta español en {key}");
            Assert.IsFalse(string.IsNullOrWhiteSpace(texts.En), $"Falta inglés en {key}");

            int esArgs = System.Text.RegularExpressions.Regex.Matches(texts.Es, @"\{\d+\}").Count;
            int enArgs = System.Text.RegularExpressions.Regex.Matches(texts.En, @"\{\d+\}").Count;
            Assert.AreEqual(esArgs, enArgs, $"Marcadores distintos en {key}");
        }
    }

    /// <summary>Las claves usadas por validaciones, CSV y diálogos existen en el diccionario.</summary>
    [TestMethod]
    [DataRow("Col.PetName")]
    [DataRow("Col.BirthDate")]
    [DataRow("Dlg.CsvFilter")]
    [DataRow("Csv.InvalidPrice")]
    [DataRow("Csv.UnknownKind")]
    [DataRow("Msg.OutOfHours")]
    [DataRow("Msg.InvalidTransition")]
    [DataRow("Val.OpenBeforeClose")]
    public void RequiredKeys_Exist(string key)
        => Assert.IsNotNull(LocalizationService.GetTexts(key), key);

    /// <summary>El cambio de idioma actualiza textos y notifica a la interfaz.</summary>
    [TestMethod]
    public void SetLanguage_NotifiesAndTranslatesImmediately()
    {
        var localizer = new LocalizationService("es");
        int notifications = 0;
        localizer.LanguageChanged += (_, _) => notifications++;

        Assert.AreEqual("Guardar cliente", localizer.T("Btn.SaveClient"));

        localizer.SetLanguage("en");

        Assert.AreEqual(1, notifications);
        Assert.AreEqual("Save client", localizer.T("Btn.SaveClient"));
        Assert.AreEqual("en", localizer.Language);
    }

    /// <summary>Los estatus y urgencias se muestran traducidos en tablas y diálogos.</summary>
    [TestMethod]
    public void Display_EnumValues_AreLocalized()
    {
        var localizer = new LocalizationService("es");
        Assert.AreEqual("Finalizada", localizer.Display(ServiceStatus.Finalizada));
        Assert.AreEqual("Crítica", localizer.Display(OrderUrgency.Critica));

        localizer.SetLanguage("en");
        Assert.AreEqual("Completed", localizer.Display(ServiceStatus.Finalizada));
        Assert.AreEqual("Critical", localizer.Display(OrderUrgency.Critica));
    }

    /// <summary>Una clave inexistente se devuelve tal cual para detectar omisiones.</summary>
    [TestMethod]
    public void T_UnknownKey_ReturnsKey()
    {
        Assert.AreEqual("No.Existe", new LocalizationService("es").T("No.Existe"));
    }
}
