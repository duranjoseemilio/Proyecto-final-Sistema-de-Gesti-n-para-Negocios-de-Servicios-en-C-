namespace VetCare.Domain;

/// <summary>
/// Configuración operativa de la clínica. Se serializa en appsettings.json y
/// alimenta los motores de precios, agenda e internacionalización.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Nombre comercial mostrado en el encabezado y en los reportes.</summary>
    public string BusinessName { get; set; } = "Clínica Veterinaria Huellas";

    /// <summary>Tasa de impuesto vigente (por ejemplo, 0.16 = 16 %).</summary>
    public decimal TaxRate { get; set; } = 0.16m;

    /// <summary>Hora de apertura en formato HH:mm.</summary>
    public string OpenTime { get; set; } = "08:00";

    /// <summary>Hora de cierre en formato HH:mm.</summary>
    public string CloseTime { get; set; } = "20:00";

    /// <summary>Duración estándar de una cita en minutos (usada por el algoritmo de agenda).</summary>
    public int AppointmentDurationMinutes { get; set; } = 60;

    /// <summary>Código de moneda usado en los reportes CSV.</summary>
    public string Currency { get; set; } = "MXN";

    /// <summary>Idioma por defecto: "es" o "en".</summary>
    public string Language { get; set; } = "es";

    /// <summary>Cadena de conexión parametrizada a Microsoft SQL Server.</summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>Recargo porcentual aplicado por servicios Express.</summary>
    public int ExpressSurchargePercent { get; set; } = 25;

    /// <summary>Recargo porcentual aplicado a citas de urgencia crítica.</summary>
    public int CriticalUrgencySurchargePercent { get; set; } = 15;

    /// <summary>Hora (HH:mm) a partir de la cual una cita se considera fuera de horario normal.</summary>
    public string AfterHoursStartTime { get; set; } = "18:00";

    /// <summary>Recargo porcentual por atención fuera de horario normal o en fin de semana.</summary>
    public int AfterHoursSurchargePercent { get; set; } = 20;

    /// <summary>Indica si sábados y domingos se cobran con el recargo por horario.</summary>
    public bool WeekendCountsAsAfterHours { get; set; } = true;

    /// <summary>Descuento porcentual de los servicios con garantía.</summary>
    public decimal WarrantyDiscountRate { get; set; } = 0.08m;

    /// <summary>Descuento porcentual por cliente con membresía.</summary>
    public decimal MembershipDiscountRate { get; set; } = 0.10m;

    /// <summary>Cantidad mínima de insumos para activar el descuento por volumen.</summary>
    public int VolumeDiscountThreshold { get; set; } = 5;

    /// <summary>Descuento porcentual por volumen de insumos.</summary>
    public decimal VolumeDiscountRate { get; set; } = 0.05m;

    /// <summary>Permite ejecutar las pruebas de integración contra SQL Server.</summary>
    public bool RunIntegrationTests { get; set; }
}
