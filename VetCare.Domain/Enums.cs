namespace VetCare.Domain;

/// <summary>Estados posibles de una orden de servicio.</summary>
public enum ServiceStatus
{
    /// <summary>Orden creada, aún no atendida.</summary>
    Pendiente,

    /// <summary>El técnico está trabajando en la orden.</summary>
    EnProceso,

    /// <summary>Trabajo terminado y facturado.</summary>
    Finalizada,

    /// <summary>Orden cancelada; no se contabiliza en corte de caja.</summary>
    Cancelada
}

/// <summary>Nivel de urgencia usado para recargos y colores del tablero.</summary>
public enum OrderUrgency
{
    /// <summary>Atención programada sin recargo.</summary>
    Normal,

    /// <summary>Atención prioritaria con recargo de expreso.</summary>
    Urgente,

    /// <summary>Atención crítica; aplica el recargo máximo.</summary>
    Critica
}

/// <summary>Tipo de servicio que determina la estrategia de cálculo del precio.</summary>
public enum ServiceKind
{
    /// <summary>Precio de catálogo sin ajustes propios.</summary>
    Estandar,

    /// <summary>Aplica recargo por rapidez.</summary>
    Express,

    /// <summary>Aplica descuento por servicio con garantía.</summary>
    Garantia
}

/// <summary>Acción que el importador CSV debe ejecutar en SQL Server.</summary>
public enum CatalogChangeAction
{
    /// <summary>El código no existe en la base de datos: se inserta.</summary>
    Insert,

    /// <summary>El código ya existe: se actualiza precio y datos.</summary>
    Update
}
