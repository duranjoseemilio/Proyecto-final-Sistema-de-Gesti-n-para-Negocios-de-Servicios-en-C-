using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace VetCare.Services.Csv;

/// <summary>Analizador de líneas CSV con soporte de comillas y comas escapadas.</summary>
public static class CsvLineParser
{
    /// <summary>Convierte una línea CSV en campos, respetando comillas dobles.</summary>
    /// <param name="line">Línea sin el salto de final.</param>
    /// <returns>Arreglo de campos ya saneados superficialmente.</returns>
    public static string[] ParseLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char character = line[i];
            if (inQuotes)
            {
                if (character == '"')
                {
                    // Un par de comillas dentro de un campo citado representa una comilla literal.
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(character);
                }
            }
            else if (character == '"' && current.ToString().Trim().Length == 0)
            {
                current.Clear();
                inQuotes = true;
            }
            else if (character == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(character);
            }
        }

        fields.Add(current.ToString());
        return fields.ToArray();
    }
}

/// <summary>Limpieza de caracteres inválidos antes de validar o persistir.</summary>
public static class CsvSanitizer
{
    /// <summary>
    /// Elimina caracteres de control (salvo tabuladores), colapsa espacios en
    /// blanco y recorta los extremos del campo.
    /// </summary>
    /// <param name="value">Valor original leído del CSV.</param>
    /// <returns>Campo limpio y normalizado.</returns>
    public static string Sanitize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        foreach (char character in value)
        {
            if (char.IsControl(character) && character != '\t')
            {
                continue;
            }

            builder.Append(character);
        }

        return Regex.Replace(builder.ToString(), @"\s+", " ").Trim();
    }

    /// <summary>Convierte un texto a decimal usando siempre cultura invariante.</summary>
    /// <param name="value">Texto a convertir.</param>
    /// <param name="result">Valor convertido.</param>
    /// <returns>Verdadero si la conversión fue exitosa.</returns>
    public static bool TryParseDecimal(string value, out decimal result)
        => decimal.TryParse(Sanitize(value), NumberStyles.Number, CultureInfo.InvariantCulture, out result);
}
