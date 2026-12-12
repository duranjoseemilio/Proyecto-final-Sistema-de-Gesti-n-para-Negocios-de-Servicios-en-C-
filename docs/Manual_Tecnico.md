---
title: "VetCareManager — Manual de Instalación y Descripción Técnica"
subtitle: "Sistema de gestión para clínica veterinaria · Versión 1.2"
author: "Equipo D"
lang: es-MX
---

# 1. Introducción

VetCareManager es una aplicación de escritorio en **C# / Windows Forms (.NET 10)** que centraliza la operación de la *Clínica Veterinaria Huellas*: clientes y mascotas, catálogo de servicios e insumos, órdenes de servicio con agenda por técnico, tablero de auditoría, importación/exportación CSV, configuración en JSON e interfaz bilingüe (español/inglés).

Este manual está dirigido a personal de TI: describe los requisitos, la arquitectura, la base de datos, la instalación y la ejecución de las pruebas automatizadas.

# 2. Requisitos

## 2.1 Hardware

| Componente | Mínimo | Recomendado |
|---|---|---|
| Procesador | x64, 2 núcleos a 2.0 GHz | 4 núcleos |
| Memoria RAM | 4 GB | 8 GB (16 GB si SQL Server está en el mismo equipo) |
| Disco libre | 1 GB (aplicación + base de datos) | 5 GB si se instala Visual Studio |
| Pantalla | 1366 × 768 | 1920 × 1080 (la interfaz escala al 125 % y 150 %) |

## 2.2 Software

| Uso | Software |
|---|---|
| Ejecutar la aplicación instalada | Windows 10/11 de 64 bits y el **.NET 10 Desktop Runtime**. Si no está instalado, el instalador lo descarga de Microsoft (unos 60 MB) y lo instala automáticamente; para eso se requiere conexión a Internet durante la instalación. |
| Base de datos | Microsoft SQL Server 2019 o superior (la edición **Express** es suficiente). |
| Administrar la base | SQL Server Management Studio (SSMS) o `sqlcmd` (opcional). |
| Desarrollo | Visual Studio 2026 (v18) con la carga *Desarrollo de escritorio con .NET*, o .NET 10 SDK. |
| Generar el instalador | Inno Setup 6 (`winget install JRSoftware.InnoSetup`). |

# 3. Arquitectura

## 3.1 Capas

La solución `VetCareManager.sln` está dividida en cinco proyectos. Ningún formulario contiene SQL ni reglas de negocio: la UI sólo captura eventos y muestra resultados.

| Proyecto | Capa | Responsabilidad |
|---|---|---|
| `VetCare.Domain` | Dominio | Modelos `record` (Client, Pet, ServiceOrder…), enumeraciones, `AppSettings`, jerarquía polimórfica `ServiceCharge`, `OrderStatusRules` y excepciones de negocio. |
| `VetCare.Services` | Servicios | `PricingEngine`, `ScheduleValidator`, `CsvCatalogService`, `CsvExportService`, `JsonSettingsService`, `LocalizationService`, `BusinessValidator`. |
| `VetCare.Data` | Acceso a datos | Repositorios ADO.NET (`Microsoft.Data.SqlClient`) con `SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlTransaction` y consultas 100 % parametrizadas. |
| `VetCare.UI` | Presentación | `MainForm`, `ImportPreviewForm`, `UiLocalizer`. |
| `VetCare.Tests` | Pruebas | MSTest: pruebas unitarias e integración (SQL Server y archivos). |

**Convenciones de código:** `PascalCase` para clases, métodos y propiedades; `camelCase` para variables locales y parámetros; `_camelCase` para campos privados; prefijos `btn`, `txt`, `lbl`, `dgv`, `cmb`, `dtp`, `chk`, `mnu` en controles. Todos los recursos no administrados se envuelven en `using` y todos los miembros tienen comentarios XML (`///`).

## 3.2 Diagrama de clases

Puntos clave de POO:

- **Herencia y polimorfismo:** `ServiceCharge` (abstracta) define `Calculate()`; `StandardServiceCharge`, `ExpressServiceCharge` y `WarrantyServiceCharge` aplican su regla y comparten `ApplyGlobalRules()`. `WarrantyServiceCharge` sobrescribe la propiedad virtual `AppliesAfterHoursSurcharge`.
- **Encapsulamiento:** los repositorios exponen interfaces (`IOrderRepository`, etc.); la UI no conoce el SQL.
- **Eventos propios:** `LocalizationService.LanguageChanged` notifica a la interfaz para traducirse en tiempo real.

## 3.3 Diagrama entidad-relación (SQL Server)

Restricciones relevantes: `UQ_CatalogItems_Code`, `UQ_ServiceOrders_Folio`, `UQ_OrderDetails_OrderItem (OrderId, CatalogItemId)`, `CHECK` de estatus, urgencia, precio y cantidad, y `ON DELETE CASCADE` de órdenes a detalles.

# 4. Algoritmos de lógica de programación

## 4.1 No-solapamiento de agenda

`ScheduleValidator` trabaja con intervalos semiabiertos **[inicio, fin)**: dos citas del mismo técnico se traslapan si `A.inicio < B.fin` y `B.inicio < A.fin`; dos citas que sólo se tocan (una termina 10:00 y otra empieza 10:00) **no** chocan.

1. `IsWithinBusinessHours` verifica que la cita completa quede entre `OpenTime` y `CloseTime` de `appsettings.json` y que no cruce la medianoche.
2. `FindConflicts` compara contra las citas activas (Pendiente / En Proceso) del técnico, consultadas desde el día anterior para detectar citas que cruzan la medianoche; al **reprogramar** se excluye la propia orden.
3. `OrderRepository.CreateAsync` y `RescheduleAsync` **repiten la verificación dentro de la transacción** con `WITH (UPDLOCK, HOLDLOCK)`: dos recepcionistas simultáneos no pueden ocupar el mismo horario. Si hay conflicto se lanza `ScheduleConflictException` y se hace *rollback*.

## 4.2 Auditoría, sanitización y reconciliación CSV → SQL Server

`CsvCatalogService.Import` recorre el archivo línea por línea:

1. Analiza la línea respetando comillas y comas escapadas (`CsvLineParser`).
2. Elimina caracteres de control, colapsa espacios y recorta (`CsvSanitizer`).
3. Valida tipos con cultura invariante; una fila corrupta **no detiene** el proceso: se registra en la bitácora con su número de línea (los mensajes son claves de idioma traducibles).
4. Un tipo de servicio desconocido se importa como *Estándar* y genera una **advertencia**.
5. Un `Dictionary` en memoria reconcilia códigos repetidos dentro del archivo (gana la última aparición) y un `HashSet` con los códigos existentes en la BD decide **Insertar** o **Actualizar**.
6. `CatalogRepository.SynchronizeAsync` aplica todos los cambios en una sola `SqlTransaction`.

## 4.3 Motor de cálculo polimórfico y descuentos escalonados

`PricingEngine` fusiona artículos repetidos, elige la subclase de `ServiceCharge` según el tipo del artículo y aplica, en este orden:

| Paso | Regla | Parámetro JSON |
|---|---|---|
| 1 | Regla propia: Express +25 %, Garantía −8 %, Estándar sin cambio | `ExpressSurchargePercent`, `WarrantyDiscountRate` |
| 2 | Urgencia crítica +15 % | `CriticalUrgencySurchargePercent` |
| 3 | Recargo por horario +20 % (desde las 18:00 o fin de semana; no aplica a Garantía) | `AfterHoursStartTime`, `AfterHoursSurchargePercent`, `WeekendCountsAsAfterHours` |
| 4 | Descuento por volumen −5 % (≥ 5 unidades en la orden) | `VolumeDiscountThreshold`, `VolumeDiscountRate` |
| 5 | Descuento por membresía −10 % | `MembershipDiscountRate` |
| 6 | Impuesto sobre el subtotal | `TaxRate` |

Ejemplo verificado por prueba unitaria: 5 × $100, urgencia crítica, nocturna, cliente con membresía → 500 × 1.15 × 1.20 × 0.95 × 0.90 = **$589.95** + IVA.

# 5. Base de datos

Los scripts están en la carpeta `database/` del proyecto y de la instalación.

| Archivo | Uso |
|---|---|
| `Schema.sql` | Crea `VetCareDB`, 6 tablas, llaves primarias y foráneas, restricciones, índices y datos de prueba (incluye órdenes con fecha de hoy y mañana para la demostración). **Re-crea las tablas**: no ejecutarlo sobre una base con datos reales. |
| `VetCareDB.bak` | Respaldo completo y verificado (`CHECKSUM`) de la base con los datos de prueba. |
| `Backup.sql` | Genera un respaldo nuevo en `C:\VetCareBackups\` y lo verifica (`RESTORE VERIFYONLY`). Compatible con SQL Server Express. |
| `Restore.sql` | Restaura `VetCareDB.bak` moviendo los archivos a la carpeta de datos de la instancia (`WITH MOVE`). |
| `install-db.ps1` | Script que usa el instalador para crear la base y ajustar la cadena de conexión. |

## 5.1 Opción A — Crear la base con el script

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -i database\Schema.sql
```

(o abrir `Schema.sql` en SSMS y presionar **Ejecutar**). Verificación: `SELECT COUNT(*) FROM VetCareDB.dbo.ServiceOrders;` debe devolver **7**.

## 5.2 Opción B — Restaurar el respaldo `.bak` paso a paso

1. Copie `VetCareDB.bak` a `C:\VetCareBackups\` (el **servicio** de SQL Server debe poder leer el archivo; las carpetas Escritorio o Documentos normalmente no son accesibles para él).
2. **Con script:**

   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -C -v BakFile="C:\VetCareBackups\VetCareDB.bak" -i database\Restore.sql
   ```

3. **Con SSMS:** clic derecho en **Bases de datos → Restaurar base de datos… → Dispositivo → … → Agregar** → seleccione `VetCareDB.bak` → en **Archivos** marque *Reubicar todos los archivos a la carpeta* → **Aceptar**.
4. Verifique con la consulta del punto 5.1.

## 5.3 Generar un respaldo nuevo

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -i database\Backup.sql
```

# 6. Configuración (`appsettings.json`)

| Clave | Ejemplo | Descripción |
|---|---|---|
| `BusinessName` | Clínica Veterinaria Huellas | Nombre comercial en la barra de título. |
| `TaxRate` | 0.16 | Impuesto (0 a 1). |
| `OpenTime` / `CloseTime` | 08:00 / 20:00 | Horario de atención usado al agendar. |
| `AppointmentDurationMinutes` | 60 | Duración de cada cita (5 a 480). |
| `Currency` | MXN | Moneda (3 letras) para los reportes. |
| `Language` | es | Idioma por defecto (`es` / `en`). |
| `ConnectionString` | ver abajo | Cadena de conexión a SQL Server. |
| `ExpressSurchargePercent`, `CriticalUrgencySurchargePercent`, `AfterHoursSurchargePercent` | 25, 15, 20 | Recargos en porcentaje. |
| `AfterHoursStartTime`, `WeekendCountsAsAfterHours` | 18:00, true | Definición de horario nocturno. |
| `WarrantyDiscountRate`, `MembershipDiscountRate`, `VolumeDiscountRate` | 0.08, 0.10, 0.05 | Descuentos (0 a 1). |
| `VolumeDiscountThreshold` | 5 | Unidades para el descuento por volumen. |

**Ubicación:** el archivo se instala junto al ejecutable. En el **primer arranque** la aplicación lo copia a `%AppData%\VetCareManager\appsettings.json` y desde entonces usa y guarda esa copia (los usuarios estándar no pueden escribir en `Program Files`). Para cambiar la configuración use la pestaña **Configuración** (valida cada campo antes de guardar) o edite la copia de `%AppData%`.

**Cadena de conexión** (autenticación de Windows):

```json
"ConnectionString": "Server=.\\SQLEXPRESS;Database=VetCareDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
```

Para la instancia predeterminada use `Server=localhost`. Con usuario SQL: `Server=...;Database=VetCareDB;User Id=usuario;Password=...;TrustServerCertificate=True;`. El botón **Probar conexión** valida la cadena antes de guardarla.

# 7. Instalación

## 7.1 Con el instalador (recomendado)

1. Instale SQL Server (Express) si no existe.
2. Ejecute `VetCareManagerSetup.exe` (requiere permisos de administrador).
3. Elija el idioma del asistente, la carpeta de instalación y deje marcada la tarea **Crear la base de datos VetCareDB con datos de prueba**.
4. Indique la instancia de SQL Server (por defecto `.\SQLEXPRESS`; para la instancia predeterminada escriba `localhost`).
5. Al finalizar, el instalador:
   - si falta el **.NET 10 Desktop Runtime**, lo descarga de Microsoft y lo instala (se muestra el avance de la descarga);
   - copia la aplicación, los scripts, el `.bak`, el CSV de ejemplo y los manuales;
   - crea `VetCareDB` **sólo si no existe** (no borra datos de una instalación previa);
   - escribe la cadena de conexión en `appsettings.json`;
   - crea accesos directos en el menú Inicio (aplicación, manuales y desinstalador) y, opcionalmente, en el escritorio.
6. Si la base no se pudo crear (por ejemplo, SQL Server detenido), la aplicación queda instalada y se muestra el detalle; cree la base después con la sección 5.

Instalación desatendida (por ejemplo, para laboratorios):

```powershell
VetCareManagerSetup.exe /VERYSILENT /SUPPRESSMSGBOXES /TASKS="createdb,desktopicon"
```

## 7.2 Generar el instalador desde el código fuente

```powershell
installer\BuildInstaller.bat
```

Publica la aplicación para `win-x64` dependiente del runtime de .NET 10 (así el instalador pesa unos 4 MB en lugar de 37 MB) y compila `installer\VetCareManager.iss` con Inno Setup 6. El resultado queda en `installer\Output\VetCareManagerSetup.exe`.

## 7.3 Ejecutar desde el código fuente

- **Visual Studio:** abra `VetCareManager.sln` (`VetCare.UI` es el proyecto de inicio) y presione **F5**.
- **Línea de comandos:**

  ```powershell
  dotnet build VetCareManager.sln -c Release
  dotnet run --project VetCare.UI -c Release
  ```

- **Un clic:** `Ejecutar.bat`.

# 8. Pruebas automatizadas

El proyecto `VetCare.Tests` (MSTest) contiene **67 pruebas**:

| Tipo | Clases | Qué verifican |
|---|---|---|
| Unitarias | `PricingEngineTests`, `AfterHoursPricingTests`, `ScheduleValidatorTests`, `BusinessHoursAndStatusTests`, `BusinessValidatorTests`, `CsvCatalogServiceTests`, `JsonSettingsServiceTests`, `LocalizationServiceTests` | Motor polimórfico y recargos, traslapes, horario de atención, máquina de estados, validaciones, auditoría CSV, JSON y cobertura de idioma. |
| Integración — archivos | `CsvFileIntegrationTests` | Lectura de `samples/catalogo.csv` y exportación CSV real. |
| Integración — SQL Server | `SqlRepositoryIntegrationTests` | CRUD de clientes, orden transaccional, traslape dentro de la transacción, reprogramación, transiciones de estatus, concurrencia y sincronización del catálogo. |

## 8.1 Preparar la base de pruebas

Las pruebas SQL **modifican datos**: use una base exclusiva (por ejemplo `VetCareDB_Test`, creada con una copia de `Schema.sql` en la que se reemplace `VetCareDB` por `VetCareDB_Test`) y defina la variable de entorno antes de abrir Visual Studio o ejecutar `dotnet test`:

```powershell
$env:VETCARE_TEST_CONNECTION = "Server=.\SQLEXPRESS;Database=VetCareDB_Test;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
dotnet test VetCare.Tests/VetCare.Tests.csproj
```

Sin la variable, las 4 pruebas SQL se marcan como *omitidas* (Inconclusive) y el resto se ejecuta normalmente. Detalles en `docs/Guia_Pruebas_SQL.md`.

## 8.2 Evidencia: Explorador de pruebas de Visual Studio

En Visual Studio: **Prueba → Explorador de pruebas → Ejecutar todas las pruebas** (Ctrl+R, A).

Resultado de la línea de comandos (6 de diciembre de 2026, SQL Server Express 2022):

```text
Correctas! - Con error: 0, Superado: 67, Omitido: 0, Total: 67 - VetCare.Tests.dll (net10.0)
```

# 9. Solución de problemas

| Síntoma | Causa probable | Acción |
|---|---|---|
| «No se pudo guardar la información… SQL Server» al abrir | Instancia incorrecta, servicio detenido o base inexistente | Revise el servicio *SQL Server (SQLEXPRESS)* en `services.msc`; corrija la cadena en **Configuración** y use **Probar conexión**; cree la base (sección 5). |
| Error de inicio de sesión | Usuario/contraseña SQL incorrectos | Use `Integrated Security=True` o un usuario válido. |
| `Restore.sql` falla con «Access is denied» | El servicio de SQL no puede leer el `.bak` | Copie el archivo a `C:\VetCareBackups\`. |
| `Backup.sql` falla con «COMPRESSION is not supported» | Versión antigua del script | Use el `Backup.sql` incluido (sin `COMPRESSION`). |
| Las pruebas SQL aparecen omitidas | Falta `VETCARE_TEST_CONNECTION` | Defina la variable y reinicie Visual Studio. |
| La configuración no cambia tras reinstalar | Se usa la copia de `%AppData%` | Edite `%AppData%\VetCareManager\appsettings.json` o bórrela para que se copie de nuevo. |
| «No se pudo descargar el .NET 10 Desktop Runtime» al instalar | Sin Internet o con proxy que bloquea la descarga | Instale el runtime manualmente desde https://dotnet.microsoft.com/download/dotnet/10.0 (*.NET Desktop Runtime 10, x64*) y vuelva a ejecutar el instalador. |
| CSV con muchas filas rechazadas | Separador `;` regional o columnas faltantes | Use `samples/catalogo.csv` como plantilla. |
