# VetCareManager

Sistema de gestión para la **Clínica Veterinaria Huellas**, desarrollado en C# con Windows Forms (.NET 10) y Microsoft SQL Server: clientes y mascotas, catálogo de servicios e insumos, órdenes de servicio con agenda por técnico, tablero de auditoría con código de colores, importación/exportación CSV, configuración en JSON e interfaz bilingüe (español/inglés) con cambio en tiempo real.

## Estructura de la solución

| Proyecto | Capa | Contenido |
|---|---|---|
| `VetCare.Domain` | Dominio | `record`s, enums, `AppSettings`, jerarquía polimórfica `ServiceCharge`, `OrderStatusRules` |
| `VetCare.Services` | Servicios | Precios, agenda, validaciones, CSV, JSON, idioma |
| `VetCare.Data` | Acceso a datos | Repositorios ADO.NET (`Microsoft.Data.SqlClient`), consultas parametrizadas y transacciones |
| `VetCare.UI` | Presentación | Formularios WinForms (proyecto de inicio) |
| `VetCare.Tests` | Pruebas | 67 pruebas MSTest (unitarias + integración SQL Server y archivos) |

Otras carpetas: `database/` (Schema.sql, VetCareDB.bak, Backup.sql, Restore.sql), `installer/` (Inno Setup), `samples/` (CSV de ejemplo), `docs/` (manuales y diagramas).

## Inicio rápido

1. Cree la base de datos en SQL Server:

   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -C -i database\Schema.sql
   ```

   o restaure `database\VetCareDB.bak` con `database\Restore.sql` (ver el manual técnico).
2. Ajuste `ConnectionString` en `appsettings.json` (por defecto `Server=localhost`; para SQL Express use `Server=.\\SQLEXPRESS`).
3. Abra `VetCareManager.sln` en Visual Studio 2026 y presione **F5**, o ejecute `Ejecutar.bat`.

**Instalador:** `installer\BuildInstaller.bat` genera `installer\Output\VetCareManagerSetup.exe` (unos 4 MB; crea la base de datos y, si el equipo no tiene el .NET 10 Desktop Runtime, lo descarga e instala automáticamente).

## Pruebas

```powershell
$env:VETCARE_TEST_CONNECTION = "Server=.\SQLEXPRESS;Database=VetCareDB_Test;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
dotnet test VetCare.Tests/VetCare.Tests.csproj
```

Sin la variable, las pruebas SQL se omiten. Use siempre una base exclusiva de pruebas (`docs/Guia_Pruebas_SQL.md`).

## Documentación

- [Manual de instalación y descripción técnica](docs/Manual_Tecnico.md)
- [Manual de usuario](docs/Manual_Usuario.md)
- [Guía de pruebas de integración](docs/Guia_Pruebas_SQL.md)
- Diagramas (Mermaid): [clases](docs/diagramas/clases.mmd), [entidad-relación](docs/diagramas/entidad_relacion.mmd), [arquitectura](docs/diagramas/arquitectura.mmd)
