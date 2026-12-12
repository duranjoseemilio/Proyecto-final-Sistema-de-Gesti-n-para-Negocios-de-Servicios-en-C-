using System.Globalization;
using System.Text;
using VetCare.Domain;

namespace VetCare.Services.Csv;

/// <summary>Exportación de reportes a CSV con escapado correcto de comas y comillas.</summary>
public sealed class CsvExportService
{
    /// <summary>Encabezado exacto del reporte de órdenes cerradas.</summary>
    public const string ClosedOrdersHeader = "Folio,Fecha,Cliente,Mascota,Tecnico,Estatus,Urgencia,Diagnostico,Subtotal,Impuesto,Total,Moneda";

    /// <summary>Exporta órdenes cerradas (Finalizada) con sus importes.</summary>
    /// <param name="orders">Órdenes a filtrar y exportar.</param>
    /// <param name="writer">Escritor destino; la responsabilidad de cerrarlo es del llamador.</param>
    /// <param name="currency">Código de moneda configurado.</param>
    /// <returns>Número de filas exportadas sin contar el encabezado.</returns>
    public int ExportClosedOrders(IEnumerable<OrderSummary> orders, TextWriter writer, string currency)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteLine(ClosedOrdersHeader);
        var closed = orders.Where(order => order.Status == ServiceStatus.Finalizada).ToList();
        foreach (OrderSummary order in closed)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                Escape(order.Folio),
                Escape(order.FinishedAt?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? string.Empty),
                Escape(order.ClientName),
                Escape(order.PetName),
                Escape(order.TechnicianName),
                Escape(order.Status.ToString()),
                Escape(order.Urgency.ToString()),
                Escape(order.Diagnosis),
                Decimal(order.Subtotal),
                Decimal(order.Tax),
                Decimal(order.Total),
                Escape(currency)
            }));
        }

        return closed.Count;
    }

    /// <summary>Exporta el corte de caja de un día con totales y número de ordenes.</summary>
    /// <param name="orders">Órdenes disponibles.</param>
    /// <param name="date">Día del corte.</param>
    /// <param name="writer">Escritor destino.</param>
    /// <param name="currency">Código de moneda configurado.</param>
    /// <returns>Número de órdenes incluidas en el corte.</returns>
    public int ExportDailyCashReport(IEnumerable<OrderSummary> orders, DateTime date, TextWriter writer, string currency)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(writer);

        var dayOrders = orders
            .Where(order => order.Status == ServiceStatus.Finalizada
                            && order.FinishedAt.HasValue
                            && DateOnly.FromDateTime(order.FinishedAt.Value) == DateOnly.FromDateTime(date))
            .ToList();

        writer.WriteLine("CortedeCaja,Fecha,Folio,Cliente,Subtotal,Impuesto,Total,Moneda");
        foreach (OrderSummary order in dayOrders)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                "Corte",
                order.FinishedAt!.Value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                Escape(order.Folio),
                Escape(order.ClientName),
                Decimal(order.Subtotal),
                Decimal(order.Tax),
                Decimal(order.Total),
                Escape(currency)
            }));
        }

        writer.WriteLine(string.Join(",", new[]
        {
            "TOTAL",
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            string.Empty,
            string.Empty,
            Decimal(dayOrders.Sum(order => order.Subtotal)),
            Decimal(dayOrders.Sum(order => order.Tax)),
            Decimal(dayOrders.Sum(order => order.Total)),
            Escape(currency)
        }));

        return dayOrders.Count;
    }

    /// <summary>Escapa un campo para CSV: entre comillas y duplica comillas internas.</summary>
    /// <param name="value">Valor original.</param>
    /// <returns>Campo seguro para CSV.</returns>
    private static string Escape(string? value)
    {
        string text = value ?? string.Empty;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    /// <summary>Formatea decimales con puntos y dos cifras, sin cultura local.</summary>
    /// <param name="value">Importe.</param>
    /// <returns>Texto del importe.</returns>
    private static string Decimal(decimal value)
        => value.ToString("F2", CultureInfo.InvariantCulture);
}
