using VetCare.Domain;

namespace VetCare.Services.Validation;

/// <summary>
/// Validaciones de negocio desacopladas de los formularios. Devuelve claves de
/// recursos de internacionalización para que la UI muestre el mensaje traducido.
/// </summary>
public static class BusinessValidator
{
    /// <summary>Valida los campos obligatorios de un cliente.</summary>
    /// <param name="client">Cliente a validar.</param>
    /// <returns>Claves de error; vacío cuando todo es válido.</returns>
    public static IReadOnlyList<string> ValidateClient(Client client)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(client.Name))
        {
            errors.Add("Val.ClientNameRequired");
        }

        if (!string.IsNullOrWhiteSpace(client.Email) && !client.Email.Contains('@'))
        {
            errors.Add("Val.InvalidEmail");
        }

        if (!string.IsNullOrWhiteSpace(client.Phone) && client.Phone.Length < 7)
        {
            errors.Add("Val.InvalidPhone");
        }

        return errors;
    }

    /// <summary>Valida los campos obligatorios de una mascota.</summary>
    /// <param name="pet">Mascota a validar.</param>
    /// <returns>Claves de error; vacío cuando todo es válido.</returns>
    public static IReadOnlyList<string> ValidatePet(Pet pet)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(pet.Name))
        {
            errors.Add("Val.PetNameRequired");
        }

        if (pet.ClientId <= 0)
        {
            errors.Add("Val.OrderNeedsClient");
        }

        return errors;
    }

    /// <summary>
    /// Valida los parámetros del panel de configuración antes de guardarlos en JSON:
    /// nombre, horario HH:mm con apertura anterior al cierre, tasas entre 0 y 1,
    /// porcentajes no negativos, duración de cita y cadena de conexión.
    /// </summary>
    /// <param name="settings">Configuración candidata.</param>
    /// <returns>Claves de error; vacío cuando todo es válido.</returns>
    public static IReadOnlyList<string> ValidateSettings(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(settings.BusinessName))
        {
            errors.Add("Val.BusinessNameRequired");
        }

        bool openOk = Scheduling.ScheduleValidator.TryParseTime(settings.OpenTime, out TimeOnly open);
        bool closeOk = Scheduling.ScheduleValidator.TryParseTime(settings.CloseTime, out TimeOnly close);
        if (!openOk || !closeOk)
        {
            errors.Add("Val.InvalidTimeFormat");
        }
        else if (open >= close)
        {
            errors.Add("Val.OpenBeforeClose");
        }

        if (settings.TaxRate is < 0m or > 1m
            || settings.WarrantyDiscountRate is < 0m or > 1m
            || settings.MembershipDiscountRate is < 0m or > 1m
            || settings.VolumeDiscountRate is < 0m or > 1m)
        {
            errors.Add("Val.RateOutOfRange");
        }

        if (!Scheduling.ScheduleValidator.TryParseTime(settings.AfterHoursStartTime, out _))
        {
            errors.Add("Val.InvalidAfterHours");
        }

        if (settings.ExpressSurchargePercent < 0 || settings.CriticalUrgencySurchargePercent < 0
            || settings.AfterHoursSurchargePercent < 0 || settings.VolumeDiscountThreshold < 0)
        {
            errors.Add("Val.NegativeValue");
        }

        if (settings.AppointmentDurationMinutes is < 5 or > 480)
        {
            errors.Add("Val.InvalidDuration");
        }

        if (string.IsNullOrWhiteSpace(settings.Currency) || settings.Currency.Trim().Length != 3)
        {
            errors.Add("Val.InvalidCurrency");
        }

        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            errors.Add("Val.ConnectionRequired");
        }

        return errors;
    }

    /// <summary>Valida que una orden tenga cliente, mascota, técnico, fecha y líneas.</summary>
    /// <param name="order">Orden a validar.</param>
    /// <returns>Claves de error; vacío cuando todo es válido.</returns>
    public static IReadOnlyList<string> ValidateOrder(ServiceOrder order)
    {
        var errors = new List<string>();
        if (order.ClientId <= 0) errors.Add("Val.OrderNeedsClient");
        if (order.PetId <= 0) errors.Add("Val.OrderNeedsPet");
        if (order.TechnicianId <= 0) errors.Add("Val.OrderNeedsTechnician");
        if (order.ScheduledAt == default) errors.Add("Val.OrderNeedsDate");
        if (order.Details.Count == 0) errors.Add("Val.OrderNeedsItems");
        return errors;
    }
}
