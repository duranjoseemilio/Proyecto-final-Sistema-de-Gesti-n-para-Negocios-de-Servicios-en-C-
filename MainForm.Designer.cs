#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace VetCare.UI;

public partial class MainForm
{
    /// <summary>Contenedor de componentes del diseñador.</summary>
    private System.ComponentModel.IContainer? components;

    /// <summary>Control menuStrip (MenuStrip).</summary>
    private MenuStrip menuStrip = null!;
    /// <summary>Control mnuArchivo (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuArchivo = null!;
    /// <summary>Control mnuVer (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuVer = null!;
    /// <summary>Control mnuHerramientas (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuHerramientas = null!;
    /// <summary>Control mnuAyuda (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuAyuda = null!;
    /// <summary>Control mnuSalir (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuSalir = null!;
    /// <summary>Control mnuImportar (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuImportar = null!;
    /// <summary>Control mnuExportarOrdenes (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuExportarOrdenes = null!;
    /// <summary>Control mnuExportarCorte (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuExportarCorte = null!;
    /// <summary>Control mnuConfiguracion (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuConfiguracion = null!;
    /// <summary>Control mnuIdioma (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuIdioma = null!;
    /// <summary>Control mnuAcercaDe (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuAcercaDe = null!;
    /// <summary>Control mnuEspanol (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuEspanol = null!;
    /// <summary>Control mnuIngles (ToolStripMenuItem).</summary>
    private ToolStripMenuItem mnuIngles = null!;

    /// <summary>Control toolStrip (ToolStrip).</summary>
    private ToolStrip toolStrip = null!;
    /// <summary>Control tsbImportar (ToolStripButton).</summary>
    private ToolStripButton tsbImportar = null!;
    /// <summary>Control tsbExportar (ToolStripButton).</summary>
    private ToolStripButton tsbExportar = null!;
    /// <summary>Control tsbActualizar (ToolStripButton).</summary>
    private ToolStripButton tsbActualizar = null!;
    /// <summary>Control tsbNuevaOrden (ToolStripButton).</summary>
    private ToolStripButton tsbNuevaOrden = null!;
    /// <summary>Control tslIdioma (ToolStripLabel).</summary>
    private ToolStripLabel tslIdioma = null!;
    /// <summary>Control tscbIdioma (ToolStripComboBox).</summary>
    private ToolStripComboBox tscbIdioma = null!;

    /// <summary>Control tabControl (TabControl).</summary>
    private TabControl tabControl = null!;
    /// <summary>Control tabDashboard (TabPage).</summary>
    private TabPage tabDashboard = null!;
    /// <summary>Control tabClients (TabPage).</summary>
    private TabPage tabClients = null!;
    /// <summary>Control tabCatalog (TabPage).</summary>
    private TabPage tabCatalog = null!;
    /// <summary>Control tabOrders (TabPage).</summary>
    private TabPage tabOrders = null!;
    /// <summary>Control tabConfig (TabPage).</summary>
    private TabPage tabConfig = null!;

    /// <summary>Control lblActiveOrders (Label).</summary>
    private Label lblActiveOrders = null!;
    /// <summary>Control dgvOrders (DataGridView).</summary>
    private DataGridView dgvOrders = null!;
    /// <summary>Control btnRefresh (Button).</summary>
    private Button btnRefresh = null!;
    /// <summary>Control btnNewOrder (Button).</summary>
    private Button btnNewOrder = null!;
    /// <summary>Control btnFinalize (Button).</summary>
    private Button btnFinalize = null!;
    /// <summary>Control btnCancelOrder (Button).</summary>
    private Button btnCancelOrder = null!;
    /// <summary>Control btnStartOrder (Button).</summary>
    private Button btnStartOrder = null!;
    /// <summary>Control btnReschedule (Button).</summary>
    private Button btnReschedule = null!;
    /// <summary>Control dtpReschedule (DateTimePicker).</summary>
    private DateTimePicker dtpReschedule = null!;
    /// <summary>Control lblStatusFilter (Label).</summary>
    private Label lblStatusFilter = null!;
    /// <summary>Control cmbStatusFilter (ComboBox).</summary>
    private ComboBox cmbStatusFilter = null!;
    /// <summary>Control lblAppointmentDuration (Label).</summary>
    private Label lblAppointmentDuration = null!;
    /// <summary>Control txtAppointmentDuration (TextBox).</summary>
    private TextBox txtAppointmentDuration = null!;
    /// <summary>Control lblAfterHoursStart (Label).</summary>
    private Label lblAfterHoursStart = null!;
    /// <summary>Control txtAfterHoursStart (TextBox).</summary>
    private TextBox txtAfterHoursStart = null!;
    /// <summary>Control lblAfterHoursSurcharge (Label).</summary>
    private Label lblAfterHoursSurcharge = null!;
    /// <summary>Control txtAfterHoursSurcharge (TextBox).</summary>
    private TextBox txtAfterHoursSurcharge = null!;
    /// <summary>Control chkWeekendAfterHours (CheckBox).</summary>
    private CheckBox chkWeekendAfterHours = null!;
    /// <summary>Control lblAfterHoursNotice (Label).</summary>
    private Label lblAfterHoursNotice = null!;
    /// <summary>Control grpDetail (GroupBox).</summary>
    private GroupBox grpDetail = null!;
    /// <summary>Control lblDetailClient (Label).</summary>
    private Label lblDetailClient = null!;
    /// <summary>Control lblDetailClientValue (Label).</summary>
    private Label lblDetailClientValue = null!;
    /// <summary>Control lblDetailPet (Label).</summary>
    private Label lblDetailPet = null!;
    /// <summary>Control lblDetailPetValue (Label).</summary>
    private Label lblDetailPetValue = null!;
    /// <summary>Control lblDetailTechnician (Label).</summary>
    private Label lblDetailTechnician = null!;
    /// <summary>Control lblDetailTechnicianValue (Label).</summary>
    private Label lblDetailTechnicianValue = null!;
    /// <summary>Control lblDetailScheduled (Label).</summary>
    private Label lblDetailScheduled = null!;
    /// <summary>Control lblDetailScheduledValue (Label).</summary>
    private Label lblDetailScheduledValue = null!;
    /// <summary>Control lblDetailStatus (Label).</summary>
    private Label lblDetailStatus = null!;
    /// <summary>Control lblDetailStatusValue (Label).</summary>
    private Label lblDetailStatusValue = null!;
    /// <summary>Control lblDetailUrgency (Label).</summary>
    private Label lblDetailUrgency = null!;
    /// <summary>Control lblDetailUrgencyValue (Label).</summary>
    private Label lblDetailUrgencyValue = null!;
    /// <summary>Control lblDetailDiagnosis (Label).</summary>
    private Label lblDetailDiagnosis = null!;
    /// <summary>Control txtDetailDiagnosis (TextBox).</summary>
    private TextBox txtDetailDiagnosis = null!;
    /// <summary>Control lblDetailTotal (Label).</summary>
    private Label lblDetailTotal = null!;
    /// <summary>Control lblDetailTotalValue (Label).</summary>
    private Label lblDetailTotalValue = null!;

    /// <summary>Control grpClient (GroupBox).</summary>
    private GroupBox grpClient = null!;
    /// <summary>Control lblClientName (Label).</summary>
    private Label lblClientName = null!;
    /// <summary>Control txtClientName (TextBox).</summary>
    private TextBox txtClientName = null!;
    /// <summary>Control lblClientPhone (Label).</summary>
    private Label lblClientPhone = null!;
    /// <summary>Control txtClientPhone (TextBox).</summary>
    private TextBox txtClientPhone = null!;
    /// <summary>Control lblClientEmail (Label).</summary>
    private Label lblClientEmail = null!;
    /// <summary>Control txtClientEmail (TextBox).</summary>
    private TextBox txtClientEmail = null!;
    /// <summary>Control lblClientAddress (Label).</summary>
    private Label lblClientAddress = null!;
    /// <summary>Control txtClientAddress (TextBox).</summary>
    private TextBox txtClientAddress = null!;
    /// <summary>Control lblSearch (Label).</summary>
    private Label lblSearch = null!;
    /// <summary>Control txtSearch (TextBox).</summary>
    private TextBox txtSearch = null!;
    /// <summary>Control btnNewClient (Button).</summary>
    private Button btnNewClient = null!;
    /// <summary>Control btnSaveClient (Button).</summary>
    private Button btnSaveClient = null!;
    /// <summary>Control btnDeleteClient (Button).</summary>
    private Button btnDeleteClient = null!;
    /// <summary>Control dgvClients (DataGridView).</summary>
    private DataGridView dgvClients = null!;
    /// <summary>Control grpPet (GroupBox).</summary>
    private GroupBox grpPet = null!;
    /// <summary>Control lblPetName (Label).</summary>
    private Label lblPetName = null!;
    /// <summary>Control txtPetName (TextBox).</summary>
    private TextBox txtPetName = null!;
    /// <summary>Control lblSpecies (Label).</summary>
    private Label lblSpecies = null!;
    /// <summary>Control txtSpecies (TextBox).</summary>
    private TextBox txtSpecies = null!;
    /// <summary>Control lblBreed (Label).</summary>
    private Label lblBreed = null!;
    /// <summary>Control txtBreed (TextBox).</summary>
    private TextBox txtBreed = null!;
    /// <summary>Control lblBirthDate (Label).</summary>
    private Label lblBirthDate = null!;
    /// <summary>Control dtpBirthDate (DateTimePicker).</summary>
    private DateTimePicker dtpBirthDate = null!;
    /// <summary>Control btnNewPet (Button).</summary>
    private Button btnNewPet = null!;
    /// <summary>Control btnSavePet (Button).</summary>
    private Button btnSavePet = null!;
    /// <summary>Control btnDeletePet (Button).</summary>
    private Button btnDeletePet = null!;
    /// <summary>Control dgvPets (DataGridView).</summary>
    private DataGridView dgvPets = null!;

    /// <summary>Control btnImportCsv (Button).</summary>
    private Button btnImportCsv = null!;
    /// <summary>Control btnExportOrdersCsv (Button).</summary>
    private Button btnExportOrdersCsv = null!;
    /// <summary>Control btnExportCashCsv (Button).</summary>
    private Button btnExportCashCsv = null!;
    /// <summary>Control dgvCatalog (DataGridView).</summary>
    private DataGridView dgvCatalog = null!;

    /// <summary>Control grpNewOrder (GroupBox).</summary>
    private GroupBox grpNewOrder = null!;
    /// <summary>Control cmbClient (ComboBox).</summary>
    private ComboBox cmbClient = null!;
    /// <summary>Control cmbPet (ComboBox).</summary>
    private ComboBox cmbPet = null!;
    /// <summary>Control cmbTechnician (ComboBox).</summary>
    private ComboBox cmbTechnician = null!;
    /// <summary>Control dtpScheduled (DateTimePicker).</summary>
    private DateTimePicker dtpScheduled = null!;
    /// <summary>Control cmbUrgency (ComboBox).</summary>
    private ComboBox cmbUrgency = null!;
    /// <summary>Control chkMember (CheckBox).</summary>
    private CheckBox chkMember = null!;
    /// <summary>Control txtDiagnosis (TextBox).</summary>
    private TextBox txtDiagnosis = null!;
    /// <summary>Control cmbCatalogItem (ComboBox).</summary>
    private ComboBox cmbCatalogItem = null!;
    /// <summary>Control txtQuantity (TextBox).</summary>
    private TextBox txtQuantity = null!;
    /// <summary>Control btnAddItem (Button).</summary>
    private Button btnAddItem = null!;
    /// <summary>Control btnRemoveItem (Button).</summary>
    private Button btnRemoveItem = null!;
    /// <summary>Control btnValidateSchedule (Button).</summary>
    private Button btnValidateSchedule = null!;
    /// <summary>Control btnSaveOrder (Button).</summary>
    private Button btnSaveOrder = null!;
    /// <summary>Control txtNotes (TextBox).</summary>
    private TextBox txtNotes = null!;
    /// <summary>Control btnClearOrder (Button).</summary>
    private Button btnClearOrder = null!;
    /// <summary>Control dgvOrderItems (DataGridView).</summary>
    private DataGridView dgvOrderItems = null!;
    /// <summary>Control lblSubtotal (Label).</summary>
    private Label lblSubtotal = null!;
    /// <summary>Control lblSubtotalValue (Label).</summary>
    private Label lblSubtotalValue = null!;
    /// <summary>Control lblTax (Label).</summary>
    private Label lblTax = null!;
    /// <summary>Control lblTaxValue (Label).</summary>
    private Label lblTaxValue = null!;
    /// <summary>Control lblTotal (Label).</summary>
    private Label lblTotal = null!;
    /// <summary>Control lblTotalValue (Label).</summary>
    private Label lblTotalValue = null!;

    /// <summary>Control lblBusinessName (Label).</summary>
    private Label lblBusinessName = null!;
    /// <summary>Control txtBusinessName (TextBox).</summary>
    private TextBox txtBusinessName = null!;
    /// <summary>Control lblTaxRate (Label).</summary>
    private Label lblTaxRate = null!;
    /// <summary>Control txtTaxRate (TextBox).</summary>
    private TextBox txtTaxRate = null!;
    /// <summary>Control lblOpenTime (Label).</summary>
    private Label lblOpenTime = null!;
    /// <summary>Control txtOpenTime (TextBox).</summary>
    private TextBox txtOpenTime = null!;
    /// <summary>Control lblCloseTime (Label).</summary>
    private Label lblCloseTime = null!;
    /// <summary>Control txtCloseTime (TextBox).</summary>
    private TextBox txtCloseTime = null!;
    /// <summary>Control lblCurrency (Label).</summary>
    private Label lblCurrency = null!;
    /// <summary>Control txtCurrency (TextBox).</summary>
    private TextBox txtCurrency = null!;
    /// <summary>Control lblDefaultLanguage (Label).</summary>
    private Label lblDefaultLanguage = null!;
    /// <summary>Control cmbDefaultLanguage (ComboBox).</summary>
    private ComboBox cmbDefaultLanguage = null!;
    /// <summary>Control lblConnection (Label).</summary>
    private Label lblConnection = null!;
    /// <summary>Control txtConnection (TextBox).</summary>
    private TextBox txtConnection = null!;
    /// <summary>Control lblExpressSurcharge (Label).</summary>
    private Label lblExpressSurcharge = null!;
    /// <summary>Control txtExpressSurcharge (TextBox).</summary>
    private TextBox txtExpressSurcharge = null!;
    /// <summary>Control lblCriticalSurcharge (Label).</summary>
    private Label lblCriticalSurcharge = null!;
    /// <summary>Control txtCriticalSurcharge (TextBox).</summary>
    private TextBox txtCriticalSurcharge = null!;
    /// <summary>Control lblWarrantyDiscount (Label).</summary>
    private Label lblWarrantyDiscount = null!;
    /// <summary>Control txtWarrantyDiscount (TextBox).</summary>
    private TextBox txtWarrantyDiscount = null!;
    /// <summary>Control lblMemberDiscount (Label).</summary>
    private Label lblMemberDiscount = null!;
    /// <summary>Control txtMemberDiscount (TextBox).</summary>
    private TextBox txtMemberDiscount = null!;
    /// <summary>Control lblVolumeThreshold (Label).</summary>
    private Label lblVolumeThreshold = null!;
    /// <summary>Control txtVolumeThreshold (TextBox).</summary>
    private TextBox txtVolumeThreshold = null!;
    /// <summary>Control lblVolumeDiscount (Label).</summary>
    private Label lblVolumeDiscount = null!;
    /// <summary>Control txtVolumeDiscount (TextBox).</summary>
    private TextBox txtVolumeDiscount = null!;
    /// <summary>Control btnSaveSettings (Button).</summary>
    private Button btnSaveSettings = null!;
    /// <summary>Control btnTestConnection (Button).</summary>
    private Button btnTestConnection = null!;

    /// <summary>Libera los recursos no administrados del formulario.</summary>
    /// <param name="disposing">Indica si se liberan también los componentes administrados.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Construye todos los controles del formulario principal.</summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();
        // Escalado por fuente: en pantallas al 125 % o 150 % los controles crecen junto
        // con el texto y las etiquetas no se recortan.
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        Text = "VetCareManager";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 820);
        MinimumSize = new Size(1100, 700);
        BackColor = Color.FromArgb(245, 247, 250);

        menuStrip = new MenuStrip { Dock = DockStyle.Top };
        mnuArchivo = new ToolStripMenuItem { Tag = "Menu.Archivo" };
        mnuVer = new ToolStripMenuItem { Tag = "Menu.Ver" };
        mnuHerramientas = new ToolStripMenuItem { Tag = "Menu.Herramientas" };
        mnuAyuda = new ToolStripMenuItem { Tag = "Menu.Ayuda" };
        mnuSalir = new ToolStripMenuItem { Tag = "Menu.Salir" };
        mnuImportar = new ToolStripMenuItem { Tag = "Menu.Importar" };
        mnuExportarOrdenes = new ToolStripMenuItem { Tag = "Menu.ExportarOrdenes" };
        mnuExportarCorte = new ToolStripMenuItem { Tag = "Menu.ExportarCorte" };
        mnuConfiguracion = new ToolStripMenuItem { Tag = "Menu.Configuracion" };
        mnuIdioma = new ToolStripMenuItem { Tag = "Menu.Idioma" };
        mnuAcercaDe = new ToolStripMenuItem { Tag = "Menu.AcercaDe" };
        mnuEspanol = new ToolStripMenuItem { Text = "Español" };
        mnuIngles = new ToolStripMenuItem { Text = "English" };
        mnuIdioma.DropDownItems.AddRange(new ToolStripItem[] { mnuEspanol, mnuIngles });
        mnuArchivo.DropDownItems.AddRange(new ToolStripItem[] { mnuImportar, mnuExportarOrdenes, mnuExportarCorte, mnuSalir });
        mnuVer.DropDownItems.AddRange(new ToolStripItem[] { mnuIdioma });
        mnuHerramientas.DropDownItems.AddRange(new ToolStripItem[] { mnuConfiguracion });
        mnuAyuda.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe });
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuArchivo, mnuVer, mnuHerramientas, mnuAyuda });

        toolStrip = new ToolStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden };
        tsbImportar = new ToolStripButton { Tag = "Tool.Importar", DisplayStyle = ToolStripItemDisplayStyle.Text };
        tsbExportar = new ToolStripButton { Tag = "Tool.Exportar", DisplayStyle = ToolStripItemDisplayStyle.Text };
        tsbActualizar = new ToolStripButton { Tag = "Tool.Actualizar", DisplayStyle = ToolStripItemDisplayStyle.Text };
        tsbNuevaOrden = new ToolStripButton { Tag = "Tool.NuevaOrden", DisplayStyle = ToolStripItemDisplayStyle.Text };
        tslIdioma = new ToolStripLabel { Tag = "Tool.Idioma" };
        tscbIdioma = new ToolStripComboBox { Width = 110 };
        tscbIdioma.Items.AddRange(new object[] { "Español", "English" });
        tscbIdioma.SelectedIndex = 0;
        toolStrip.Items.AddRange(new ToolStripItem[] { tsbImportar, tsbExportar, tsbActualizar, tsbNuevaOrden, new ToolStripSeparator(), tslIdioma, tscbIdioma });

        tabControl = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
        tabDashboard = new TabPage { Tag = "Tab.Dashboard", Padding = new Padding(8) };
        tabClients = new TabPage { Tag = "Tab.Clientes", Padding = new Padding(8) };
        tabCatalog = new TabPage { Tag = "Tab.Catalogo", Padding = new Padding(8) };
        tabOrders = new TabPage { Tag = "Tab.Ordenes", Padding = new Padding(8) };
        tabConfig = new TabPage { Tag = "Tab.Config", Padding = new Padding(8), AutoScroll = true };
        tabControl.TabPages.AddRange(new[] { tabDashboard, tabClients, tabCatalog, tabOrders, tabConfig });

        BuildDashboard();
        BuildClients();
        BuildCatalog();
        BuildOrders();
        BuildSettings();

        Controls.Add(tabControl);
        Controls.Add(toolStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Construye la pestaña Tablero: tabla de órdenes, filtro, acciones y panel de detalle.</summary>
    private void BuildDashboard()
    {
        lblActiveOrders = NewLabel("Lbl.Orders.Active", 12, 12, 400);
        dgvOrders = NewGrid("dgvOrders", 12, 38, 1230, 320);
        AddColumn(dgvOrders, "Folio", "Col.Folio", "Folio", 130);
        AddColumn(dgvOrders, "ScheduledAt", "Col.Scheduled", "ScheduledAt", 150);
        AddColumn(dgvOrders, "ClientName", "Col.Client", "ClientName", 170);
        AddColumn(dgvOrders, "PetName", "Col.Pet", "PetName", 120);
        AddColumn(dgvOrders, "TechnicianName", "Col.Technician", "TechnicianName", 170);
        AddColumn(dgvOrders, "Status", "Col.Status", "Status", 120);
        AddColumn(dgvOrders, "Urgency", "Col.Urgency", "Urgency", 110);
        AddColumn(dgvOrders, "Diagnosis", "Col.Diagnosis", "Diagnosis", 170);
        AddColumn(dgvOrders, "Total", "Col.Total", "Total", 100);
        dgvOrders.Columns["ScheduledAt"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        dgvOrders.Columns["Diagnosis"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        tabDashboard.Controls.AddRange(new Control[] { lblActiveOrders, dgvOrders });

        lblStatusFilter = NewLabel("Lbl.Filter", 840, 12, 90);
        cmbStatusFilter = NewCombo(932, 8, 310);
        tabDashboard.Controls.AddRange(new Control[] { lblStatusFilter, cmbStatusFilter });

        btnRefresh = NewButton("Btn.Refresh", 12, 366, 150);
        btnNewOrder = NewButton("Btn.NewOrder", 170, 366, 130);
        btnStartOrder = NewButton("Btn.StartOrder", 308, 366, 150);
        btnFinalize = NewButton("Btn.Finalize", 466, 366, 140);
        btnCancelOrder = NewButton("Btn.CancelOrder", 614, 366, 140);
        dtpReschedule = new DateTimePicker
        {
            Location = new Point(790, 371),
            Size = new Size(170, 23),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm"
        };
        btnReschedule = NewButton("Btn.Reschedule", 968, 366, 150);
        tabDashboard.Controls.AddRange(new Control[]
        {
            btnRefresh, btnNewOrder, btnStartOrder, btnFinalize, btnCancelOrder, dtpReschedule, btnReschedule
        });

        grpDetail = new GroupBox
        {
            Tag = "Lbl.Detail",
            Location = new Point(12, 405),
            Size = new Size(1230, 340),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        lblDetailClient = NewLabel("Lbl.Client", 14, 30, 110);
        lblDetailClientValue = NewLabel(string.Empty, 140, 30, 400, bold: true);
        lblDetailPet = NewLabel("Lbl.Pet", 14, 60, 110);
        lblDetailPetValue = NewLabel(string.Empty, 140, 60, 400);
        lblDetailTechnician = NewLabel("Lbl.Technician", 14, 90, 110);
        lblDetailTechnicianValue = NewLabel(string.Empty, 140, 90, 400);
        lblDetailScheduled = NewLabel("Lbl.Scheduled", 14, 120, 110);
        lblDetailScheduledValue = NewLabel(string.Empty, 140, 120, 400);
        lblDetailStatus = NewLabel("Lbl.Status", 14, 150, 110);
        lblDetailStatusValue = NewLabel(string.Empty, 140, 150, 400);
        lblDetailUrgency = NewLabel("Lbl.Urgency", 14, 180, 110);
        lblDetailUrgencyValue = NewLabel(string.Empty, 140, 180, 400);
        lblDetailDiagnosis = NewLabel("Lbl.Diagnosis", 14, 210, 110);
        txtDetailDiagnosis = new TextBox
        {
            Location = new Point(140, 207),
            Size = new Size(1060, 70),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical
        };
        lblDetailTotal = NewLabel("Lbl.Total", 14, 290, 110);
        lblDetailTotalValue = NewLabel(string.Empty, 140, 290, 300, bold: true);
        grpDetail.Controls.AddRange(new Control[]
        {
            lblDetailClient, lblDetailClientValue, lblDetailPet, lblDetailPetValue,
            lblDetailTechnician, lblDetailTechnicianValue, lblDetailScheduled, lblDetailScheduledValue,
            lblDetailStatus, lblDetailStatusValue, lblDetailUrgency, lblDetailUrgencyValue,
            lblDetailDiagnosis, txtDetailDiagnosis, lblDetailTotal, lblDetailTotalValue
        });
        tabDashboard.Controls.Add(grpDetail);
    }

    /// <summary>Construye la pestaña Clientes y mascotas.</summary>
    private void BuildClients()
    {
        grpClient = NewGroup("Grp.Client", 12, 12, 430, 300);
        lblClientName = NewLabel("Lbl.Name", 12, 30, 90);
        txtClientName = NewTextBox(110, 27, 300);
        lblClientPhone = NewLabel("Lbl.Phone", 12, 62, 90);
        txtClientPhone = NewTextBox(110, 59, 300);
        lblClientEmail = NewLabel("Lbl.Email", 12, 94, 90);
        txtClientEmail = NewTextBox(110, 91, 300);
        lblClientAddress = NewLabel("Lbl.Address", 12, 126, 90);
        txtClientAddress = NewTextBox(110, 123, 300);
        lblSearch = NewLabel("Lbl.Search", 12, 158, 300);
        txtSearch = NewTextBox(110, 182, 300);
        btnNewClient = NewButton("Btn.NewClient", 12, 220, 125);
        btnSaveClient = NewButton("Btn.SaveClient", 145, 220, 130);
        btnDeleteClient = NewButton("Btn.DeleteClient", 283, 220, 130);
        grpClient.Controls.AddRange(new Control[]
        {
            lblClientName, txtClientName, lblClientPhone, txtClientPhone,
            lblClientEmail, txtClientEmail, lblClientAddress, txtClientAddress,
            lblSearch, txtSearch, btnNewClient, btnSaveClient, btnDeleteClient
        });

        dgvClients = NewGrid("dgvClients", 452, 12, 790, 300);
        AddColumn(dgvClients, "Name", "Col.ClientName", "Name", 210);
        AddColumn(dgvClients, "Phone", "Col.ClientPhone", "Phone", 150);
        AddColumn(dgvClients, "Email", "Col.ClientEmail", "Email", 230);
        AddColumn(dgvClients, "IsActive", "Col.ClientStatus", "IsActive", 100);

        grpPet = NewGroup("Grp.Pet", 12, 322, 430, 290);
        lblPetName = NewLabel("Lbl.PetName", 12, 30, 130);
        txtPetName = NewTextBox(145, 27, 265);
        lblSpecies = NewLabel("Lbl.Species", 12, 62, 130);
        txtSpecies = NewTextBox(145, 59, 265);
        lblBreed = NewLabel("Lbl.Breed", 12, 94, 130);
        txtBreed = NewTextBox(145, 91, 265);
        lblBirthDate = NewLabel("Lbl.BirthDate", 12, 126, 130);
        dtpBirthDate = new DateTimePicker { Location = new Point(145, 123), Size = new Size(265, 23), Format = DateTimePickerFormat.Short };
        btnNewPet = NewButton("Btn.NewPet", 12, 175, 125);
        btnSavePet = NewButton("Btn.SavePet", 145, 175, 130);
        btnDeletePet = NewButton("Btn.DeletePet", 283, 175, 130);
        grpPet.Controls.AddRange(new Control[]
        {
            lblPetName, txtPetName, lblSpecies, txtSpecies, lblBreed, txtBreed,
            lblBirthDate, dtpBirthDate, btnNewPet, btnSavePet, btnDeletePet
        });

        dgvPets = NewGrid("dgvPets", 452, 322, 790, 290);
        AddColumn(dgvPets, "Name", "Col.PetName", "Name", 180);
        AddColumn(dgvPets, "Species", "Col.Species", "Species", 150);
        AddColumn(dgvPets, "Breed", "Col.Breed", "Breed", 180);
        AddColumn(dgvPets, "BirthDate", "Col.BirthDate", "BirthDate", 140);
        AddColumn(dgvPets, "IsActive", "Col.ClientStatus", "IsActive", 100);

        tabClients.Controls.AddRange(new Control[] { grpClient, dgvClients, grpPet, dgvPets });
    }

    /// <summary>Construye la pestaña Catálogo con importación y exportación CSV.</summary>
    private void BuildCatalog()
    {
        btnImportCsv = NewButton("Btn.ImportCsv", 12, 12, 190);
        btnExportOrdersCsv = NewButton("Btn.ExportOrdersCsv", 210, 12, 230);
        btnExportCashCsv = NewButton("Btn.ExportCashCsv", 450, 12, 230);
        dgvCatalog = NewGrid("dgvCatalog", 12, 55, 1230, 690);
        AddColumn(dgvCatalog, "Code", "Col.Code", "Code", 150);
        AddColumn(dgvCatalog, "Name", "Col.ItemName", "Name", 300);
        AddColumn(dgvCatalog, "Category", "Col.Category", "Category", 180);
        AddColumn(dgvCatalog, "Price", "Col.Price", "Price", 130);
        AddColumn(dgvCatalog, "Kind", "Col.Kind", "Kind", 140);
        AddColumn(dgvCatalog, "IsActive", "Col.Active", "IsActive", 110);
        tabCatalog.Controls.AddRange(new Control[] { btnImportCsv, btnExportOrdersCsv, btnExportCashCsv, dgvCatalog });
    }

    /// <summary>Construye la pestaña Órdenes de servicio con cotización en vivo.</summary>
    private void BuildOrders()
    {
        grpNewOrder = new GroupBox
        {
            Tag = "Grp.NewOrder",
            Location = new Point(12, 12),
            Size = new Size(1230, 200),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var lblClient = NewLabel("Lbl.Client", 12, 30, 72);
        cmbClient = NewCombo(88, 27, 222);
        var lblPet = NewLabel("Lbl.Pet", 320, 30, 75);
        cmbPet = NewCombo(398, 27, 190);
        var lblTechnician = NewLabel("Lbl.Technician", 600, 30, 82);
        cmbTechnician = NewCombo(685, 27, 200);
        var lblScheduled = NewLabel("Lbl.Scheduled", 897, 30, 110);
        // Formato con hora: sin él el usuario no podía elegir la hora de la cita.
        dtpScheduled = new DateTimePicker
        {
            Location = new Point(1010, 27),
            Size = new Size(200, 23),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm"
        };
        var lblUrgency = NewLabel("Lbl.Urgency", 12, 70, 72);
        cmbUrgency = NewCombo(88, 67, 180);
        chkMember = new CheckBox { Tag = "Lbl.Member", Location = new Point(290, 70), Size = new Size(220, 22) };
        var lblDiagnosis = NewLabel("Lbl.Diagnosis", 520, 70, 90);
        txtDiagnosis = NewTextBox(615, 67, 600);
        var lblItem = NewLabel("Lbl.Item", 12, 105, 150);
        cmbCatalogItem = NewCombo(165, 102, 345);
        var lblQuantity = NewLabel("Lbl.Quantity", 520, 105, 70);
        txtQuantity = NewTextBox(595, 102, 55);
        txtQuantity.Text = "1";
        btnAddItem = NewButton("Btn.AddItem", 660, 98, 120);
        btnRemoveItem = NewButton("Btn.RemoveItem", 788, 98, 130);
        btnValidateSchedule = NewButton("Btn.ValidateSchedule", 926, 98, 150);
        btnSaveOrder = NewButton("Btn.SaveOrder", 1084, 98, 140);
        var lblNotes = NewLabel("Lbl.Notes", 12, 140, 72);
        txtNotes = NewTextBox(88, 137, 820);
        btnClearOrder = NewButton("Btn.ClearOrder", 926, 134, 298);
        grpNewOrder.Controls.AddRange(new Control[]
        {
            lblClient, cmbClient, lblPet, cmbPet, lblTechnician, cmbTechnician, lblScheduled, dtpScheduled,
            lblUrgency, cmbUrgency, chkMember, lblDiagnosis, txtDiagnosis,
            lblItem, cmbCatalogItem, lblQuantity, txtQuantity, btnAddItem, btnRemoveItem, btnValidateSchedule, btnSaveOrder,
            lblNotes, txtNotes, btnClearOrder
        });

        dgvOrderItems = NewGrid("dgvOrderItems", 12, 222, 1230, 290);
        AddColumn(dgvOrderItems, "ItemName", "Col.Item", "ItemName", 360);
        AddColumn(dgvOrderItems, "Quantity", "Col.Qty", "Quantity", 100);
        AddColumn(dgvOrderItems, "UnitPrice", "Col.UnitPrice", "UnitPrice", 140);
        AddColumn(dgvOrderItems, "Discount", "Col.Discount", "Discount", 140);
        AddColumn(dgvOrderItems, "Subtotal", "Col.Subtotal", "Subtotal", 140);

        lblSubtotal = NewLabel("Lbl.Subtotal", 700, 525, 100);
        lblSubtotalValue = NewLabel("0.00", 800, 525, 100, bold: true);
        lblTax = NewLabel("Lbl.Tax", 920, 525, 80);
        lblTaxValue = NewLabel("0.00", 1000, 525, 100);
        lblTotal = NewLabel("Lbl.Total", 1110, 525, 60);
        lblTotalValue = NewLabel("0.00", 1170, 525, 70, bold: true);

        lblAfterHoursNotice = new Label
        {
            Location = new Point(12, 525),
            Size = new Size(660, 22),
            ForeColor = Color.FromArgb(178, 73, 105),
            Font = new Font("Segoe UI", 9F, FontStyle.Italic)
        };

        tabOrders.Controls.AddRange(new Control[]
        {
            grpNewOrder, dgvOrderItems, lblAfterHoursNotice, lblSubtotal, lblSubtotalValue,
            lblTax, lblTaxValue, lblTotal, lblTotalValue
        });
    }

    /// <summary>Construye la pestaña Configuración (parámetros de appsettings.json).</summary>
    private void BuildSettings()
    {
        lblBusinessName = NewLabel("Lbl.BusinessName", 12, 30, 200);
        txtBusinessName = NewTextBox(220, 27, 400);
        lblTaxRate = NewLabel("Lbl.TaxRate", 12, 65, 200);
        txtTaxRate = NewTextBox(220, 62, 150);
        lblOpenTime = NewLabel("Lbl.OpenTime", 12, 100, 200);
        txtOpenTime = NewTextBox(220, 97, 150);
        lblCloseTime = NewLabel("Lbl.CloseTime", 12, 135, 200);
        txtCloseTime = NewTextBox(220, 132, 150);
        lblCurrency = NewLabel("Lbl.Currency", 12, 170, 200);
        txtCurrency = NewTextBox(220, 167, 150);
        lblDefaultLanguage = NewLabel("Lbl.DefaultLanguage", 12, 205, 200);
        cmbDefaultLanguage = NewCombo(220, 202, 200);
        cmbDefaultLanguage.Items.AddRange(new object[] { "Español", "English" });
        lblConnection = NewLabel("Lbl.Connection", 12, 240, 200);
        txtConnection = new TextBox
        {
            Location = new Point(220, 237),
            Size = new Size(400, 110),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };

        lblExpressSurcharge = NewLabel("Lbl.ExpressSurcharge", 660, 30, 200);
        txtExpressSurcharge = NewTextBox(870, 27, 150);
        lblCriticalSurcharge = NewLabel("Lbl.CriticalSurcharge", 660, 65, 200);
        txtCriticalSurcharge = NewTextBox(870, 62, 150);
        lblWarrantyDiscount = NewLabel("Lbl.WarrantyDiscount", 660, 100, 200);
        txtWarrantyDiscount = NewTextBox(870, 97, 150);
        lblMemberDiscount = NewLabel("Lbl.MemberDiscount", 660, 135, 200);
        txtMemberDiscount = NewTextBox(870, 132, 150);
        lblVolumeThreshold = NewLabel("Lbl.VolumeThreshold", 660, 170, 200);
        txtVolumeThreshold = NewTextBox(870, 167, 150);
        lblVolumeDiscount = NewLabel("Lbl.VolumeDiscount", 660, 205, 200);
        txtVolumeDiscount = NewTextBox(870, 202, 150);

        lblAppointmentDuration = NewLabel("Lbl.AppointmentDuration", 660, 240, 200);
        txtAppointmentDuration = NewTextBox(870, 237, 150);
        lblAfterHoursStart = NewLabel("Lbl.AfterHoursStart", 660, 275, 200);
        txtAfterHoursStart = NewTextBox(870, 272, 150);
        lblAfterHoursSurcharge = NewLabel("Lbl.AfterHoursSurcharge", 660, 310, 200);
        txtAfterHoursSurcharge = NewTextBox(870, 307, 150);
        chkWeekendAfterHours = new CheckBox { Tag = "Lbl.WeekendAfterHours", Location = new Point(870, 340), Size = new Size(330, 24) };

        btnSaveSettings = NewButton("Btn.SaveSettings", 220, 380, 220);
        btnTestConnection = NewButton("Btn.TestConnection", 460, 380, 200);

        tabConfig.Controls.AddRange(new Control[]
        {
            lblBusinessName, txtBusinessName, lblTaxRate, txtTaxRate, lblOpenTime, txtOpenTime,
            lblCloseTime, txtCloseTime, lblCurrency, txtCurrency, lblDefaultLanguage, cmbDefaultLanguage,
            lblConnection, txtConnection, lblExpressSurcharge, txtExpressSurcharge,
            lblCriticalSurcharge, txtCriticalSurcharge, lblWarrantyDiscount, txtWarrantyDiscount,
            lblMemberDiscount, txtMemberDiscount, lblVolumeThreshold, txtVolumeThreshold,
            lblVolumeDiscount, txtVolumeDiscount, lblAppointmentDuration, txtAppointmentDuration,
            lblAfterHoursStart, txtAfterHoursStart, lblAfterHoursSurcharge, txtAfterHoursSurcharge, chkWeekendAfterHours,
            btnSaveSettings, btnTestConnection
        });
    }

    /// <summary>Crea una etiqueta localizable mediante su Tag.</summary>
    private static Label NewLabel(string tag, int x, int y, int width, bool bold = false)
        => new()
        {
            Tag = tag,
            Location = new Point(x, y),
            Size = new Size(width, 22),
            Font = bold ? new Font("Segoe UI", 9F, FontStyle.Bold) : new Font("Segoe UI", 9F)
        };

    /// <summary>Crea un cuadro de texto en la posición indicada.</summary>
    private static TextBox NewTextBox(int x, int y, int width)
        => new() { Location = new Point(x, y), Size = new Size(width, 23) };

    /// <summary>Crea una lista desplegable de sólo selección.</summary>
    private static ComboBox NewCombo(int x, int y, int width)
        => new() { Location = new Point(x, y), Size = new Size(width, 23), DropDownStyle = ComboBoxStyle.DropDownList };

    /// <summary>Crea un botón localizable; su nombre deriva de la clave (p. ej. "Btn.DeleteClient" → "btnDeleteClient").</summary>
    /// <param name="tag">Clave de recurso del texto.</param>
    /// <param name="x">Posición horizontal.</param>
    /// <param name="y">Posición vertical.</param>
    /// <param name="width">Ancho.</param>
    /// <returns>Botón configurado.</returns>
    private static Button NewButton(string tag, int x, int y, int width)
        => new() { Name = "btn" + tag.Replace("Btn.", string.Empty, StringComparison.Ordinal), Tag = tag, Location = new Point(x, y), Size = new Size(width, 32) };

    /// <summary>Crea un grupo localizable mediante su Tag.</summary>
    private static GroupBox NewGroup(string tag, int x, int y, int width, int height)
        => new() { Tag = tag, Location = new Point(x, y), Size = new Size(width, height) };

    /// <summary>Crea una tabla de sólo lectura con selección de fila completa.</summary>
    private static DataGridView NewGrid(string name, int x, int y, int width, int height)
        => new()
        {
            Name = name,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            // Sólo se muestran las columnas definidas (sin Id, FinishedAt, etc. autogeneradas).
            AutoGenerateColumns = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            BackgroundColor = Color.White,
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(242, 246, 252) }
        };

    /// <summary>Agrega una columna cuyo encabezado se traduce mediante su Tag.</summary>
    private static void AddColumn(DataGridView grid, string name, string headerKey, string dataProperty, int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name,
            Tag = headerKey,
            HeaderText = headerKey,
            DataPropertyName = dataProperty,
            Width = width
        });
    }
}
