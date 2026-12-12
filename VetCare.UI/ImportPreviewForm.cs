using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VetCare.Domain;
using VetCare.Services.Csv;
using VetCare.Services.Localization;

namespace VetCare.UI;

/// <summary>
/// Diálogo de previsualización y auditoría de una importación CSV. Muestra los
/// registros que se sincronizarán y la bitácora de errores y advertencias por número de línea.
/// </summary>
public sealed class ImportPreviewForm : Form
{
    /// <summary>Proveedor de idioma activo.</summary>
    private readonly LocalizationService _localizer;
    /// <summary>Resultado de la auditoría CSV que se muestra.</summary>
    private readonly CsvImportResult _result;
    /// <summary>Tabla de registros válidos a sincronizar.</summary>
    private readonly DataGridView _dgvPreview;
    /// <summary>Tabla de la bitácora de errores y advertencias.</summary>
    private readonly DataGridView _dgvErrors;
    /// <summary>Título de la tabla de registros válidos.</summary>
    private readonly Label _lblPreview;
    /// <summary>Título de la bitácora.</summary>
    private readonly Label _lblErrors;
    /// <summary>Botón que confirma la sincronización.</summary>
    private readonly Button _btnConfirm;
    /// <summary>Botón que cancela la importación.</summary>
    private readonly Button _btnCancel;

    /// <summary>Fila mostrada en la tabla de registros válidos.</summary>
    private sealed record PreviewRow(
        string Code,
        string Name,
        string Category,
        string Price,
        string Kind,
        string Action);

    /// <summary>Fila mostrada en la bitácora (error o advertencia).</summary>
    private sealed record ErrorRow(int Line, string Severity, string Message, string RawContent);

    /// <summary>Muestra el resultado de la auditoría antes de sincronizar con SQL Server.</summary>
    /// <param name="result">Resultado de la importación CSV.</param>
    /// <param name="localizer">Proveedor de idioma activo.</param>
    public ImportPreviewForm(CsvImportResult result, LocalizationService localizer)
    {
        _localizer = localizer;
        _result = result;
        Tag = "Form.ImportPreview";
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1050, 700);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        MinimumSize = new Size(900, 550);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(243, 239, 250);
        KeyPreview = true;

        _lblPreview = NewLabel("Lbl.Preview", 12, 12, 700);
        _dgvPreview = NewGrid(12, 36, 1010, 260);
        AddColumn(_dgvPreview, "Code", "Col.Code", "Code", 140);
        AddColumn(_dgvPreview, "Name", "Col.ItemName", "Name", 300);
        AddColumn(_dgvPreview, "Category", "Col.Category", "Category", 170);
        AddColumn(_dgvPreview, "Price", "Col.Price", "Price", 120);
        AddColumn(_dgvPreview, "Kind", "Col.Kind", "Kind", 120);
        AddColumn(_dgvPreview, "Action", "Col.Result", "Action", 120);

        _lblErrors = NewLabel("Lbl.Errors", 12, 310, 700);
        _dgvErrors = NewGrid(12, 334, 1010, 230);
        AddColumn(_dgvErrors, "Line", "Col.Line", "Line", 70);
        AddColumn(_dgvErrors, "Severity", "Col.Severity", "Severity", 110);
        AddColumn(_dgvErrors, "Message", "Col.Message", "Message", 380);
        AddColumn(_dgvErrors, "RawContent", "Col.RawContent", "RawContent", 430);
        _dgvErrors.CellFormatting += DgvErrors_CellFormatting;

        _btnConfirm = new Button { Name = "btnConfirmImport", Tag = "Btn.ConfirmImport", Location = new Point(680, 590), Size = new Size(190, 34) };
        _btnCancel = new Button { Name = "btnCancelImport", Tag = "Btn.Cancel", Location = new Point(880, 590), Size = new Size(140, 34) };
        StyleButton(_btnConfirm, Color.FromArgb(118, 78, 181));
        StyleButton(_btnCancel, Color.FromArgb(112, 101, 130));
        _btnConfirm.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };
        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        // Atajo de teclado: Esc cancela la importación.
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };

        AcceptButton = _btnConfirm;
        CancelButton = _btnCancel;
        Controls.AddRange(new Control[]
        {
            _lblPreview, _dgvPreview, _lblErrors, _dgvErrors, _btnConfirm, _btnCancel
        });
        ResumeLayout(false);

        BindData();
    }

    /// <summary>Aplica idioma, llena las tablas y traduce los mensajes de la bitácora.</summary>
    private void BindData()
    {
        Text = _localizer.T("Form.ImportPreview");
        UiLocalizer.Apply(this, _localizer);

        _dgvPreview.DataSource = _result.Upserts.Select(upsert => new PreviewRow(
            upsert.Item.Code,
            upsert.Item.Name,
            upsert.Item.Category,
            upsert.Item.Price.ToString("F2", CultureInfo.InvariantCulture),
            _localizer.Display(upsert.Item.Kind),
            _localizer.T(upsert.Action == CatalogChangeAction.Insert ? "Result.Insert" : "Result.Update"))).ToList();

        // Los mensajes del servicio CSV son claves de recurso: se traducen aquí.
        _dgvErrors.DataSource = _result.Errors
            .Select(error => new ErrorRow(error.LineNumber, _localizer.T("Severity.Error"), _localizer.T(error.Message), error.RawContent))
            .Concat(_result.Warnings.Select(warning =>
                new ErrorRow(warning.LineNumber, _localizer.T("Severity.Warning"), _localizer.T(warning.Message), warning.RawContent)))
            .OrderBy(row => row.Line)
            .ToList();

        _lblPreview.Text = _localizer.T("Lbl.PreviewCount", _result.Upserts.Count, _result.DuplicateCodesInFile);
        _lblErrors.Text = _localizer.T("Lbl.ErrorsCount", _result.Errors.Count, _result.Warnings.Count);
    }

    /// <summary>Colorea en rojo los errores y en ámbar las advertencias de la bitácora.</summary>
    /// <param name="sender">Tabla de bitácora.</param>
    /// <param name="e">Datos de formato de la celda.</param>
    private void DgvErrors_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _dgvErrors.Rows[e.RowIndex].DataBoundItem is not ErrorRow row || e.CellStyle is null)
        {
            return;
        }

        e.CellStyle.BackColor = row.Severity == _localizer.T("Severity.Error")
            ? Color.FromArgb(255, 224, 224)
            : Color.FromArgb(255, 243, 205);
    }

    /// <summary>Crea una etiqueta localizable.</summary>
    /// <param name="tag">Clave de recurso.</param>
    /// <param name="x">Posición horizontal.</param>
    /// <param name="y">Posición vertical.</param>
    /// <param name="width">Ancho.</param>
    /// <returns>Etiqueta configurada.</returns>
    private static Label NewLabel(string tag, int x, int y, int width)
        => new() { Tag = tag, Location = new Point(x, y), Size = new Size(width, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };

    /// <summary>Crea una tabla de sólo lectura con el estilo de la aplicación.</summary>
    /// <param name="x">Posición horizontal.</param>
    /// <param name="y">Posición vertical.</param>
    /// <param name="width">Ancho.</param>
    /// <param name="height">Alto.</param>
    /// <returns>Tabla configurada.</returns>
    private static DataGridView NewGrid(int x, int y, int width, int height)
        => new()
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            BackgroundColor = Color.White,
            EnableHeadersVisualStyles = false,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(75, 43, 125),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            }
        };

    /// <summary>Agrega una columna cuyo encabezado se traduce mediante su Tag.</summary>
    /// <param name="grid">Tabla destino.</param>
    /// <param name="name">Nombre de la columna.</param>
    /// <param name="headerKey">Clave de recurso del encabezado.</param>
    /// <param name="dataProperty">Propiedad enlazada.</param>
    /// <param name="width">Ancho.</param>
    private static void AddColumn(DataGridView grid, string name, string headerKey, string dataProperty, int width)
        => grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name,
            Tag = headerKey,
            HeaderText = headerKey,
            DataPropertyName = dataProperty,
            Width = width
        });

    /// <summary>Aplica el estilo plano de la aplicación a un botón.</summary>
    /// <param name="button">Botón a estilizar.</param>
    /// <param name="color">Color de fondo.</param>
    private static void StyleButton(Button button, Color color)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
    }
}
