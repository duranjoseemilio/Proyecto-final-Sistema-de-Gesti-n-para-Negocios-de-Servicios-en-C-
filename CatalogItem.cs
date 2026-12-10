namespace VetCare.Domain;

/// <summary>Servicio o insumo del catálogo clínico.</summary>
/// <param name="Id">Identificador del registro.</param>
/// <param name="Code">Código único usado para reconciliar importaciones CSV.</param>
/// <param name="Name">Descripción comercial.</param>
/// <param name="Category">Categoría (Consulta, Insumos, Medicamentos, etc.).</param>
/// <param name="Price">Precio unitario vigente.</param>
/// <param name="Kind">Estrategia de cálculo aplicable.</param>
/// <param name="IsActive">Indica si el artículo está vigente.</param>
public sealed record CatalogItem(
    int Id,
    string Code,
    string Name,
    string Category,
    decimal Price,
    ServiceKind Kind,
    bool IsActive)
{
    /// <summary>Constructor sin parámetros requerido por el enlace de datos.</summary>
    public CatalogItem() : this(0, string.Empty, string.Empty, string.Empty, 0m, ServiceKind.Estandar, true)
    {
    }
}
