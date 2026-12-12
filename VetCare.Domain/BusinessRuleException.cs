namespace VetCare.Domain;

/// <summary>
/// Excepción de regla de negocio. Su <see cref="ResourceKey"/> es una clave de
/// internacionalización para que la interfaz muestre el mensaje traducido.
/// </summary>
public class BusinessRuleException : InvalidOperationException
{
    /// <summary>Crea la excepción con la clave del mensaje localizado.</summary>
    /// <param name="resourceKey">Clave del recurso de idioma (por ejemplo "Msg.Overlap").</param>
    public BusinessRuleException(string resourceKey)
        : base(resourceKey)
    {
        ResourceKey = resourceKey;
    }

    /// <summary>Clave del recurso de idioma que describe el problema.</summary>
    public string ResourceKey { get; }
}

/// <summary>Se lanza cuando la cita propuesta se traslapa con otra del mismo técnico.</summary>
public sealed class ScheduleConflictException : BusinessRuleException
{
    /// <summary>Crea la excepción de traslape de agenda.</summary>
    public ScheduleConflictException()
        : base("Msg.Overlap")
    {
    }
}
