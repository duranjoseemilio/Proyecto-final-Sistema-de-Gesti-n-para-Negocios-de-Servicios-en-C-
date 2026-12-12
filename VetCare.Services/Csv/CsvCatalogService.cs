using System.Globalization;
using System.Text;
using VetCare.Domain;

namespace VetCare.Services.Csv;

/// <summary>
/// Algoritmo de auditoría, sanitización y reconciliación CSV → SQL Server.
/// Recorre línea por línea sin detenerse ante filas corruptas, lleva una
/// bitácora numerada y decide inserts vs. updates con un HashSet en memoria.
/// </summary>
public sealed class CsvCatalogService
{
    /// <summary>
    /// Importa y audita un catálogo. Nunca lanza excepción por filas inválidas:
    /// cada una se registra en <see cref="CsvImportResult.Errors"/> y se continúa.
    /// </summary>
    /// <param name="reader">Lector del archivo CSV (envuelto en using por el llamador).</param>
    /// <param name="existingCodes">Códigos que ya existen en la base de datos.</param>
    /// <returns>Registros válidos, errores y estadísticas de la importación.</returns>
    public CsvImportResult Import(TextReader reader, IReadOnlySet<string> existingCodes)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(existingCodes);

        // Diccionario en memoria: la última aparición de un código gana (reconciliación).
        var upserts = new Dictionary<string, CatalogUpsert>(StringComparer.OrdinalIgnoreCase);
        var errors = new List<CsvImportError>();
        var warnings = new List<CsvImportError>();
        int lineNumber = 0;
        int duplicateCodes = 0;

        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (lineNumber == 1 && IsHeader(line))
            {
                continue;
            }

            try
            {
                string[] fields = CsvLineParser.ParseLine(line);
                if (fields.Length < 5)
                {
                    throw new FormatException("Csv.MissingColumns");
                }

                string code = CsvSanitizer.Sanitize(fields[0]).ToUpperInvariant();
                if (code.Length == 0)
                {
                    throw new FormatException("Csv.EmptyCode");
                }

                string name = CsvSanitizer.Sanitize(fields[1]);
                if (name.Length == 0)
                {
                    throw new FormatException("Csv.EmptyName");
                }

                string category = CsvSanitizer.Sanitize(fields[2]);
                if (!CsvSanitizer.TryParseDecimal(fields[3], out decimal price) || price < 0m)
                {
                    throw new FormatException("Csv.InvalidPrice");
                }

                bool kindKnown = TryParseKind(fields[4], out ServiceKind kind);
                bool isActive = ParseActive(fields.Length > 5 ? fields[5] : "1");

                // Un tipo desconocido no rechaza la fila: se asume Estándar y se deja advertencia
                // (se registra aquí, cuando ya se sabe que la fila completa es válida).
                if (!kindKnown)
                {
                    warnings.Add(new CsvImportError(lineNumber, "Csv.UnknownKind", line));
                }

                if (upserts.ContainsKey(code))
                {
                    duplicateCodes++;
                }

                CatalogChangeAction action = existingCodes.Contains(code)
                    ? CatalogChangeAction.Update
                    : CatalogChangeAction.Insert;

                var item = new CatalogItem(0, code, name, category, price, kind, isActive);
                upserts[code] = new CatalogUpsert(item, action);
            }
            catch (Exception exception) when (exception is FormatException or InvalidOperationException)
            {
                // La fila corrupta se documenta y el bucle continúa con la siguiente.
                errors.Add(new CsvImportError(lineNumber, exception.Message, line));
            }
        }

        return new CsvImportResult(upserts.Values.ToList(), errors, lineNumber, duplicateCodes)
        {
            Warnings = warnings
        };
    }

    /// <summary>Detecta la fila de encabezado para no tratarla como dato.</summary>
    /// <param name="line">Primera línea del archivo.</param>
    /// <returns>Verdadero si parece un encabezado.</returns>
    private static bool IsHeader(string line)
    {
        string normalized = CsvSanitizer.Sanitize(line).ToUpperInvariant();
        return normalized.StartsWith("CODIGO", StringComparison.Ordinal)
            || normalized.StartsWith("CODE", StringComparison.Ordinal);
    }

    /// <summary>Interpreta el tipo de servicio con tolerancia a acentos y mayúsculas.</summary>
    /// <param name="value">Campo Tipo del CSV.</param>
    /// <param name="kind">Tipo reconocido; Estándar si no se reconoce.</param>
    /// <returns>Verdadero si el texto corresponde a un tipo conocido (o está vacío).</returns>
    private static bool TryParseKind(string value, out ServiceKind kind)
    {
        string normalized = CsvSanitizer.Sanitize(value)
            .Normalize(NormalizationForm.FormD)
            .ToUpperInvariant();

        string withoutAccents = new string(normalized
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .ToArray());

        switch (withoutAccents)
        {
            case "EXPRESS":
                kind = ServiceKind.Express;
                return true;
            case "GARANTIA":
            case "WARRANTY":
                kind = ServiceKind.Garantia;
                return true;
            case "ESTANDAR":
            case "STANDARD":
            case "":
                kind = ServiceKind.Estandar;
                return true;
            default:
                kind = ServiceKind.Estandar;
                return false;
        }
    }

    /// <summary>Interpreta el campo Activo con varias convenciones comunes.</summary>
    /// <param name="value">Campo Activo del CSV.</param>
    /// <returns>Verdadero si el registro debe quedar activo.</returns>
    private static bool ParseActive(string value)
    {
        string normalized = CsvSanitizer.Sanitize(value).ToLowerInvariant();
        return normalized switch
        {
            "1" or "true" or "si" or "sí" or "activo" or "yes" => true,
            "0" or "false" or "no" or "inactivo" => false,
            _ => throw new FormatException("Csv.InvalidActive")
        };
    }
}
