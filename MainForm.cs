using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using VetCare.Data;
using VetCare.Domain;
using VetCare.Domain.Pricing;
using VetCare.Services.Csv;
using VetCare.Services.Json;
using VetCare.Services.Localization;
using VetCare.Services.Pricing;
using VetCare.Services.Scheduling;
using VetCare.Services.Validation;

namespace VetCare.UI;

/// <summary>
/// Estación de trabajo de recepción: tablero, clientes, catálogo, órdenes y
/// configuración. El formulario sólo captura eventos y delega en servicios y
/// repositorios; no contiene reglas de negocio ni SQL.
/// </summary>
public partial class MainForm : Form
{
    /// <summary>Niveles de urgencia en el orden mostrado en la lista.</summary>
    private static readonly OrderUrgency[] Urgencies =
        { OrderUrgency.Normal, OrderUrgency.Urgente, OrderUrgency.Critica };

    /// <summary>Servicio de lectura y escritura de appsettings.json.</summary>
    private readonly JsonSettingsService _settingsService;
    /// <summary>Ruta del appsettings.json editable del usuario.</summary>
    private readonly string _settingsPath;
    /// <summary>Proveedor de idioma activo (ES/EN).</summary>
    private readonly LocalizationService _localizer;
    /// <summary>Algoritmo de horario de atención y no-solapamiento.</summary>
    private readonly ScheduleValidator _scheduleValidator = new();
    /// <summary>Servicio de auditoría e importación CSV.</summary>
    private readonly CsvCatalogService _csvImporter = new();
    /// <summary>Servicio de exportación de reportes CSV.</summary>
    private readonly CsvExportService _csvExporter = new();
    /// <summary>Líneas calculadas de la orden en edición (enlazadas a la tabla).</summary>
    private readonly BindingList<OrderDetail> _orderDetails = new();
    /// <summary>Temporizador de retardo para la búsqueda en tiempo real.</summary>
    private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 300 };

    /// <summary>Configuración vigente.</summary>
    private AppSettings _settings;
    /// <summary>Fábrica de conexiones a SQL Server.</summary>
    private SqlConnectionFactory _factory;
    /// <summary>Repositorio de clientes.</summary>
    private IClientRepository _clientRepository;
    /// <summary>Repositorio de mascotas.</summary>
    private IPetRepository _petRepository;
    /// <summary>Repositorio del catálogo de servicios e insumos.</summary>
    private ICatalogRepository _catalogRepository;
    /// <summary>Repositorio de técnicos.</summary>
    private ITechnicianRepository _technicianRepository;
    /// <summary>Repositorio de órdenes y agenda.</summary>
    private IOrderRepository _orderRepository;
    /// <summary>Motor polimórfico de cálculo de precios.</summary>
    private PricingEngine _pricingEngine;

    /// <summary>Servicios e insumos capturados en la orden en edición.</summary>
    private List<QuoteLine> _quoteLines = new();
    /// <summary>Clientes cargados en la tabla.</summary>
    private List<Client> _clientCache = new();
    /// <summary>Catálogo cargado en memoria.</summary>
    private List<CatalogItem> _catalogCache = new();
    /// <summary>Cliente seleccionado (0 = nuevo).</summary>
    private int _selectedClientId;
    /// <summary>Mascota seleccionada (0 = nueva).</summary>
    private int _selectedPetId;
    /// <summary>Evita reentradas al sincronizar el selector de idioma.</summary>
    private bool _languageComboChanging;
    /// <summary>Evita recargas al reconstruir el filtro de estatus.</summary>
    private bool _statusFilterChanging;

    /// <summary>Inicializa el formulario con la configuración y los servicios ya cargados.</summary>
    /// <param name="settingsService">Servicio de lectura/escritura de JSON.</param>
    /// <param name="settings">Configuración vigente.</param>
    /// <param name="settingsPath">Ruta de appsettings.json.</param>
    public MainForm(JsonSettingsService settingsService, AppSettings settings, string settingsPath)
    {
        _settingsService = settingsService;
        _settings = settings;
        _settingsPath = settingsPath;
        _localizer = new LocalizationService(settings.Language);

        _factory = new SqlConnectionFactory(settings.ConnectionString);
        _clientRepository = new ClientRepository(_factory);
        _petRepository = new PetRepository(_factory);
        _catalogRepository = new CatalogRepository(_factory);
        _technicianRepository = new TechnicianRepository(_factory);
        _orderRepository = new OrderRepository(_factory);
        _pricingEngine = new PricingEngine(_settings);

        InitializeComponent();
        // El icono del ejecutable (vetcare.ico) también se usa en la barra de título.
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ApplyPurpleTheme();

        dgvOrderItems.DataSource = _orderDetails;
        dtpScheduled.Value = DateTime.Today.AddHours(9);
        FillSettingsControls();
        ApplyLanguage();
        WireEvents();
    }

    /// <summary>Aplica una identidad visual morada, consistente y legible a toda la interfaz.</summary>
    private void ApplyPurpleTheme()
    {
        Color background = Color.FromArgb(243, 239, 250);
        Color surface = Color.FromArgb(255, 255, 255);
        Color primary = Color.FromArgb(118, 78, 181);
        Color primaryDark = Color.FromArgb(75, 43, 125);
        Color accent = Color.FromArgb(235, 226, 249);
        Color text = Color.FromArgb(44, 34, 59);
        Color muted = Color.FromArgb(112, 101, 130);
        Color border = Color.FromArgb(218, 207, 235);

        BackColor = background;
        ForeColor = text;
        Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        Padding = new Padding(2);

        menuStrip.BackColor = primaryDark;
        menuStrip.ForeColor = Color.White;
        menuStrip.RenderMode = ToolStripRenderMode.System;
        toolStrip.BackColor = surface;
        toolStrip.ForeColor = text;
        toolStrip.RenderMode = ToolStripRenderMode.System;
        tabControl.BackColor = background;
        tabControl.ForeColor = primaryDark;

        foreach (TabPage page in tabControl.TabPages)
        {
            page.BackColor = background;
            page.ForeColor = text;
        }

        StyleControls(this, surface, primary, primaryDark, accent, text, muted, border);

        // StyleControls también recorre la barra de menús; se restablece el texto blanco
        // de los menús principales para que sean legibles sobre el fondo morado.
        menuStrip.ForeColor = Color.White;
        menuStrip.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        foreach (ToolStripItem item in menuStrip.Items)
        {
            item.ForeColor = Color.White;
        }

        foreach (DataGridView grid in FindControls<DataGridView>(this))
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = border;
            grid.ColumnHeadersDefaultCellStyle.BackColor = primaryDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = surface;
            grid.DefaultCellStyle.ForeColor = text;
            grid.DefaultCellStyle.SelectionBackColor = accent;
            grid.DefaultCellStyle.SelectionForeColor = primaryDark;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 242, 251);
            grid.RowTemplate.Height = 34;
            grid.ColumnHeadersHeight = 38;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
        }

        foreach (Button button in FindControls<Button>(this))
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = primary;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            if (button.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase)
                || button.Name.Contains("Cancel", StringComparison.OrdinalIgnoreCase))
            {
                button.BackColor = Color.FromArgb(178, 73, 105);
            }
            else if (button.Name.Contains("Clear", StringComparison.OrdinalIgnoreCase)
                || button.Name.Contains("Remove", StringComparison.OrdinalIgnoreCase))
            {
                button.BackColor = muted;
            }
        }
    }

    /// <summary>Aplica recursivamente colores y fuentes del tema a todos los controles.</summary>
    private static void StyleControls(Control parent, Color surface, Color primary, Color primaryDark,
        Color accent, Color text, Color muted, Color border)
    {
        foreach (Control control in parent.Controls)
        {
            control.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            control.ForeColor = text;

            switch (control)
            {
                // TabPage hereda de Panel: debe evaluarse antes para ser alcanzable (CS8120).
                case TabPage page:
                    page.BackColor = Color.FromArgb(248, 247, 252);
                    break;
                case Panel panel:
                    panel.BackColor = Color.FromArgb(248, 245, 252);
                    break;
                case GroupBox group:
                    group.ForeColor = primaryDark;
                    group.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                    group.BackColor = surface;
                    break;
                case TextBox input:
                    input.BackColor = Color.FromArgb(253, 251, 255);
                    input.ForeColor = text;
                    input.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox combo:
                    combo.BackColor = Color.White;
                    combo.ForeColor = text;
                    break;
                case DateTimePicker date:
                    date.CalendarTitleBackColor = primary;
                    date.CalendarTitleForeColor = Color.White;
                    break;
                case CheckBox check:
                    check.ForeColor = text;
                    break;
                case Label label:
                    label.ForeColor = muted;
                    break;
            }

            StyleControls(control, surface, primary, primaryDark, accent, text, muted, border);
        }
    }

    /// <summary>Recorre el árbol de controles y devuelve los del tipo indicado.</summary>
    private static IEnumerable<T> FindControls<T>(Control parent) where T : Control
    {
        foreach (Control control in parent.Controls)
        {
            if (control is T match)
            {
                yield return match;
            }

            foreach (T nested in FindControls<T>(control))
            {
                yield return nested;
            }
        }
    }

    /// <summary>Conecta todos los eventos de teclado, tablas, menús y ciclo de vida.</summary>
    private void WireEvents()
    {
        _localizer.LanguageChanged += (_, _) => ApplyLanguage();
        Shown += MainForm_Shown;
        FormClosing += MainForm_FormClosing;

        mnuSalir.Click += (_, _) => Close();
        mnuAcercaDe.Click += (_, _) => ShowInfo(_localizer.T("Msg.About"));
        mnuConfiguracion.Click += (_, _) => tabControl.SelectedTab = tabConfig;
        mnuImportar.Click += async (_, _) => await ImportCsvAsync();
        mnuExportarOrdenes.Click += async (_, _) => await ExportClosedOrdersAsync();
        mnuExportarCorte.Click += async (_, _) => await ExportCashReportAsync();
        tsbImportar.Click += async (_, _) => await ImportCsvAsync();
        tsbExportar.Click += async (_, _) => await ExportClosedOrdersAsync();
        tsbActualizar.Click += async (_, _) => await LoadAllAsync();
        tsbNuevaOrden.Click += (_, _) => GoToNewOrder();
        mnuEspanol.Click += (_, _) => ChangeLanguage("es");
        mnuIngles.Click += (_, _) => ChangeLanguage("en");
        tscbIdioma.SelectedIndexChanged += TscbIdioma_SelectedIndexChanged;

        // Búsqueda en tiempo real con retardo de 300 ms: no consulta la BD en cada tecla.
        _searchTimer.Tick += async (_, _) =>
        {
            _searchTimer.Stop();
            await SafeAsync(LoadClientsAsync);
        };
        txtSearch.TextChanged += (_, _) =>
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        };
        txtSearch.KeyDown += async (_, e) =>
        {
            // Enter busca de inmediato; Esc limpia el filtro.
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _searchTimer.Stop();
                await SafeAsync(LoadClientsAsync);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                txtSearch.Clear();
            }
        };
        btnNewClient.Click += BtnNewClient_Click;
        btnSaveClient.Click += async (_, _) => await SaveClientAsync();
        btnDeleteClient.Click += async (_, _) => await DeleteClientAsync();
        dgvClients.SelectionChanged += DgvClients_SelectionChanged;
        dgvClients.CellFormatting += Dgv_CellFormatting;
        dgvPets.CellFormatting += Dgv_CellFormatting;
        dgvCatalog.CellFormatting += Dgv_CellFormatting;
        dgvPets.SelectionChanged += DgvPets_SelectionChanged;

        cmbClient.SelectedValueChanged += async (_, _) => await SafeAsync(LoadPetsForSelectedClientAsync);
        btnNewPet.Click += BtnNewPet_Click;
        btnSavePet.Click += async (_, _) => await SavePetAsync();
        btnDeletePet.Click += async (_, _) => await DeletePetAsync();

        btnImportCsv.Click += async (_, _) => await ImportCsvAsync();
        btnExportOrdersCsv.Click += async (_, _) => await ExportClosedOrdersAsync();
        btnExportCashCsv.Click += async (_, _) => await ExportCashReportAsync();

        btnRefresh.Click += async (_, _) => await SafeAsync(LoadDashboardAsync);
        btnNewOrder.Click += (_, _) => GoToNewOrder();
        btnStartOrder.Click += async (_, _) => await ChangeSelectedOrderStatusAsync(ServiceStatus.EnProceso);
        btnFinalize.Click += async (_, _) => await ChangeSelectedOrderStatusAsync(ServiceStatus.Finalizada);
        btnCancelOrder.Click += async (_, _) => await ChangeSelectedOrderStatusAsync(ServiceStatus.Cancelada);
        btnReschedule.Click += async (_, _) => await RescheduleSelectedOrderAsync();
        cmbStatusFilter.SelectedIndexChanged += async (_, _) =>
        {
            if (!_statusFilterChanging)
            {
                await SafeAsync(LoadDashboardAsync);
            }
        };
        dgvOrders.SelectionChanged += async (_, _) => await ShowSelectedOrderDetailAsync();
        dgvOrders.CellFormatting += DgvOrders_CellFormatting;

        cmbUrgency.SelectedIndexChanged += (_, _) => RecalculateOrder();
        chkMember.CheckedChanged += (_, _) => RecalculateOrder();
        btnAddItem.Click += BtnAddItem_Click;
        btnRemoveItem.Click += BtnRemoveItem_Click;
        btnValidateSchedule.Click += async (_, _) => await CheckScheduleAsync(showSuccessMessage: true);
        btnSaveOrder.Click += async (_, _) => await SaveOrderAsync();
        btnClearOrder.Click += ClearOrderForm;

        btnSaveSettings.Click += async (_, _) => await SaveSettingsAsync();
        btnTestConnection.Click += async (_, _) => await TestConnectionAsync();

        txtQuantity.KeyPress += DigitsOnlyKeyPress;
        txtExpressSurcharge.KeyPress += DigitsOnlyKeyPress;
        txtCriticalSurcharge.KeyPress += DigitsOnlyKeyPress;
        txtVolumeThreshold.KeyPress += DigitsOnlyKeyPress;
        txtAppointmentDuration.KeyPress += DigitsOnlyKeyPress;
        txtAfterHoursSurcharge.KeyPress += DigitsOnlyKeyPress;
        dtpScheduled.ValueChanged += (_, _) => RecalculateOrder();
        txtTaxRate.KeyPress += DecimalKeyPress;
        txtWarrantyDiscount.KeyPress += DecimalKeyPress;
        txtMemberDiscount.KeyPress += DecimalKeyPress;
        txtVolumeDiscount.KeyPress += DecimalKeyPress;
    }

    /// <summary>Carga inicial de todos los grids y combos al mostrar el formulario.</summary>
    private async void MainForm_Shown(object? sender, EventArgs e) => await LoadAllAsync();

    /// <summary>Confirma la salida cuando hay una orden en edición.</summary>
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_quoteLines.Count == 0)
        {
            return;
        }

        if (MessageBox.Show(
                _localizer.T("Msg.UnsavedOrder"),
                _localizer.T("Msg.Title.Question"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
        {
            e.Cancel = true;
        }
    }

    /// <summary>Carga clientes, catálogo, técnicos y tablero en paralelo lógico.</summary>
    private async Task LoadAllAsync()
    {
        try
        {
            await LoadClientsAsync();
            await LoadCatalogAsync();
            await LoadTechniciansAsync();
            await LoadDashboardAsync();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Actualiza idioma de menús, columnas, pestañas y cuadros de diálogo.</summary>
    private void ApplyLanguage()
    {
        Text = $"{_settings.BusinessName} - VetCareManager";
        UiLocalizer.Apply(this, _localizer);

        int selectedUrgency = cmbUrgency.SelectedIndex;
        cmbUrgency.Items.Clear();
        foreach (OrderUrgency urgency in Urgencies)
        {
            cmbUrgency.Items.Add(_localizer.Display(urgency));
        }

        cmbUrgency.SelectedIndex = selectedUrgency >= 0 && selectedUrgency < cmbUrgency.Items.Count ? selectedUrgency : 0;

        // Filtro del tablero: Activas, Todas y cada estatus, traducidos al idioma activo.
        int selectedFilter = cmbStatusFilter.SelectedIndex;
        _statusFilterChanging = true;
        cmbStatusFilter.Items.Clear();
        cmbStatusFilter.Items.Add(_localizer.T("Filter.Active"));
        cmbStatusFilter.Items.Add(_localizer.T("Filter.All"));
        foreach (ServiceStatus status in Enum.GetValues<ServiceStatus>())
        {
            cmbStatusFilter.Items.Add(_localizer.Display(status));
        }

        cmbStatusFilter.SelectedIndex = selectedFilter >= 0 && selectedFilter < cmbStatusFilter.Items.Count ? selectedFilter : 0;
        _statusFilterChanging = false;

        _languageComboChanging = true;
        tscbIdioma.SelectedIndex = _localizer.Language == "en" ? 1 : 0;
        _languageComboChanging = false;

        cmbDefaultLanguage.SelectedIndex = _localizer.Language == "en" ? 1 : 0;
    }

    /// <summary>Cambia el idioma en tiempo de ejecución.</summary>
    /// <param name="language">Código "es" o "en".</param>
    private void ChangeLanguage(string language) => _localizer.SetLanguage(language);

    /// <summary>Cambia el idioma al elegirlo en la barra de herramientas.</summary>
    private void TscbIdioma_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_languageComboChanging)
        {
            ChangeLanguage(tscbIdioma.SelectedIndex == 1 ? "en" : "es");
        }
    }

    /// <summary>Llena los controles de configuración con los valores vigentes.</summary>
    private void FillSettingsControls()
    {
        txtBusinessName.Text = _settings.BusinessName;
        txtTaxRate.Text = _settings.TaxRate.ToString(CultureInfo.InvariantCulture);
        txtOpenTime.Text = _settings.OpenTime;
        txtCloseTime.Text = _settings.CloseTime;
        txtCurrency.Text = _settings.Currency;
        txtConnection.Text = _settings.ConnectionString;
        txtExpressSurcharge.Text = _settings.ExpressSurchargePercent.ToString(CultureInfo.InvariantCulture);
        txtCriticalSurcharge.Text = _settings.CriticalUrgencySurchargePercent.ToString(CultureInfo.InvariantCulture);
        txtWarrantyDiscount.Text = _settings.WarrantyDiscountRate.ToString(CultureInfo.InvariantCulture);
        txtMemberDiscount.Text = _settings.MembershipDiscountRate.ToString(CultureInfo.InvariantCulture);
        txtVolumeThreshold.Text = _settings.VolumeDiscountThreshold.ToString(CultureInfo.InvariantCulture);
        txtVolumeDiscount.Text = _settings.VolumeDiscountRate.ToString(CultureInfo.InvariantCulture);
        txtAppointmentDuration.Text = _settings.AppointmentDurationMinutes.ToString(CultureInfo.InvariantCulture);
        txtAfterHoursStart.Text = _settings.AfterHoursStartTime;
        txtAfterHoursSurcharge.Text = _settings.AfterHoursSurchargePercent.ToString(CultureInfo.InvariantCulture);
        chkWeekendAfterHours.Checked = _settings.WeekendCountsAsAfterHours;
        cmbDefaultLanguage.SelectedIndex = _settings.Language == "en" ? 1 : 0;
    }

    /// <summary>Reconstruye repositorios y motor de precios cuando cambia la cadena o los parámetros.</summary>
    private void RebuildServices()
    {
        _factory = new SqlConnectionFactory(_settings.ConnectionString);
        _clientRepository = new ClientRepository(_factory);
        _petRepository = new PetRepository(_factory);
        _catalogRepository = new CatalogRepository(_factory);
        _technicianRepository = new TechnicianRepository(_factory);
        _orderRepository = new OrderRepository(_factory);
        _pricingEngine = new PricingEngine(_settings);
    }

    // ---------------------------------------------------------------------
    // Clientes y mascotas
    // ---------------------------------------------------------------------

    /// <summary>Búsqueda en tiempo real de clientes.</summary>
    private async Task LoadClientsAsync()
    {
        _clientCache = (await _clientRepository.GetAllAsync(txtSearch.Text.Trim())).ToList();
        dgvClients.DataSource = _clientCache;
        BindClientsCombo();
    }

    /// <summary>Llena la lista de clientes activos de la pestaña Órdenes.</summary>
    private void BindClientsCombo()
    {
        cmbClient.DataSource = null;
        cmbClient.DisplayMember = nameof(Client.Name);
        cmbClient.ValueMember = nameof(Client.Id);
        cmbClient.DataSource = _clientCache.Where(client => client.IsActive).ToList();
    }

    /// <summary>Carga las mascotas del cliente elegido en la orden.</summary>
    private async Task LoadPetsForSelectedClientAsync()
    {
        _selectedClientId = SelectedInt(cmbClient);
        await LoadPetsAsync(_selectedClientId);
    }

    /// <summary>Carga las mascotas de un cliente en la tabla y en la lista de la orden.</summary>
    private async Task LoadPetsAsync(int clientId)
    {
        IReadOnlyList<Pet> pets = await _petRepository.GetByClientAsync(clientId);
        dgvPets.DataSource = pets.ToList();

        cmbPet.DataSource = null;
        cmbPet.DisplayMember = nameof(Pet.Name);
        cmbPet.ValueMember = nameof(Pet.Id);
        cmbPet.DataSource = pets.Where(pet => pet.IsActive).ToList();
    }

    /// <summary>Muestra en el formulario el cliente seleccionado y carga sus mascotas.</summary>
    private void DgvClients_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvClients.CurrentRow?.DataBoundItem is not Client client)
        {
            return;
        }

        _selectedClientId = client.Id;
        txtClientName.Text = client.Name;
        txtClientPhone.Text = client.Phone;
        txtClientEmail.Text = client.Email;
        txtClientAddress.Text = client.Address;
        BindCombo(cmbClient, client.Id);
        _ = SafeAsync(() => LoadPetsAsync(client.Id));
    }

    /// <summary>Muestra en el formulario la mascota seleccionada.</summary>
    private void DgvPets_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvPets.CurrentRow?.DataBoundItem is not Pet pet)
        {
            return;
        }

        _selectedPetId = pet.Id;
        txtPetName.Text = pet.Name;
        txtSpecies.Text = pet.Species;
        txtBreed.Text = pet.Breed;
        dtpBirthDate.Value = pet.BirthDate.HasValue
            ? pet.BirthDate.Value.ToDateTime(TimeOnly.MinValue)
            : DateTime.Today;
        BindCombo(cmbPet, pet.Id);
    }

    /// <summary>Limpia el formulario para capturar un cliente nuevo.</summary>
    private void BtnNewClient_Click(object? sender, EventArgs e)
    {
        _selectedClientId = 0;
        txtClientName.Clear();
        txtClientPhone.Clear();
        txtClientEmail.Clear();
        txtClientAddress.Clear();
        dgvClients.ClearSelection();
    }

    /// <summary>Valida y guarda (alta o cambio) el cliente del formulario.</summary>
    private async Task SaveClientAsync()
    {
        try
        {
            var client = new Client(
                _selectedClientId, txtClientName.Text.Trim(), txtClientPhone.Text.Trim(),
                txtClientEmail.Text.Trim(), txtClientAddress.Text.Trim(), true);

            IReadOnlyList<string> errors = BusinessValidator.ValidateClient(client);
            if (errors.Count > 0)
            {
                ShowWarning(_localizer.T(errors[0]));
                return;
            }

            if (client.Id == 0)
            {
                _selectedClientId = await _clientRepository.CreateAsync(client);
            }
            else if (!await _clientRepository.UpdateAsync(client))
            {
                throw new BusinessRuleException("Msg.RecordNotFound");
            }

            await LoadClientsAsync();
            ShowInfo(_localizer.T("Msg.Saved"));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Da de baja lógica al cliente seleccionado, previa confirmación.</summary>
    private async Task DeleteClientAsync()
    {
        if (_selectedClientId <= 0 || !AskConfirmation())
        {
            return;
        }

        try
        {
            await _clientRepository.DeleteAsync(_selectedClientId);
            BtnNewClient_Click(this, EventArgs.Empty);
            await LoadClientsAsync();
            ShowInfo(_localizer.T("Msg.Deleted"));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Limpia el formulario para capturar una mascota nueva.</summary>
    private void BtnNewPet_Click(object? sender, EventArgs e)
    {
        _selectedPetId = 0;
        txtPetName.Clear();
        txtSpecies.Clear();
        txtBreed.Clear();
        dtpBirthDate.Value = DateTime.Today;
        dgvPets.ClearSelection();
    }

    /// <summary>Valida y guarda (alta o cambio) la mascota del formulario.</summary>
    private async Task SavePetAsync()
    {
        try
        {
            int clientId = _selectedClientId > 0 ? _selectedClientId : SelectedInt(cmbClient);
            var pet = new Pet(
                _selectedPetId, clientId, txtPetName.Text.Trim(), txtSpecies.Text.Trim(),
                txtBreed.Text.Trim(), DateOnly.FromDateTime(dtpBirthDate.Value), true);

            IReadOnlyList<string> errors = BusinessValidator.ValidatePet(pet);
            if (errors.Count > 0)
            {
                ShowWarning(_localizer.T(errors[0]));
                return;
            }

            if (pet.Id == 0)
            {
                _selectedPetId = await _petRepository.CreateAsync(pet);
            }
            else if (!await _petRepository.UpdateAsync(pet))
            {
                throw new BusinessRuleException("Msg.RecordNotFound");
            }

            await LoadPetsAsync(clientId);
            ShowInfo(_localizer.T("Msg.Saved"));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Da de baja lógica a la mascota seleccionada, previa confirmación.</summary>
    private async Task DeletePetAsync()
    {
        if (_selectedPetId <= 0 || !AskConfirmation())
        {
            return;
        }

        try
        {
            await _petRepository.DeleteAsync(_selectedPetId);
            BtnNewPet_Click(this, EventArgs.Empty);
            await LoadPetsAsync(_selectedClientId);
            ShowInfo(_localizer.T("Msg.Deleted"));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    // ---------------------------------------------------------------------
    // Tablero de auditoría
    // ---------------------------------------------------------------------

    /// <summary>Carga el tablero aplicando el filtro de estatus seleccionado (por defecto, sólo activas).</summary>
    private async Task LoadDashboardAsync()
    {
        IReadOnlyList<OrderSummary> orders = await _orderRepository.GetAllAsync();
        int filter = cmbStatusFilter.SelectedIndex;

        // Índice 0 = Activas, 1 = Todas, 2.. = cada valor de ServiceStatus en orden.
        IEnumerable<OrderSummary> visible = filter switch
        {
            <= 0 => orders.Where(order => OrderStatusRules.IsActive(order.Status)),
            1 => orders,
            _ => orders.Where(order => (int)order.Status == filter - 2)
        };

        dgvOrders.DataSource = visible.ToList();
        UpdateOrderButtons(dgvOrders.CurrentRow?.DataBoundItem as OrderSummary);
    }

    /// <summary>Habilita sólo las acciones permitidas por la máquina de estados para la orden seleccionada.</summary>
    /// <param name="order">Orden seleccionada o null.</param>
    private void UpdateOrderButtons(OrderSummary? order)
    {
        btnStartOrder.Enabled = order is not null && OrderStatusRules.CanTransition(order.Status, ServiceStatus.EnProceso);
        btnFinalize.Enabled = order is not null && OrderStatusRules.CanTransition(order.Status, ServiceStatus.Finalizada);
        btnCancelOrder.Enabled = order is not null && OrderStatusRules.CanTransition(order.Status, ServiceStatus.Cancelada);
        btnReschedule.Enabled = order is not null && OrderStatusRules.CanReschedule(order.Status);
        dtpReschedule.Enabled = btnReschedule.Enabled;
    }

    /// <summary>Traduce estatus/urgencia y aplica el código de colores del tablero.</summary>
    private void DgvOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvOrders.Rows[e.RowIndex].DataBoundItem is not OrderSummary order)
        {
            return;
        }

        if (dgvOrders.Columns[e.ColumnIndex].Name == "Status")
        {
            e.Value = _localizer.Display(order.Status);
        }
        else if (dgvOrders.Columns[e.ColumnIndex].Name == "Urgency")
        {
            e.Value = _localizer.Display(order.Urgency);
        }
        else if (dgvOrders.Columns[e.ColumnIndex].Name == "Total")
        {
            e.Value = order.Total.ToString("F2", CultureInfo.InvariantCulture);
        }

        // Código de colores por estatus; la urgencia crítica resalta sobre el estatus.
        e.CellStyle.BackColor = order.Status switch
        {
            ServiceStatus.Finalizada => Color.FromArgb(214, 239, 218),
            ServiceStatus.EnProceso => Color.FromArgb(255, 243, 205),
            ServiceStatus.Cancelada => Color.FromArgb(224, 224, 224),
            _ => Color.FromArgb(214, 231, 255)
        };

        if (order.Urgency == OrderUrgency.Critica
            && order.Status is not ServiceStatus.Finalizada and not ServiceStatus.Cancelada)
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 199, 199);
        }
    }

    /// <summary>Actualiza el panel lateral de detalle con la orden seleccionada en el tablero.</summary>
    private async Task ShowSelectedOrderDetailAsync()
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is not OrderSummary summary)
        {
            UpdateOrderButtons(null);
            return;
        }

        UpdateOrderButtons(summary);
        dtpReschedule.Value = summary.ScheduledAt;
        lblDetailClientValue.Text = summary.ClientName;
        lblDetailPetValue.Text = summary.PetName;
        lblDetailTechnicianValue.Text = summary.TechnicianName;
        lblDetailScheduledValue.Text = summary.ScheduledAt.ToString("g", CultureInfo.CurrentCulture);
        lblDetailStatusValue.Text = _localizer.Display(summary.Status);
        lblDetailUrgencyValue.Text = _localizer.Display(summary.Urgency);
        lblDetailTotalValue.Text = summary.Total.ToString("F2", CultureInfo.InvariantCulture);

        try
        {
            ServiceOrder? order = await _orderRepository.GetByIdAsync(summary.Id);
            txtDetailDiagnosis.Text = order is null
                ? summary.Diagnosis
                : summary.Diagnosis + Environment.NewLine
                  + string.Join(Environment.NewLine, order.Details.Select(detail =>
                      $"{detail.ItemName} x{detail.Quantity} = {detail.Subtotal:F2}"));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Cambia el estatus de la orden seleccionada respetando la máquina de estados.</summary>
    /// <param name="status">Estatus destino.</param>
    private async Task ChangeSelectedOrderStatusAsync(ServiceStatus status)
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is not OrderSummary summary)
        {
            ShowWarning(_localizer.T("Msg.SelectOrder"));
            return;
        }

        if (!OrderStatusRules.CanTransition(summary.Status, status))
        {
            ShowWarning(_localizer.T("Msg.InvalidTransition"));
            return;
        }

        if (status == ServiceStatus.Cancelada && !AskConfirmation(_localizer.T("Msg.ConfirmCancelOrder", summary.Folio)))
        {
            return;
        }

        try
        {
            // Se envía el estatus esperado: si otro usuario lo cambió antes, no se sobrescribe.
            bool updated = await _orderRepository.UpdateStatusAsync(summary.Id, status, summary.Status);
            await LoadDashboardAsync();
            if (updated)
            {
                ShowInfo(_localizer.T("Msg.StatusChanged", summary.Folio, _localizer.Display(status)));
            }
            else
            {
                ShowWarning(_localizer.T("Msg.ConcurrencyChanged"));
            }
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>
    /// Reprograma la orden pendiente seleccionada a la fecha/hora del selector,
    /// validando horario de atención y traslapes (excluyendo la propia orden).
    /// </summary>
    private async Task RescheduleSelectedOrderAsync()
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is not OrderSummary summary)
        {
            ShowWarning(_localizer.T("Msg.SelectOrder"));
            return;
        }

        if (!OrderStatusRules.CanReschedule(summary.Status))
        {
            ShowWarning(_localizer.T("Msg.RescheduleNotAllowed"));
            return;
        }

        try
        {
            ServiceOrder? order = await _orderRepository.GetByIdAsync(summary.Id);
            if (order is null)
            {
                ShowWarning(_localizer.T("Msg.RecordNotFound"));
                return;
            }

            int duration = AppointmentDuration;
            DateTime newStart = dtpReschedule.Value;
            ScheduleSlot candidate = _scheduleValidator.BuildCandidate(order.TechnicianId, newStart, duration, order.Id);
            if (!_scheduleValidator.IsWithinBusinessHours(candidate, _settings.OpenTime, _settings.CloseTime))
            {
                ShowWarning(_localizer.T("Msg.OutOfHours", _settings.OpenTime, _settings.CloseTime));
                return;
            }

            IReadOnlyList<ScheduleSlot> occupied = await _orderRepository.GetScheduleAsync(newStart.Date, order.TechnicianId, duration);
            if (_scheduleValidator.HasOverlap(candidate, occupied))
            {
                ShowWarning(_localizer.T("Msg.Overlap"));
                return;
            }

            if (await _orderRepository.RescheduleAsync(order.Id, order.TechnicianId, newStart, duration))
            {
                await LoadDashboardAsync();
                ShowInfo(_localizer.T("Msg.Rescheduled", summary.Folio, newStart.ToString("g", CultureInfo.CurrentCulture)));
            }
            else
            {
                ShowWarning(_localizer.T("Msg.RescheduleNotAllowed"));
            }
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Duración de cita configurada; usa el valor por defecto si es inválida.</summary>
    private int AppointmentDuration
        => _settings.AppointmentDurationMinutes > 0 ? _settings.AppointmentDurationMinutes : ScheduleValidator.DefaultDurationMinutes;

    /// <summary>Abre la pestaña Órdenes para capturar una nueva.</summary>
    private void GoToNewOrder()
    {
        tabControl.SelectedTab = tabOrders;
        cmbClient.Focus();
    }

    // ---------------------------------------------------------------------
    // Órdenes de servicio y motor de cálculo
    // ---------------------------------------------------------------------

    /// <summary>Urgencia elegida en la lista de la orden.</summary>
    private OrderUrgency SelectedUrgency
        => Urgencies[Math.Max(0, Math.Min(cmbUrgency.SelectedIndex, Urgencies.Length - 1))];

    /// <summary>
    /// Recalcula subtotales, descuentos, recargos e impuesto con el motor polimórfico
    /// cada vez que cambian líneas, membresía, urgencia o fecha/hora de la cita.
    /// </summary>
    private void RecalculateOrder()
    {
        OrderQuote quote = _pricingEngine.Calculate(_quoteLines, chkMember.Checked, SelectedUrgency, dtpScheduled.Value);
        _orderDetails.Clear();
        foreach (OrderDetail detail in quote.Details)
        {
            _orderDetails.Add(detail);
        }

        lblSubtotalValue.Text = quote.Subtotal.ToString("F2", CultureInfo.InvariantCulture);
        lblTaxValue.Text = quote.Tax.ToString("F2", CultureInfo.InvariantCulture);
        lblTotalValue.Text = quote.Total.ToString("F2", CultureInfo.InvariantCulture);
        lblAfterHoursNotice.Text = _pricingEngine.IsAfterHours(dtpScheduled.Value) && _quoteLines.Count > 0
            ? _localizer.T("Lbl.AfterHoursApplied", _settings.AfterHoursSurchargePercent)
            : string.Empty;
    }

    /// <summary>Carga los técnicos activos.</summary>
    private async Task LoadTechniciansAsync()
    {
        IReadOnlyList<Technician> technicians = await _technicianRepository.GetActiveAsync();
        cmbTechnician.DataSource = null;
        cmbTechnician.DisplayMember = nameof(Technician.Name);
        cmbTechnician.ValueMember = nameof(Technician.Id);
        cmbTechnician.DataSource = technicians;
    }

    /// <summary>Carga el catálogo en la tabla y en la lista de la orden.</summary>
    private async Task LoadCatalogAsync()
    {
        _catalogCache = (await _catalogRepository.GetAllAsync()).ToList();
        dgvCatalog.DataSource = _catalogCache;
        cmbCatalogItem.DataSource = null;
        cmbCatalogItem.DisplayMember = nameof(CatalogItem.Name);
        cmbCatalogItem.ValueMember = nameof(CatalogItem.Id);
        cmbCatalogItem.DataSource = _catalogCache.Where(item => item.IsActive).ToList();
    }

    /// <summary>Agrega a la orden el artículo seleccionado (sumando si ya existe).</summary>
    private void BtnAddItem_Click(object? sender, EventArgs e)
    {
        if (cmbCatalogItem.SelectedValue is not int itemId
            || !int.TryParse(txtQuantity.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity)
            || quantity <= 0)
        {
            ShowWarning(_localizer.T("Msg.SelectItem"));
            return;
        }

        CatalogItem? item = _catalogCache.FirstOrDefault(catalogItem => catalogItem.Id == itemId);
        if (item is null)
        {
            ShowWarning(_localizer.T("Msg.SelectItem"));
            return;
        }

        // Si el artículo ya está en la orden se suma la cantidad en lugar de duplicar la línea
        // (OrderDetails tiene la restricción única OrderId + CatalogItemId).
        int existingIndex = _quoteLines.FindIndex(line => line.Item.Id == item.Id);
        if (existingIndex >= 0)
        {
            QuoteLine existing = _quoteLines[existingIndex];
            _quoteLines[existingIndex] = existing with { Quantity = existing.Quantity + quantity };
        }
        else
        {
            _quoteLines.Add(new QuoteLine(item, quantity));
        }

        RecalculateOrder();
    }

    /// <summary>Quita de la orden la línea seleccionada.</summary>
    private void BtnRemoveItem_Click(object? sender, EventArgs e)
    {
        int index = dgvOrderItems.CurrentRow?.Index ?? -1;
        if (index < 0 || index >= _quoteLines.Count)
        {
            ShowWarning(_localizer.T("Msg.SelectOrder"));
            return;
        }

        _quoteLines.RemoveAt(index);
        RecalculateOrder();
    }

    /// <summary>Restablece el formulario de la orden.</summary>
    private void ClearOrderForm(object? sender, EventArgs e)
    {
        _quoteLines.Clear();
        RecalculateOrder();
        txtDiagnosis.Clear();
        txtNotes.Clear();
        txtQuantity.Text = "1";
        chkMember.Checked = false;
        dtpScheduled.Value = DateTime.Today.AddHours(9);
        if (cmbUrgency.Items.Count > 0)
        {
            cmbUrgency.SelectedIndex = 0;
        }
    }

    /// <summary>Ejecuta el algoritmo de no-solapamiento para la cita propuesta.</summary>
    /// <param name="showSuccessMessage">Muestra aviso cuando el horario está libre.</param>
    /// <returns>Verdadero si no hay conflictos.</returns>
    private async Task<bool> CheckScheduleAsync(bool showSuccessMessage)
    {
        int technicianId = SelectedInt(cmbTechnician);
        if (technicianId <= 0)
        {
            ShowWarning(_localizer.T("Val.OrderNeedsTechnician"));
            return false;
        }

        int duration = AppointmentDuration;
        ScheduleSlot candidate = _scheduleValidator.BuildCandidate(technicianId, dtpScheduled.Value, duration);

        // Paso 1: la cita completa debe caber en el horario de atención del JSON.
        if (!_scheduleValidator.IsWithinBusinessHours(candidate, _settings.OpenTime, _settings.CloseTime))
        {
            ShowWarning(_localizer.T("Msg.OutOfHours", _settings.OpenTime, _settings.CloseTime));
            return false;
        }

        // Paso 2: no debe traslaparse con otra cita activa del mismo técnico.
        IReadOnlyList<ScheduleSlot> occupied = await _orderRepository.GetScheduleAsync(
            dtpScheduled.Value.Date, technicianId, duration);

        IReadOnlyList<ScheduleSlot> conflicts = _scheduleValidator.FindConflicts(candidate, occupied);
        if (conflicts.Count > 0)
        {
            ShowWarning(_localizer.T("Msg.Overlap"));
            return false;
        }

        if (showSuccessMessage)
        {
            ShowInfo(_localizer.T("Msg.NoOverlap"));
        }

        return true;
    }

    /// <summary>Valida, verifica agenda, calcula y guarda la orden en una transacción.</summary>
    private async Task SaveOrderAsync()
    {
        try
        {
            RecalculateOrder();
            var order = new ServiceOrder(
                0, string.Empty,
                SelectedInt(cmbClient), SelectedInt(cmbPet), SelectedInt(cmbTechnician),
                dtpScheduled.Value, null, ServiceStatus.Pendiente, SelectedUrgency,
                txtDiagnosis.Text.Trim(), txtNotes.Text.Trim(), chkMember.Checked,
                _orderDetails.ToList(), 0m, 0m, 0m);

            IReadOnlyList<string> errors = BusinessValidator.ValidateOrder(order);
            if (errors.Count > 0)
            {
                ShowWarning(_localizer.T(errors[0]));
                return;
            }

            if (!await CheckScheduleAsync(showSuccessMessage: false))
            {
                return;
            }

            OrderQuote quote = _pricingEngine.Calculate(_quoteLines, chkMember.Checked, SelectedUrgency, dtpScheduled.Value);
            order = order with { Subtotal = quote.Subtotal, Tax = quote.Tax, Total = quote.Total, Details = quote.Details.ToList() };

            int id = await _orderRepository.CreateAsync(order, AppointmentDuration);
            ServiceOrder? saved = await _orderRepository.GetByIdAsync(id);
            ClearOrderForm(this, EventArgs.Empty);
            await LoadDashboardAsync();
            ShowInfo(_localizer.T("Msg.OrderSaved", saved?.Folio ?? id.ToString(CultureInfo.InvariantCulture)));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    // ---------------------------------------------------------------------
    // CSV: importación con auditoría y exportación de reportes
    // ---------------------------------------------------------------------

    /// <summary>Importa un catálogo CSV: audita, muestra vista previa y sincroniza en SQL Server.</summary>
    private async Task ImportCsvAsync()
    {
        try
        {
            using var dialog = new OpenFileDialog
            {
                Filter = _localizer.T("Dlg.CsvFilter"),
                Title = _localizer.T("Btn.ImportCsv")
            };
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            IReadOnlySet<string> existingCodes = await _catalogRepository.GetCodesAsync();
            using var reader = new StreamReader(dialog.FileName, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            CsvImportResult result = _csvImporter.Import(reader, existingCodes);

            if (result.Upserts.Count == 0)
            {
                ShowWarning(_localizer.T("Msg.NoPreview"));
                return;
            }

            using var preview = new ImportPreviewForm(result, _localizer);
            if (preview.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (!AskConfirmation(_localizer.T("Msg.ImportConfirm", result.Upserts.Count, result.Errors.Count)))
            {
                return;
            }

            int affected = await _catalogRepository.SynchronizeAsync(result.Upserts);
            await LoadCatalogAsync();
            ShowInfo(_localizer.T("Msg.ImportDone") + $" ({affected})");
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Exporta a CSV las órdenes finalizadas.</summary>
    private async Task ExportClosedOrdersAsync()
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = _localizer.T("Dlg.CsvFilter"),
                FileName = _localizer.T("Dlg.ClosedOrdersFile")
            };
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true));
            int count = _csvExporter.ExportClosedOrders(
                await _orderRepository.GetAllAsync(), writer, _settings.Currency);
            ShowInfo(_localizer.T("Msg.ExportDone") + $" ({count})");
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Exporta a CSV el corte de caja del día.</summary>
    private async Task ExportCashReportAsync()
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = _localizer.T("Dlg.CsvFilter"),
                FileName = _localizer.T("Dlg.CashReportFile", DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture))
            };
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true));
            int count = _csvExporter.ExportDailyCashReport(
                await _orderRepository.GetAllAsync(), DateTime.Today, writer, _settings.Currency);
            ShowInfo(_localizer.T("Msg.ExportDone") + $" ({count})");
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    // ---------------------------------------------------------------------
    // Configuración
    // ---------------------------------------------------------------------

    /// <summary>
    /// Lee el panel de configuración, valida cada campo con <see cref="BusinessValidator.ValidateSettings"/>
    /// y, si todo es correcto, guarda en appsettings.json y reconstruye los servicios.
    /// </summary>
    private async Task SaveSettingsAsync()
    {
        try
        {
            // Los campos numéricos se leen con TryParse: un campo vacío ya no lanza excepción.
            if (!TryReadInt(txtExpressSurcharge, out int expressSurcharge)
                || !TryReadInt(txtCriticalSurcharge, out int criticalSurcharge)
                || !TryReadInt(txtVolumeThreshold, out int volumeThreshold)
                || !TryReadInt(txtAppointmentDuration, out int appointmentDuration)
                || !TryReadInt(txtAfterHoursSurcharge, out int afterHoursSurcharge)
                || !TryReadDecimal(txtTaxRate, out decimal taxRate)
                || !TryReadDecimal(txtWarrantyDiscount, out decimal warrantyDiscount)
                || !TryReadDecimal(txtMemberDiscount, out decimal memberDiscount)
                || !TryReadDecimal(txtVolumeDiscount, out decimal volumeDiscount))
            {
                ShowWarning(_localizer.T("Msg.InvalidInput"));
                return;
            }

            AppSettings candidate = _settingsService.Clone(_settings);
            candidate.BusinessName = txtBusinessName.Text.Trim();
            candidate.TaxRate = taxRate;
            candidate.OpenTime = txtOpenTime.Text.Trim();
            candidate.CloseTime = txtCloseTime.Text.Trim();
            candidate.Currency = txtCurrency.Text.Trim().ToUpperInvariant();
            candidate.Language = cmbDefaultLanguage.SelectedIndex == 1 ? "en" : "es";
            candidate.ConnectionString = txtConnection.Text.Trim();
            candidate.ExpressSurchargePercent = expressSurcharge;
            candidate.CriticalUrgencySurchargePercent = criticalSurcharge;
            candidate.WarrantyDiscountRate = warrantyDiscount;
            candidate.MembershipDiscountRate = memberDiscount;
            candidate.VolumeDiscountThreshold = volumeThreshold;
            candidate.VolumeDiscountRate = volumeDiscount;
            candidate.AppointmentDurationMinutes = appointmentDuration;
            candidate.AfterHoursStartTime = txtAfterHoursStart.Text.Trim();
            candidate.AfterHoursSurchargePercent = afterHoursSurcharge;
            candidate.WeekendCountsAsAfterHours = chkWeekendAfterHours.Checked;

            IReadOnlyList<string> errors = BusinessValidator.ValidateSettings(candidate);
            if (errors.Count > 0)
            {
                ShowWarning(string.Join(Environment.NewLine, errors.Select(error => _localizer.T(error))));
                return;
            }

            _settingsService.Save(candidate, _settingsPath);
            _settings = candidate;
            RebuildServices();
            FillSettingsControls();
            _localizer.SetLanguage(candidate.Language);
            ApplyLanguage();
            await LoadAllAsync();
            ShowInfo(_localizer.T("Msg.SettingsSaved"));
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>Prueba la cadena de conexión escrita en el panel de configuración.</summary>
    private async Task TestConnectionAsync()
    {
        try
        {
            await new SqlConnectionFactory(txtConnection.Text.Trim()).TestAsync();
            ShowInfo(_localizer.T("Msg.ConnectionOk"));
        }
        catch (Exception exception)
        {
            ShowError(_localizer.T("Msg.ConnectionFail", exception.Message));
        }
    }

    // ---------------------------------------------------------------------
    // Utilidades de UI
    // ---------------------------------------------------------------------

    /// <summary>Devuelve el valor entero seleccionado de una lista o 0.</summary>
    private static int SelectedInt(ComboBox combo)
        => combo.SelectedValue is int value ? value : 0;

    /// <summary>Selecciona un valor en una lista enlazada.</summary>
    private static void BindCombo(ComboBox combo, int value)
    {
        if (combo.DataSource is not null)
        {
            combo.SelectedValue = value;
        }
    }

    /// <summary>Lee un entero de un cuadro de texto sin lanzar excepciones.</summary>
    /// <param name="textBox">Cuadro de texto origen.</param>
    /// <param name="value">Valor leído.</param>
    /// <returns>Verdadero si el texto es un entero válido.</returns>
    private static bool TryReadInt(TextBox textBox, out int value)
        => int.TryParse(textBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);

    /// <summary>Lee un decimal aceptando punto o coma como separador.</summary>
    /// <param name="textBox">Cuadro de texto origen.</param>
    /// <param name="value">Valor leído.</param>
    /// <returns>Verdadero si el texto es un decimal válido.</returns>
    private static bool TryReadDecimal(TextBox textBox, out decimal value)
        => decimal.TryParse(textBox.Text.Trim().Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

    /// <summary>Traduce valores booleanos y tipos, y da formato a precios en las tablas.</summary>
    private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        DataGridView grid = (DataGridView)sender!;
        if (e.RowIndex < 0)
        {
            return;
        }

        string columnName = grid.Columns[e.ColumnIndex].Name;
        if (columnName == "IsActive")
        {
            bool active = e.Value is bool value && value;
            e.Value = _localizer.Language == "en" ? (active ? "Yes" : "No") : (active ? "Sí" : "No");
        }
        else if (columnName == "Kind" && e.Value is ServiceKind kind)
        {
            e.Value = _localizer.Display(kind);
        }
        else if (columnName == "Price" && e.Value is decimal price)
        {
            e.Value = price.ToString("F2", CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Evento de teclado: sólo permite dígitos.</summary>
    private static void DigitsOnlyKeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    /// <summary>Evento de teclado: permite dígitos y un separador decimal.</summary>
    private static void DecimalKeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)
            && e.KeyChar != '.' && e.KeyChar != ',')
        {
            e.Handled = true;
        }
    }

    /// <summary>Muestra una pregunta Sí/No traducida.</summary>
    private bool AskConfirmation(string? message = null)
        => MessageBox.Show(
               message ?? _localizer.T("Msg.ConfirmDelete"),
               _localizer.T("Msg.Title.Question"),
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Muestra un mensaje informativo traducido.</summary>
    private void ShowInfo(string message)
        => MessageBox.Show(message, _localizer.T("Msg.Title.Info"), MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Muestra una advertencia traducida.</summary>
    private void ShowWarning(string message)
        => MessageBox.Show(message, _localizer.T("Msg.Title.Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>
    /// Ejecuta una operación asíncrona disparada por un evento y muestra cualquier
    /// error en un cuadro de diálogo, evitando que una falla de SQL Server cierre la aplicación.
    /// </summary>
    /// <param name="operation">Operación a ejecutar.</param>
    private async Task SafeAsync(Func<Task> operation)
    {
        try
        {
            await operation();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    /// <summary>
    /// Muestra un error al usuario. Las reglas de negocio se muestran como advertencia
    /// traducida; los errores de SQL Server incluyen una pista de solución.
    /// </summary>
    /// <param name="exception">Excepción capturada.</param>
    private void ShowError(Exception exception)
    {
        if (exception is BusinessRuleException rule)
        {
            ShowWarning(_localizer.T(rule.ResourceKey));
            return;
        }

        string detail = exception.Message;
        bool isSqlError = exception is SqlException
            || detail.Contains("SQL Server", StringComparison.OrdinalIgnoreCase);

        if (isSqlError)
        {
            string hint = detail.Contains("login failed", StringComparison.OrdinalIgnoreCase)
                || detail.Contains("error de inicio de sesión", StringComparison.OrdinalIgnoreCase)
                    ? _localizer.T("Msg.SqlHintLogin")
                    : _localizer.T("Msg.SqlHintDatabase");

            detail += $"{Environment.NewLine}{Environment.NewLine}{hint}";
        }

        MessageBox.Show(
            $"{_localizer.T("Msg.SaveError")}{Environment.NewLine}{detail}",
            _localizer.T("Msg.Title.Error"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    /// <summary>Muestra un mensaje de error.</summary>
    private void ShowError(string message)
        => MessageBox.Show(message, _localizer.T("Msg.Title.Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
}
