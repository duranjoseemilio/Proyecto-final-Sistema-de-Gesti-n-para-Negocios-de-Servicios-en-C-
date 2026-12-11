using VetCare.Domain;

namespace VetCare.Services.Localization;

/// <summary>
/// Proveedor de textos en español e inglés. El cambio de idioma es dinámico:
/// publica <see cref="LanguageChanged"/> para que la UI vuelva a aplicar las
/// etiquetas en tiempo de ejecución, sin reiniciar el proceso.
/// </summary>
public sealed class LocalizationService
{
    /// <summary>Diccionario de recursos: clave → (texto en español, texto en inglés).</summary>
    private static readonly IReadOnlyDictionary<string, (string Es, string En)> Resources =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["App.Title"] = ("Clínica Veterinaria Huellas - Gestión de Servicios", "Huellas Veterinary Clinic - Service Management"),
            ["Status.Pendiente"] = ("Pendiente", "Pending"),
            ["Status.EnProceso"] = ("En Proceso", "In Progress"),
            ["Status.Finalizada"] = ("Finalizada", "Completed"),
            ["Status.Cancelada"] = ("Cancelada", "Cancelled"),
            ["Urgency.Normal"] = ("Normal", "Normal"),
            ["Urgency.Urgente"] = ("Urgente", "Urgent"),
            ["Urgency.Critica"] = ("Crítica", "Critical"),
            ["Kind.Estandar"] = ("Estándar", "Standard"),
            ["Kind.Express"] = ("Express", "Express"),
            ["Kind.Garantia"] = ("Garantía", "Warranty"),
            ["Menu.Archivo"] = ("Archivo", "File"),
            ["Menu.Ver"] = ("Ver", "View"),
            ["Menu.Herramientas"] = ("Herramientas", "Tools"),
            ["Menu.Ayuda"] = ("Ayuda", "Help"),
            ["Menu.Salir"] = ("Salir", "Exit"),
            ["Menu.Importar"] = ("Importar catálogo CSV...", "Import catalog CSV..."),
            ["Menu.ExportarOrdenes"] = ("Exportar órdenes cerradas...", "Export closed orders..."),
            ["Menu.ExportarCorte"] = ("Exportar corte de caja...", "Export daily cash report..."),
            ["Menu.Configuracion"] = ("Configuración...", "Settings..."),
            ["Menu.Idioma"] = ("Idioma", "Language"),
            ["Menu.AcercaDe"] = ("Acerca de...", "About..."),
            ["Tool.Importar"] = ("Importar CSV", "Import CSV"),
            ["Tool.Exportar"] = ("Exportar CSV", "Export CSV"),
            ["Tool.Actualizar"] = ("Actualizar", "Refresh"),
            ["Tool.NuevaOrden"] = ("Nueva orden", "New order"),
            ["Tool.Idioma"] = ("Idioma:", "Language:"),
            ["Tab.Dashboard"] = ("Tablero", "Dashboard"),
            ["Tab.Clientes"] = ("Clientes y mascotas", "Clients and pets"),
            ["Tab.Catalogo"] = ("Catálogo", "Catalog"),
            ["Tab.Ordenes"] = ("Órdenes de servicio", "Service orders"),
            ["Tab.Config"] = ("Configuración", "Settings"),
            ["Lbl.Orders.Active"] = ("Órdenes activas y recientes", "Active and recent orders"),
            ["Btn.Refresh"] = ("Actualizar tablero", "Refresh dashboard"),
            ["Btn.NewOrder"] = ("Nueva orden", "New order"),
            ["Btn.Finalize"] = ("Finalizar orden", "Complete order"),
            ["Btn.CancelOrder"] = ("Cancelar orden", "Cancel order"),
            ["Lbl.Detail"] = ("Detalle de la orden seleccionada", "Selected order detail"),
            ["Lbl.Client"] = ("Cliente", "Client"),
            ["Lbl.Pet"] = ("Mascota", "Pet"),
            ["Lbl.Technician"] = ("Técnico", "Technician"),
            ["Lbl.Scheduled"] = ("Fecha y hora", "Date and time"),
            ["Lbl.Status"] = ("Estatus", "Status"),
            ["Lbl.Urgency"] = ("Urgencia", "Urgency"),
            ["Lbl.Diagnosis"] = ("Diagnóstico", "Diagnosis"),
            ["Lbl.Total"] = ("Total", "Total"),
            ["Col.Folio"] = ("Folio", "Folio"),
            ["Col.Scheduled"] = ("Programada", "Scheduled"),
            ["Col.Client"] = ("Cliente", "Client"),
            ["Col.Pet"] = ("Mascota", "Pet"),
            ["Col.Technician"] = ("Técnico", "Technician"),
            ["Col.Status"] = ("Estatus", "Status"),
            ["Col.Urgency"] = ("Urgencia", "Urgency"),
            ["Col.Diagnosis"] = ("Diagnóstico", "Diagnosis"),
            ["Col.Total"] = ("Total", "Total"),
            ["Grp.Client"] = ("Datos del cliente", "Client details"),
            ["Lbl.Name"] = ("Nombre", "Name"),
            ["Lbl.Phone"] = ("Teléfono", "Phone"),
            ["Lbl.Email"] = ("Correo", "Email"),
            ["Lbl.Address"] = ("Dirección", "Address"),
            ["Lbl.Search"] = ("Buscar en tiempo real:", "Live search:"),
            ["Btn.NewClient"] = ("Nuevo cliente", "New client"),
            ["Btn.SaveClient"] = ("Guardar cliente", "Save client"),
            ["Btn.DeleteClient"] = ("Baja cliente", "Deactivate client"),
            ["Grp.Pet"] = ("Mascota del cliente", "Client's pet"),
            ["Lbl.PetName"] = ("Nombre de la mascota", "Pet name"),
            ["Lbl.Species"] = ("Especie", "Species"),
            ["Lbl.Breed"] = ("Raza", "Breed"),
            ["Lbl.BirthDate"] = ("Nacimiento", "Birth date"),
            ["Btn.NewPet"] = ("Nueva mascota", "New pet"),
            ["Btn.SavePet"] = ("Guardar mascota", "Save pet"),
            ["Btn.DeletePet"] = ("Baja mascota", "Deactivate pet"),
            ["Col.ClientName"] = ("Nombre", "Name"),
            ["Col.ClientPhone"] = ("Teléfono", "Phone"),
            ["Col.ClientEmail"] = ("Correo", "Email"),
            ["Col.ClientStatus"] = ("Activo", "Active"),
            ["Col.Species"] = ("Especie", "Species"),
            ["Col.Breed"] = ("Raza", "Breed"),
            ["Btn.ImportCsv"] = ("Importar CSV...", "Import CSV..."),
            ["Btn.ExportOrdersCsv"] = ("Exportar órdenes cerradas...", "Export closed orders..."),
            ["Btn.ExportCashCsv"] = ("Exportar corte del día...", "Export daily cash report..."),
            ["Col.Code"] = ("Código", "Code"),
            ["Col.ItemName"] = ("Descripción", "Description"),
            ["Col.Category"] = ("Categoría", "Category"),
            ["Col.Price"] = ("Precio", "Price"),
            ["Col.Kind"] = ("Tipo", "Type"),
            ["Col.Active"] = ("Activo", "Active"),
            ["Grp.NewOrder"] = ("Datos de la nueva orden", "New order details"),
            ["Lbl.Notes"] = ("Notas", "Notes"),
            ["Lbl.Member"] = ("Cliente con membresía", "Member client"),
            ["Lbl.Item"] = ("Servicio o insumo", "Service or supply"),
            ["Lbl.Quantity"] = ("Cantidad", "Quantity"),
            ["Lbl.Discount"] = ("Descuento", "Discount"),
            ["Btn.AddItem"] = ("Agregar línea", "Add line"),
            ["Btn.RemoveItem"] = ("Quitar línea", "Remove line"),
            ["Btn.SaveOrder"] = ("Guardar orden", "Save order"),
            ["Btn.ClearOrder"] = ("Limpiar formulario", "Clear form"),
            ["Btn.ValidateSchedule"] = ("Validar agenda", "Check schedule"),
            ["Col.Item"] = ("Artículo", "Item"),
            ["Col.Qty"] = ("Cantidad", "Qty"),
            ["Col.UnitPrice"] = ("Precio unitario", "Unit price"),
            ["Col.Discount"] = ("Descuento", "Discount"),
            ["Col.Subtotal"] = ("Subtotal", "Subtotal"),
            ["Lbl.Subtotal"] = ("Subtotal:", "Subtotal:"),
            ["Lbl.Tax"] = ("Impuesto:", "Tax:"),
            ["Lbl.BusinessName"] = ("Nombre comercial", "Business name"),
            ["Lbl.TaxRate"] = ("Tasa de impuesto (0.16 = 16%)", "Tax rate (0.16 = 16%)"),
            ["Lbl.OpenTime"] = ("Apertura", "Opening time"),
            ["Lbl.CloseTime"] = ("Cierre", "Closing time"),
            ["Lbl.Currency"] = ("Moneda", "Currency"),
            ["Lbl.DefaultLanguage"] = ("Idioma por defecto", "Default language"),
            ["Lbl.Connection"] = ("Cadena de conexión SQL Server", "SQL Server connection string"),
            ["Lbl.ExpressSurcharge"] = ("Recargo Express (%)", "Express surcharge (%)"),
            ["Lbl.CriticalSurcharge"] = ("Recargo crítico (%)", "Critical surcharge (%)"),
            ["Lbl.WarrantyDiscount"] = ("Descuento garantía", "Warranty discount"),
            ["Lbl.MemberDiscount"] = ("Descuento membresía", "Member discount"),
            ["Lbl.VolumeThreshold"] = ("Umbral por volumen", "Volume threshold"),
            ["Lbl.VolumeDiscount"] = ("Descuento por volumen", "Volume discount"),
            ["Btn.SaveSettings"] = ("Guardar configuración JSON", "Save JSON settings"),
            ["Btn.TestConnection"] = ("Probar conexión", "Test connection"),
            ["Form.ImportPreview"] = ("Auditoría de importación CSV", "CSV import audit"),
            ["Lbl.Preview"] = ("Registros válidos a sincronizar", "Valid rows to synchronize"),
            ["Lbl.Errors"] = ("Bitácora de errores por línea", "Error log by line number"),
            ["Btn.ConfirmImport"] = ("Confirmar sincronización", "Confirm synchronization"),
            ["Btn.Cancel"] = ("Cancelar", "Cancel"),
            ["Col.Line"] = ("Línea", "Line"),
            ["Col.Result"] = ("Resultado", "Result"),
            ["Col.RawContent"] = ("Contenido original", "Raw content"),
            ["Col.Message"] = ("Mensaje", "Message"),
            ["Col.Severity"] = ("Tipo", "Severity"),
            ["Severity.Error"] = ("Error (omitida)", "Error (skipped)"),
            ["Severity.Warning"] = ("Advertencia", "Warning"),
            ["Lbl.PreviewCount"] = ("Registros válidos a sincronizar: {0} (códigos repetidos reconciliados: {1})", "Valid rows to synchronize: {0} (duplicate codes reconciled: {1})"),
            ["Lbl.ErrorsCount"] = ("Bitácora por número de línea: {0} errores, {1} advertencias", "Log by line number: {0} errors, {1} warnings"),
            ["Csv.MissingColumns"] = ("Faltan columnas: se esperan al menos 5 (Codigo,Nombre,Categoria,Precio,Tipo[,Activo]).", "Missing columns: at least 5 expected (Code,Name,Category,Price,Type[,Active])."),
            ["Csv.EmptyCode"] = ("El código del artículo está vacío.", "The item code is empty."),
            ["Csv.EmptyName"] = ("La descripción del artículo está vacía.", "The item description is empty."),
            ["Csv.InvalidPrice"] = ("El precio debe ser un número decimal no negativo.", "Price must be a non-negative decimal number."),
            ["Csv.InvalidActive"] = ("El campo Activo debe ser 1/0, true/false o si/no.", "The Active field must be 1/0, true/false or yes/no."),
            ["Csv.UnknownKind"] = ("Tipo de servicio desconocido: se importó como Estándar.", "Unknown service type: imported as Standard."),
            ["Dlg.CsvFilter"] = ("Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*", "CSV files (*.csv)|*.csv|All files (*.*)|*.*"),
            ["Dlg.ClosedOrdersFile"] = ("ordenes_cerradas.csv", "closed_orders.csv"),
            ["Dlg.CashReportFile"] = ("corte_{0}.csv", "cash_report_{0}.csv"),
            ["Col.PetName"] = ("Mascota", "Pet"),
            ["Col.BirthDate"] = ("Nacimiento", "Birth date"),
            ["Msg.UnexpectedError"] = ("Ocurrió un error inesperado; la aplicación seguirá funcionando.", "An unexpected error occurred; the application will keep running."),
            ["Result.Insert"] = ("Insertar", "Insert"),
            ["Result.Update"] = ("Actualizar", "Update"),
            ["Msg.Title.Info"] = ("Información", "Information"),
            ["Msg.Title.Error"] = ("Error", "Error"),
            ["Msg.Title.Warning"] = ("Advertencia", "Warning"),
            ["Msg.Title.Question"] = ("Confirmación", "Confirmation"),
            ["Msg.Saved"] = ("Los cambios se guardaron correctamente.", "Changes were saved successfully."),
            ["Msg.SaveError"] = ("No se pudo guardar la información.", "The information could not be saved."),
            ["Msg.ConfirmDelete"] = ("¿Desea dar de baja lógica el registro seleccionado?", "Do you want to logically deactivate the selected record?"),
            ["Msg.Deleted"] = ("El registro se dio de baja correctamente.", "The record was deactivated successfully."),
            ["Msg.Overlap"] = ("El técnico ya tiene una cita que se traslapa en ese horario.", "The technician already has an overlapping appointment at that time."),
            ["Msg.NoOverlap"] = ("Horario disponible: no se detectaron traslapes.", "Time slot available: no overlaps detected."),
            ["Msg.InvalidInput"] = ("Revise los campos obligatorios y los formatos de datos.", "Check required fields and data formats."),
            ["Msg.ImportDone"] = ("Importación sincronizada en SQL Server.", "Import synchronized to SQL Server."),
            ["Msg.ImportConfirm"] = ("Se sincronizarán {0} registros y se omitirán {1} líneas con error. ¿Continuar?", "{0} rows will be synchronized and {1} erroneous lines skipped. Continue?"),
            ["Msg.ExportDone"] = ("Archivo CSV exportado correctamente.", "CSV file exported successfully."),
            ["Msg.SettingsSaved"] = ("Configuración guardada en appsettings.json.", "Settings saved to appsettings.json."),
            ["Msg.ConnectionOk"] = ("Conexión con SQL Server exitosa.", "SQL Server connection succeeded."),
            ["Msg.ConnectionFail"] = ("No se pudo conectar con SQL Server: {0}", "Could not connect to SQL Server: {0}"),
            ["Msg.SqlHintLogin"] = ("Pista: revise el usuario y la contraseña de la cadena de conexión en Configuración, o use autenticación de Windows (Integrated Security=True).", "Hint: check the user and password of the connection string in Settings, or use Windows authentication (Integrated Security=True)."),
            ["Msg.OutOfHours"] = ("La cita debe quedar completa dentro del horario de atención ({0} a {1}).", "The appointment must fit entirely within business hours ({0} to {1})."),
            ["Msg.InvalidTransition"] = ("El cambio de estatus no está permitido para esta orden.", "That status change is not allowed for this order."),
            ["Msg.StatusChanged"] = ("La orden {0} cambió a «{1}».", "Order {0} changed to \"{1}\"."),
            ["Msg.ConcurrencyChanged"] = ("Otro usuario modificó la orden; el tablero se actualizó.", "Another user modified the order; the dashboard was refreshed."),
            ["Msg.ConfirmCancelOrder"] = ("¿Desea cancelar la orden {0}?", "Do you want to cancel order {0}?"),
            ["Msg.Rescheduled"] = ("La orden {0} se reprogramó para {1}.", "Order {0} was rescheduled to {1}."),
            ["Msg.RescheduleNotAllowed"] = ("Sólo se pueden reprogramar órdenes pendientes.", "Only pending orders can be rescheduled."),
            ["Msg.RecordNotFound"] = ("El registro ya no existe; actualice la vista.", "The record no longer exists; refresh the view."),
            ["Btn.StartOrder"] = ("Iniciar atención", "Start service"),
            ["Btn.Reschedule"] = ("Reprogramar", "Reschedule"),
            ["Lbl.Filter"] = ("Mostrar:", "Show:"),
            ["Filter.Active"] = ("Activas (pendientes y en proceso)", "Active (pending and in progress)"),
            ["Filter.All"] = ("Todas", "All"),
            ["Lbl.AfterHoursStart"] = ("Inicio horario nocturno (HH:mm)", "After-hours start (HH:mm)"),
            ["Lbl.AfterHoursSurcharge"] = ("Recargo por horario (%)", "After-hours surcharge (%)"),
            ["Lbl.WeekendAfterHours"] = ("Sábado y domingo cuentan como fuera de horario", "Saturday and Sunday count as after-hours"),
            ["Lbl.AfterHoursApplied"] = ("Se aplica recargo por horario de {0} % (cita nocturna o en fin de semana).", "A {0}% after-hours surcharge applies (night or weekend appointment)."),
            ["Val.InvalidAfterHours"] = ("La hora de inicio del horario nocturno debe tener formato HH:mm.", "After-hours start time must use HH:mm format."),
            ["Lbl.AppointmentDuration"] =("Duración de cita (min)", "Appointment length (min)"),
            ["Val.BusinessNameRequired"] = ("El nombre comercial es obligatorio.", "Business name is required."),
            ["Val.InvalidTimeFormat"] = ("El horario debe tener formato HH:mm (por ejemplo 08:00).", "Business hours must use HH:mm format (for example 08:00)."),
            ["Val.OpenBeforeClose"] = ("La hora de apertura debe ser anterior a la de cierre.", "Opening time must be earlier than closing time."),
            ["Val.RateOutOfRange"] = ("Las tasas de impuesto y descuento deben estar entre 0 y 1 (0.16 = 16 %).", "Tax and discount rates must be between 0 and 1 (0.16 = 16%)."),
            ["Val.NegativeValue"] = ("Los recargos y el umbral no pueden ser negativos.", "Surcharges and threshold cannot be negative."),
            ["Val.InvalidDuration"] = ("La duración de la cita debe estar entre 5 y 480 minutos.", "Appointment length must be between 5 and 480 minutes."),
            ["Val.InvalidCurrency"] = ("La moneda debe ser un código de 3 letras (por ejemplo MXN).", "Currency must be a 3-letter code (for example MXN)."),
            ["Val.ConnectionRequired"] = ("La cadena de conexión es obligatoria.", "The connection string is required."),
            ["Msg.SqlHintDatabase"] = ("Pista: ejecute database/Schema.sql en su SQL Server para crear VetCareDB antes de usar la aplicación.", "Hint: run database/Schema.sql on your SQL Server to create VetCareDB before using the application."),
            ["Msg.SelectClient"] = ("Seleccione un cliente de la lista.", "Select a client from the list."),
            ["Msg.SelectItem"] = ("Seleccione un servicio o insumo del catálogo.", "Select a service or supply from the catalog."),
            ["Msg.OrderSaved"] = ("Orden guardada correctamente: {0}", "Order saved successfully: {0}"),
            ["Msg.OrderCancelled"] = ("La orden se canceló correctamente.", "The order was cancelled successfully."),
            ["Msg.NoOrders"] = ("No hay órdenes que coincidan con el filtro.", "No orders match the filter."),
            ["Msg.SelectOrder"] = ("Seleccione una orden del tablero.", "Select an order from the dashboard."),
            ["Msg.NoPreview"] = ("El archivo CSV no contiene registros válidos para sincronizar.", "The CSV file contains no valid rows to synchronize."),
            ["Msg.About"] = ("VetCareManager 1.0 - Proyecto final de C# / WinForms.\nArquitectura por capas, ADO.NET, CSV, JSON y multi-idioma.", "VetCareManager 1.0 - C# / WinForms final project.\nLayered architecture, ADO.NET, CSV, JSON and multi-language."),
            ["Msg.UnsavedOrder"] = ("Hay una orden en edición. ¿Desea salir de todos modos?", "There is an order in progress. Exit anyway?"),
            ["Val.ClientNameRequired"] = ("El nombre del cliente es obligatorio.", "Client name is required."),
            ["Val.InvalidEmail"] = ("El correo electrónico no tiene un formato válido.", "Email address format is invalid."),
            ["Val.InvalidPhone"] = ("El teléfono debe tener al menos 7 caracteres.", "Phone number must have at least 7 characters."),
            ["Val.PetNameRequired"] = ("El nombre de la mascota es obligatorio.", "Pet name is required."),
            ["Val.OrderNeedsClient"] = ("La orden requiere un cliente.", "The order requires a client."),
            ["Val.OrderNeedsPet"] = ("La orden requiere una mascota.", "The order requires a pet."),
            ["Val.OrderNeedsTechnician"] = ("La orden requiere un técnico.", "The order requires a technician."),
            ["Val.OrderNeedsDate"] = ("La orden requiere una fecha válida.", "The order requires a valid date."),
            ["Val.OrderNeedsItems"] = ("La orden requiere al menos un servicio o insumo.", "The order requires at least one service or supply.")
        };

    /// <summary>Inicializa el proveedor con el idioma indicado ("es" o "en").</summary>
    /// <param name="language">Idioma inicial.</param>
    public LocalizationService(string language)
    {
        Language = Normalize(language);
    }

    /// <summary>Ocurre cada vez que cambia el idioma activo.</summary>
    public event EventHandler? LanguageChanged;

    /// <summary>Idioma activo: "es" o "en".</summary>
    public string Language { get; private set; }

    /// <summary>Todas las claves de recursos registradas (útil para pruebas de cobertura de idioma).</summary>
    public static IReadOnlyCollection<string> Keys => (IReadOnlyCollection<string>)Resources.Keys;

    /// <summary>Devuelve el par de textos (español, inglés) de una clave.</summary>
    /// <param name="key">Clave del recurso.</param>
    /// <returns>Textos en ambos idiomas o null si la clave no existe.</returns>
    public static (string Es, string En)? GetTexts(string key)
        => Resources.TryGetValue(key, out var value) ? value : null;

    /// <summary>Idiomas disponibles en el selector.</summary>
    public static IReadOnlyList<string> SupportedLanguages => new[] { "es", "en" };

    /// <summary>Cambia el idioma y notifica a la interfaz.</summary>
    /// <param name="language">Código de idioma solicitado.</param>
    public void SetLanguage(string language)
    {
        string normalized = Normalize(language);
        if (string.Equals(normalized, Language, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Language = normalized;
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Devuelve el textolocalizado para una clave.</summary>
    /// <param name="key">Clave del recurso.</param>
    /// <param name="args">Argumentos opcionales para formatear el texto.</param>
    /// <returns>Texto localizado, o la clave si no existe (ayuda a detectar omisiones).</returns>
    public string T(string key, params object[] args)
    {
        if (!Resources.TryGetValue(key, out var value))
        {
            return key;
        }

        string text = string.Equals(Language, "en", StringComparison.OrdinalIgnoreCase) ? value.En : value.Es;
        return args.Length == 0 ? text : string.Format(text, args);
    }

    /// <summary>Traduce un valor de enum para mostrarlo en tablas y etiquetas.</summary>
    /// <param name="value">Valor del enum.</param>
    /// <returns>Texto legible en el idioma activo.</returns>
    public string Display(Enum value)
    {
        string key = value switch
        {
            ServiceStatus.Pendiente => "Status.Pendiente",
            ServiceStatus.EnProceso => "Status.EnProceso",
            ServiceStatus.Finalizada => "Status.Finalizada",
            ServiceStatus.Cancelada => "Status.Cancelada",
            OrderUrgency.Normal => "Urgency.Normal",
            OrderUrgency.Urgente => "Urgency.Urgente",
            OrderUrgency.Critica => "Urgency.Critica",
            ServiceKind.Estandar => "Kind.Estandar",
            ServiceKind.Express => "Kind.Express",
            ServiceKind.Garantia => "Kind.Garantia",
            _ => string.Empty
        };

        return string.IsNullOrEmpty(key) ? value.ToString() : T(key);
    }

    /// <summary>Normaliza el código de idioma: "en" para inglés y "es" para cualquier otro valor.</summary>
    private static string Normalize(string? language)
        => string.Equals(language, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "es";
}
