namespace VetCare.Domain;

/// <summary>Línea de detalle de una orden: servicio o insumo aplicado.</summary>
/// <param name="Id">Identificador de la línea.</param>
/// <param name="OrderId">Orden a la que pertenece.</param>
/// <param name="CatalogItemId">Artículo de catálogo aplicado.</param>
/// <param name="ItemName">Nombre legible del artículo (no persistido, se obtiene por JOIN).</param>
/// <param name="Quantity">Cantidad aplicada.</param>
/// <param name="UnitPrice">Precio unitario al momento de la orden.</param>
/// <param name="Discount">Descuento monetario de la línea.</param>
/// <param name="Subtotal">Importe neto de la línea.</param>
public sealed record OrderDetail(
    int Id,
    int OrderId,
    int CatalogItemId,
    string ItemName,
    int Quantity,
    decimal UnitPrice,
    decimal Discount,
    decimal Subtotal)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos.</summary>
    public OrderDetail() : this(0, 0, 0, string.Empty, 1, 0m, 0m, 0m)
    {
    }
}
