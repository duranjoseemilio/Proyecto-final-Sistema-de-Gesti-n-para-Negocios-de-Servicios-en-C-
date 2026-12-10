namespace VetCare.Domain;

/// <summary>Registro válido de CSV listo para insertar o actualizar en SQL Server.</summary>
/// <param name="Item">Artículo reconciliado.</param>
/// <param name="Action">Insertar si el código es nuevo; actualizar si ya existe.</param>
public sealed record CatalogUpsert(CatalogItem Item, CatalogChangeAction Action);
