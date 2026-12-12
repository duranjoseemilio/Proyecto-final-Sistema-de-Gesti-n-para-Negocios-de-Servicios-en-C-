using System.Windows.Forms;
using VetCare.Services.Localization;

namespace VetCare.UI;

/// <summary>
/// Aplica dinámicamente los textos localizados a todos los controles WinForms.
/// Usa la propiedad Tag como clave del recurso (por ejemplo "Btn.SaveClient").
/// </summary>
internal static class UiLocalizer
{
    /// <summary>Recorre el árbol de controles y actualiza etiquetas, menús, pestañas y columnas.</summary>
    /// <param name="root">Control raíz (normalmente el formulario).</param>
    /// <param name="localizer">Proveedor de idioma activo.</param>
    public static void Apply(Control root, LocalizationService localizer)
    {
        ApplyControl(root, localizer);
        foreach (Control child in root.Controls)
        {
            Apply(child, localizer);
        }
    }

    /// <summary>Traduce un control, las columnas de una tabla, menús y pestañas.</summary>
    private static void ApplyControl(Control control, LocalizationService localizer)
    {
        if (control.Tag is string key && !string.IsNullOrWhiteSpace(key))
        {
            control.Text = localizer.T(key);
        }

        if (control is DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Tag is string columnKey && !string.IsNullOrWhiteSpace(columnKey))
                {
                    column.HeaderText = localizer.T(columnKey);
                }
            }
        }

        if (control is MenuStrip menu)
        {
            foreach (ToolStripItem item in menu.Items)
            {
                ApplyItem(item, localizer);
            }
        }

        if (control is ToolStrip strip)
        {
            foreach (ToolStripItem item in strip.Items)
            {
                ApplyItem(item, localizer);
            }
        }

        if (control is TabControl tabs)
        {
            foreach (TabPage page in tabs.TabPages)
            {
                if (page.Tag is string pageKey && !string.IsNullOrWhiteSpace(pageKey))
                {
                    page.Text = localizer.T(pageKey);
                }
            }
        }
    }

    /// <summary>Traduce recursivamente un elemento de menú y sus subelementos.</summary>
    private static void ApplyItem(ToolStripItem item, LocalizationService localizer)
    {
        if (item.Tag is string key && !string.IsNullOrWhiteSpace(key))
        {
            item.Text = localizer.T(key);
        }

        if (item is ToolStripDropDownItem dropDown)
        {
            foreach (ToolStripItem child in dropDown.DropDownItems)
            {
                ApplyItem(child, localizer);
            }
        }
    }
}
