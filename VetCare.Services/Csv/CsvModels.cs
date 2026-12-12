using VetCare.Domain;

namespace VetCare.Services.Csv;

/// <summary>Error de auditoría detectado en una línea del archivo CSV.</summary>
/// <param name="LineNumber">Número de línea del archivo (encabezado = 1).</param>
/// <param name="Message">Motivo del rechazo.</param>
/// <param name="RawContent">Contenido original para depuración.</param>
public sealed record CsvImportError(int LineNumber, string Message, string RawContent);

/// <summary>Resultado completo de la importación: datos válidos y bitácora.</summary>
/// <param name="Upserts">Registros válidos a sincronizar.</param>
/// <param name="Errors">Errores por número de línea.</param>
/// <param name="ProcessedLines">Total de líneas leídas.</param>
/// <param name="DuplicateCodesInFile">Códigos repetidos dentro del propio archivo.</param>
public sealed record CsvImportResult(
    IReadOnlyList<CatalogUpsert> Upserts,
    IReadOnlyList<CsvImportError> Errors,
    int ProcessedLines,
    int DuplicateCodesInFile)
{
    /// <summary>Indica si hubo al menos una línea rechazada.</summary>
    public bool HasErrors => Errors.Count > 0;

    /// <summary>
    /// Advertencias de líneas que sí se importan pero con un valor supuesto
    /// (por ejemplo, un tipo de servicio desconocido que se toma como Estándar).
    /// </summary>
    public IReadOnlyList<CsvImportError> Warnings { get; init; } = Array.Empty<CsvImportError>();
}
